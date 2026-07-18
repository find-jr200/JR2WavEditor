using System;
using System.Collections.Generic;

namespace WavEditor
{
    /// <summary>
    /// CJR変換処理のエラー
    /// </summary>
    public class CjrConvertException : Exception
    {
        public int ErrorSampleIndex { get; }

        public CjrConvertException(string message, int errorSampleIndex = -1) : base(message)
        {
            ErrorSampleIndex = errorSampleIndex;
        }
    }

    /// <summary>
    /// WAVサンプルデータからJR-200テープフォーマットに基づいてCJRバイナリデータへ変換するクラス。
    /// 
    /// JR-200テープフォーマット概要:
    ///   - 1200Hz = bit 1, 2400Hz = bit 0
    ///   - 600baud: bit0 = 4周期 2400Hz (8半周期), bit1 = 2周期 1200Hz (4半周期)
    ///   - 2400baud: bit0 = 1周期 2400Hz (2半周期), bit1 = 0.5周期 1200Hz (1半周期)
    ///   - 1バイト = スタートビット(0) + 8データビット(LSBファースト) + 3ストップビット(111)
    ///   - ブロック構成: ヘッダ(33byte,600baud) + データ×n + フッタ(6byte)
    ///   - 各ブロック間は1200Hzリーダーで区切られる
    /// </summary>
    public class CjrConverter
    {
        /// <summary>
        /// ゼロクロス間の半周期の周波数分類
        /// </summary>
        private enum HpType
        {
            Hz2400,   // 2400Hzの半周期 (bit 0)
            Hz1200,   // 1200Hzの半周期 (bit 1)
            Silence,  // 無音区間
            Unknown   // 判定不能
        }

        private struct HalfPeriod
        {
            public int SampleIndex; // 元のサンプル配列での開始インデックス
            public int Duration; // サンプル数
            public HpType Type;
        }

        private readonly float[] _samples;
        private readonly int _sampleRate;
        private readonly double _hp2400;  // 2400Hzの期待半周期 (サンプル数)
        private readonly double _hp1200;  // 1200Hzの期待半周期 (サンプル数)

        private const float SilenceThreshold = 0.1f;  // 無音判定の振幅閾値
        private const int MinLeaderHalfCycles = 10;    // リーダー判定の最小半周期数

        /// <summary>
        /// CjrConverterのコンストラクタ
        /// </summary>
        /// <param name="samples">WAVサンプルデータ (-1.0f ～ 1.0f)</param>
        /// <param name="sampleRate">サンプリング周波数</param>
        public CjrConverter(float[] samples, int sampleRate)
        {
            _samples = samples;
            _sampleRate = sampleRate;
            _hp2400 = sampleRate / 4800.0; // 2400Hzの半周期
            _hp1200 = sampleRate / 2400.0; // 1200Hzの半周期
        }

        /// <summary>
        /// WAVサンプルデータをCJRバイナリに変換する
        /// </summary>
        /// <returns>CJRバイナリデータ (全ブロック連結)</returns>
        /// <exception cref="CjrConvertException">変換に失敗した場合</exception>
        public byte[] Convert()
        {
            var halfPeriods = DetectHalfPeriods();
            if (halfPeriods.Count == 0)
                throw new CjrConvertException("波形データからゼロクロスを検出できませんでした。");

            byte[] cjrBytes = DecodeBlocks(halfPeriods);

            // 変換成功時の処理:
            // ヘッダブロックの先頭から24バイト目(インデックス23)が0以外の場合は0にし、
            // 33バイト目のチェックサムを計算しなおして設定する。
            if (cjrBytes.Length >= 33)
            {
                if (cjrBytes[23] != 0x00)
                {
                    cjrBytes[23] = 0x00;

                    // チェックサム再計算 (0..31バイトの総和の下位8ビット)
                    int sum = 0;
                    for (int i = 0; i < 32; i++)
                    {
                        sum += cjrBytes[i];
                    }
                    cjrBytes[32] = (byte)(sum & 0xFF);
                }
            }

            return cjrBytes;
        }

        /// <summary>
        /// ゼロクロス検出と半周期の分類
        /// </summary>
        private List<HalfPeriod> DetectHalfPeriods()
        {
            var result = new List<HalfPeriod>();
            if (_samples.Length == 0) return result;

            int start = 0;
            // 0は正側として扱い、厳密な負のみを負側とする
            int currentSign = _samples[0] >= 0f ? 1 : -1;

            for (int i = 1; i < _samples.Length; i++)
            {
                int sign = _samples[i] >= 0f ? 1 : -1;
                if (sign != currentSign)
                {
                    int duration = i - start;

                    // 区間内の振幅最大値を測定して無音を判定
                    float maxAbs = 0f;
                    for (int k = start; k < i; k++)
                    {
                        float abs = Math.Abs(_samples[k]);
                        if (abs > maxAbs) maxAbs = abs;
                    }

                    HpType type;
                    if (maxAbs < SilenceThreshold)
                    {
                        type = HpType.Silence;
                    }
                    else
                    {
                        type = ClassifyHalfPeriod(duration);
                    }

                    result.Add(new HalfPeriod { SampleIndex = start, Duration = duration, Type = type });
                    start = i;
                    currentSign = sign;
                }
            }

            return result;
        }

        /// <summary>
        /// 半周期の長さから周波数を分類する。
        /// 2400Hzと1200Hzの中間点を閾値として使用。
        /// </summary>
        private HpType ClassifyHalfPeriod(int duration)
        {
            double mid = (_hp2400 + _hp1200) / 2.0;

            // 極端に短い/長い場合は不明とする
            if (duration < _hp2400 * Constant.ShortLimit2400) return HpType.Unknown;
            if (duration > _hp1200 * Constant.LongLimit1200) return HpType.Unknown; // 2400ボー時のブロック最後に問題が起きるためConstant.LongLimit1200だったものを2.3に変更してみる

            return duration < mid ? HpType.Hz2400 : HpType.Hz1200;
        }

        private int GetSampleIndex(List<HalfPeriod> hps, int pos)
        {
            if (hps == null || hps.Count == 0) return 0;
            if (pos >= hps.Count)
            {
                var last = hps[hps.Count - 1];
                return last.SampleIndex + last.Duration;
            }
            if (pos < 0) return 0;
            return hps[pos].SampleIndex;
        }

        /// <summary>
        /// 半周期列からブロックを解読しCJRデータとして返す
        /// </summary>
        private byte[] DecodeBlocks(List<HalfPeriod> hps)
        {
            var result = new List<byte>();
            int pos = 0;
            int baudRate = 600; // ヘッダブロックは常に600baud
            bool headerRead = false;

            while (pos < hps.Count)
            {
                // リーダーを検出
                pos = FindLeader(hps, pos);
                if (pos >= hps.Count) break;

                int blockStartPos = pos;

                // ビット当たりの「ユニット数」を決定
                // 600baud: 1bit = 8ユニット (2400Hz半周期=1ユニット, 1200Hz半周期=2ユニット)
                // 2400baud: 1bit = 2ユニット
                int unitsPerBit = (baudRate == 600) ? 8 : 2;

                // ブロックの最初の4バイトを読み取りブロック種別を判定
                var blockBytes = new List<byte>();

                for (int i = 0; i < 4; i++)
                {
                    int b = ReadOneByte(hps, ref pos, unitsPerBit);
                    if (b < 0) break;
                    blockBytes.Add((byte)b);
                }

                if (blockBytes.Count < 4)
                {
                    if (headerRead)
                    {
                        throw new CjrConvertException(
                            $"ブロック開始マーカーの読み取り中にデータが途切れました（{blockBytes.Count}/4バイト）。",
                            GetSampleIndex(hps, pos));
                    }
                    continue;
                }

                // ブロックマーカー (0x02, 0x2A) の検証
                if (blockBytes[0] != 0x02 || blockBytes[1] != 0x2A)
                {
                    if (headerRead)
                    {
                        throw new CjrConvertException(
                            $"ブロックマーカー(0x02, 0x2A)が正しくありません（読取値: 0x{blockBytes[0]:X2}, 0x{blockBytes[1]:X2}）。",
                            GetSampleIndex(hps, blockStartPos));
                    }
                    continue;
                }

                int blockNo = blockBytes[2];

                if (blockNo == 0x00 && !headerRead)
                {
                    // ===== ヘッダブロック (33バイト, 常に600baud) =====
                    // 残り29バイトを読み取り
                    for (int i = 0; i < 29; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) break;
                        blockBytes.Add((byte)b);
                    }

                    if (blockBytes.Count != 33)
                        throw new CjrConvertException(
                            $"ヘッダブロックの読み取りに失敗しました（{blockBytes.Count}/33バイト）。",
                            GetSampleIndex(hps, pos));

                    // チェックサム検証: byte[0..31]の合計下位1バイト == byte[32]
                    VerifyChecksum(blockBytes, "ヘッダブロック", GetSampleIndex(hps, pos));

                    // ボーレート取得: byte[23] == 0x00 → 2400baud, それ以外 → 600baud
                    baudRate = (blockBytes[23] == 0x00) ? 2400 : 600;
                    headerRead = true;
                    result.AddRange(blockBytes);
                }
                else if (blockNo == 0xFF)
                {
                    // ===== フッタブロック (6バイト, チェックサムなし) =====
                    // 残り2バイトを読み取り
                    for (int i = 0; i < 2; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) break;
                        blockBytes.Add((byte)b);
                    }

                    if (blockBytes.Count < 6)
                        throw new CjrConvertException(
                            $"フッタブロックの読み取りに失敗しました（{blockBytes.Count}/6バイト）。",
                            GetSampleIndex(hps, pos));

                    result.AddRange(blockBytes);
                    break; // フッタは最後のブロック
                }
                else
                {
                    // ===== データブロック (最大263バイト) =====
                    int dataSize = blockBytes[3];
                    if (dataSize == 0) dataSize = 256; // 0は256バイトを意味する

                    // 残り: ロードアドレス(2byte) + データ(dataSize) + チェックサム(1byte)
                    int remaining = 2 + dataSize + 1;
                    for (int i = 0; i < remaining; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) break;
                        blockBytes.Add((byte)b);
                    }

                    int expectedSize = 6 + dataSize + 1; // ヘッダ(6) + データ + チェックサム
                    if (blockBytes.Count != expectedSize)
                        throw new CjrConvertException(
                            $"データブロック {blockNo} の読み取りに失敗しました（{blockBytes.Count}/{expectedSize}バイト）。",
                            GetSampleIndex(hps, pos));

                    // チェックサム検証
                    VerifyChecksum(blockBytes, $"データブロック {blockNo}", GetSampleIndex(hps, pos));
                    result.AddRange(blockBytes);
                }
            }

            if (result.Count == 0)
                throw new CjrConvertException("有効なブロックが見つかりませんでした。", 0);

            return result.ToArray();
        }

        /// <summary>
        /// 1200Hzのリーダー信号を検出し、リーダー終了後の位置を返す。
        /// 連続する1200Hz半周期がMinLeaderHalfCycles以上あればリーダーとみなす。
        /// </summary>
        private int FindLeader(List<HalfPeriod> hps, int pos)
        {
            while (pos < hps.Count)
            {
                // 1200Hz以外をスキップ (無音・2400Hz・不明をすべて飛ばす)
                while (pos < hps.Count && hps[pos].Type != HpType.Hz1200)
                    pos++;

                // 連続する1200Hz半周期をカウント
                int count = 0;
                while (pos < hps.Count && hps[pos].Type == HpType.Hz1200)
                {
                    count++;
                    pos++;
                }

                // 十分な長さがあればリーダーと判定
                if (count >= MinLeaderHalfCycles)
                    return pos; // リーダー終了後の位置 (最初の非1200Hz半周期)
            }

            return hps.Count; // リーダーが見つからなかった
        }

        /// <summary>
        /// 1バイトを読み取る (12ビット: スタート1bit + データ8bit + ストップ3bit)
        /// </summary>
        /// <returns>読み取ったバイト値 (0-255), 失敗時は -1</returns>
        private int ReadOneByte(List<HalfPeriod> hps, ref int pos, int unitsPerBit)
        {
            // スタートビット (0 = 2400Hz) を読み取り
            int startBit = ReadBit(hps, ref pos, unitsPerBit);
            if (startBit < 0) return -1;
            if (startBit != 0) return -1; // スタートビットが0でなければフレーム異常

            // 8ビットデータ (LSBファースト)
            int value = 0;
            for (int i = 0; i < 8; i++)
            {
                int bit = ReadBit(hps, ref pos, unitsPerBit);
                if (bit < 0) return -1;
                value |= (bit << i);
            }

            // 3ストップビット (111 = 1200Hz)
            for (int i = 0; i < 3; i++)
            {
                int bit = ReadBit(hps, ref pos, unitsPerBit);
                if (bit < 0) return -1;
                // ストップビットは理論上1だが、厳密な検証はしない
            }

            return value;
        }

        /// <summary>
        /// 1ビットを半周期列から読み取る。
        /// 
        /// ユニットシステム:
        ///   2400Hz半周期 = 1ユニット
        ///   1200Hz半周期 = 2ユニット
        ///   600baud: 1bit = 8ユニット
        ///   2400baud: 1bit = 2ユニット
        /// </summary>
        /// <returns>ビット値 (0 or 1), 失敗時は -1</returns>
        private int ReadBit(List<HalfPeriod> hps, ref int pos, int unitsPerBit)
        {
            int units = 0;
            int count2400 = 0;
            int count1200 = 0;

            while (units < unitsPerBit && pos < hps.Count)
            {
                var hp = hps[pos];

                if (hp.Type == HpType.Silence || hp.Type == HpType.Unknown)
                {
                    // 無音または判定不能に達したらデータ終了とみなす
                    return -1;
                }

                if (hp.Type == HpType.Hz2400)
                {
                    units += 1;
                    count2400++;
                }
                else if (hp.Type == HpType.Hz1200)
                {
                    units += 2;
                    count1200++;
                }

                pos++;
            }

            if (units < unitsPerBit) return -1; // データ不足

            // 1200Hz (bit1) と 2400Hz (bit0) の優勢な方をビット値とする
            return count1200 > count2400 ? 1 : 0;
        }

        /// <summary>
        /// ブロックのチェックサムを検証する。
        /// チェックサム = ブロック末尾を除く全バイトの合計の下位1バイト
        /// </summary>
        private void VerifyChecksum(List<byte> block, string blockName, int errorSampleIndex)
        {
            if (block.Count < 2)
                throw new CjrConvertException($"{blockName}: ブロックサイズが不正です。", errorSampleIndex);

            int sum = 0;
            for (int i = 0; i < block.Count - 1; i++)
            {
                sum += block[i];
            }

            byte expected = (byte)(sum & 0xFF);
            byte actual = block[block.Count - 1];

            if (expected != actual)
            {
                throw new CjrConvertException(
                    $"{blockName} でチェックサムが一致しません（計算値: 0x{expected:X2}, 読取値: 0x{actual:X2}）。",
                    errorSampleIndex);
            }
        }
    }
}
