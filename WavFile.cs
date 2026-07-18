using System;
using System.IO;
using System.Text;

namespace WavEditor
{
    /// <summary>
    /// ステレオWAVのチャンネル読み込みモード
    /// </summary>
    public enum ChannelMode
    {
        /// <summary>左右の平均（右＋左）</summary>
        Average,
        /// <summary>左チャンネルのみ</summary>
        LeftOnly,
        /// <summary>右チャンネルのみ</summary>
        RightOnly
    }

    /// <summary>
    /// WAVファイルの読み書きを行うクラス
    /// </summary>
    public class WavFile
    {
        /// <summary>サンプリング周波数 (Hz)</summary>
        public int SampleRate { get; private set; }

        /// <summary>ビット深度 (bits per sample)</summary>
        public int BitsPerSample { get; private set; }

        /// <summary>元のチャンネル数</summary>
        public int OriginalChannels { get; private set; }

        private float[] _samples = Array.Empty<float>();

        /// <summary>モノラルに変換済みのサンプルデータ (-1.0 ～ +1.0)</summary>
        public float[] Samples
        {
            get => _samples;
            set
            {
                if (value == null)
                {
                    _samples = Array.Empty<float>();
                    return;
                }
                _samples = value;
                for (int i = 0; i < _samples.Length; i++)
                {
                    _samples[i] = Math.Clamp(_samples[i], -1.0f, 1.0f);
                }
            }
        }

        /// <summary>読み込み元のファイルパス</summary>
        public string? FilePath { get; private set; }

        /// <summary>データが変更されたかどうか</summary>
        public bool IsModified { get; set; }

        /// <summary>
        /// WAVファイルを読み込む
        /// </summary>
        /// <param name="path">WAVファイルのパス</param>
        /// <param name="channelMode">ステレオ読み込み時のチャンネルモード</param>
        /// <exception cref="InvalidDataException">サポートされていないフォーマットの場合</exception>
        public void Load(string path, ChannelMode channelMode = ChannelMode.Average)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs);

            // RIFFヘッダー
            string riffId = Encoding.ASCII.GetString(reader.ReadBytes(4));
            if (riffId != "RIFF")
                throw new InvalidDataException(LanguageManager.GetString(
                    "RIFFヘッダーが見つかりません。有効なWAVファイルではありません。",
                    "RIFF header not found. This is not a valid WAV file."));

            int fileSize = reader.ReadInt32(); // ファイルサイズ - 8
            string waveId = Encoding.ASCII.GetString(reader.ReadBytes(4));
            if (waveId != "WAVE")
                throw new InvalidDataException(LanguageManager.GetString(
                    "WAVEフォーマット識別子が見つかりません。有効なWAVファイルではありません。",
                    "WAVE identifier not found. This is not a valid WAV file."));

            // チャンクを探す
            int sampleRate = 0;
            int bitsPerSample = 0;
            int channels = 0;
            int blockAlign = 0;
            byte[]? audioData = null;

            while (fs.Position < fs.Length)
            {
                // チャンクが最低8バイト(ID + サイズ)読めるか確認
                if (fs.Length - fs.Position < 8)
                    break;

                string chunkId = Encoding.ASCII.GetString(reader.ReadBytes(4));
                int chunkSize = reader.ReadInt32();

                if (chunkId == "fmt ")
                {
                    long fmtStart = fs.Position;

                    int formatTag = reader.ReadInt16();
                    if (formatTag != 1) // PCMのみサポート
                        throw new InvalidDataException(LanguageManager.GetString(
                            "非圧縮(PCM)フォーマットのみサポートしています。このファイルは圧縮フォーマットです。",
                            "Only uncompressed PCM format is supported. This file is compressed."));

                    channels = reader.ReadInt16();
                    if (channels != 1 && channels != 2)
                        throw new InvalidDataException(LanguageManager.GetString(
                            $"チャンネル数 {channels} はサポートされていません。1ch または 2ch のみ対応しています。",
                            $"Channel count {channels} is not supported. Only 1ch or 2ch files are supported."));

                    sampleRate = reader.ReadInt32();
                    if (sampleRate < 22000 || sampleRate > 48000)
                        throw new InvalidDataException(LanguageManager.GetString(
                            $"サンプリング周波数 {sampleRate}Hz はサポートされていません。22,000Hz～48,000Hz のファイルのみ対応しています。",
                            $"Sampling rate {sampleRate}Hz is not supported. Only 22,000Hz to 48,000Hz files are supported."));

                    int byteRate = reader.ReadInt32();
                    blockAlign = reader.ReadInt16();
                    bitsPerSample = reader.ReadInt16();
                    if (bitsPerSample != 8 && bitsPerSample != 16)
                        throw new InvalidDataException(LanguageManager.GetString(
                            $"量子化ビット数 {bitsPerSample}bit はサポートされていません。8bit または 16bit のファイルのみ対応しています。",
                            $"Bit depth {bitsPerSample}bit is not supported. Only 8bit or 16bit files are supported."));

                    // fmtチャンクの残りをスキップ
                    long read = fs.Position - fmtStart;
                    if (read < chunkSize)
                        fs.Seek(chunkSize - read, SeekOrigin.Current);
                }
                else if (chunkId == "data")
                {
                    audioData = reader.ReadBytes(chunkSize);
                }
                else
                {
                    // 未知のチャンクはスキップ
                    fs.Seek(chunkSize, SeekOrigin.Current);
                }

                // チャンクサイズが奇数の場合、パディングバイトをスキップ
                if (chunkSize % 2 != 0 && fs.Position < fs.Length)
                    fs.Seek(1, SeekOrigin.Current);
            }

            if (audioData == null)
                throw new InvalidDataException(LanguageManager.GetString(
                    "データチャンクが見つかりません。",
                    "Data chunk not found."));

            if (sampleRate == 0)
                throw new InvalidDataException(LanguageManager.GetString(
                    "フォーマットチャンクが見つかりません。",
                    "Format chunk not found."));

            // サンプルデータの変換
            int bytesPerSample = bitsPerSample / 8;
            int totalSamples = audioData.Length / (bytesPerSample * channels);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                if (channels == 1)
                {
                    samples[i] = ReadSample(audioData, i * bytesPerSample, bitsPerSample);
                }
                else // 2ch
                {
                    int offset = i * bytesPerSample * 2;
                    float left = ReadSample(audioData, offset, bitsPerSample);
                    float right = ReadSample(audioData, offset + bytesPerSample, bitsPerSample);
                    
                    if (channelMode == ChannelMode.LeftOnly)
                    {
                        samples[i] = left;
                    }
                    else if (channelMode == ChannelMode.RightOnly)
                    {
                        samples[i] = right;
                    }
                    else // Average
                    {
                        samples[i] = (left + right) / 2.0f;
                    }
                }
            }

            SampleRate = sampleRate;
            BitsPerSample = bitsPerSample;
            OriginalChannels = channels;
            Samples = samples;
            FilePath = path;
            IsModified = false;
        }

        /// <summary>
        /// バイト配列から1サンプルを読み取り、-1.0～+1.0のfloatに変換する
        /// </summary>
        private static float ReadSample(byte[] data, int offset, int bitsPerSample)
        {
            switch (bitsPerSample)
            {
                case 8:
                    // 8bitは符号なし (0～255), 128が無音
                    return (data[offset] - 128) / 128.0f;

                case 16:
                    short s16 = BitConverter.ToInt16(data, offset);
                    return s16 / 32768.0f;

                case 24:
                    // 24bitは3バイト、符号付きとして扱う
                    int s24 = data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16);
                    if ((s24 & 0x800000) != 0) // 符号拡張
                        s24 |= unchecked((int)0xFF000000);
                    return s24 / 8388608.0f;

                case 32:
                    int s32 = BitConverter.ToInt32(data, offset);
                    return s32 / 2147483648.0f;

                default:
                    throw new InvalidDataException($"ビット深度 {bitsPerSample} はサポートされていません。");
            }
        }

        /// <summary>
        /// WAVファイルとして保存する（1ch, 元のサンプリング周波数）
        /// </summary>
        /// <param name="path">保存先のパス</param>
        public void Save(string path)
        {
            int bytesPerSample = BitsPerSample / 8;
            int dataSize = Samples.Length * bytesPerSample;

            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var writer = new BinaryWriter(fs);

            // RIFFヘッダー
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize); // ファイルサイズ - 8
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));

            // fmtチャンク
            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16); // チャンクサイズ
            writer.Write((short)1); // PCMフォーマット
            writer.Write((short)1); // 1チャンネル
            writer.Write(SampleRate);
            writer.Write(SampleRate * bytesPerSample); // バイトレート
            writer.Write((short)bytesPerSample); // ブロックアライン
            writer.Write((short)BitsPerSample);

            // dataチャンク
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            for (int i = 0; i < Samples.Length; i++)
            {
                WriteSample(writer, Samples[i], BitsPerSample);
            }

            FilePath = path;
            IsModified = false;
        }

        /// <summary>
        /// 1サンプルをバイナリとして書き込む
        /// </summary>
        private static void WriteSample(BinaryWriter writer, float sample, int bitsPerSample)
        {
            // クリッピング
            sample = Math.Clamp(sample, -1.0f, 1.0f);

            switch (bitsPerSample)
            {
                case 8:
                    byte u8 = (byte)((sample * 127.0f) + 128);
                    writer.Write(u8);
                    break;

                case 16:
                    short s16 = (short)(sample * 32767.0f);
                    writer.Write(s16);
                    break;

                case 24:
                    int s24 = (int)(sample * 8388607.0f);
                    writer.Write((byte)(s24 & 0xFF));
                    writer.Write((byte)((s24 >> 8) & 0xFF));
                    writer.Write((byte)((s24 >> 16) & 0xFF));
                    break;

                case 32:
                    int s32 = (int)(sample * 2147483647.0f);
                    writer.Write(s32);
                    break;
            }
        }

        /// <summary>
        /// 指定されたWAVファイルのチャンネル数を取得する
        /// </summary>
        public static int GetChannels(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs);

            // RIFFヘッダー
            string riffId = Encoding.ASCII.GetString(reader.ReadBytes(4));
            if (riffId != "RIFF")
                throw new InvalidDataException("RIFFヘッダーが見つかりません。有効なWAVファイルではありません。");

            reader.ReadInt32(); // ファイルサイズ - 8
            string waveId = Encoding.ASCII.GetString(reader.ReadBytes(4));
            if (waveId != "WAVE")
                throw new InvalidDataException("WAVEフォーマット識別子が見つかりません。有効なWAVファイルではありません。");

            while (fs.Position < fs.Length)
            {
                if (fs.Length - fs.Position < 8)
                    break;

                string chunkId = Encoding.ASCII.GetString(reader.ReadBytes(4));
                int chunkSize = reader.ReadInt32();

                if (chunkId == "fmt ")
                {
                    int formatTag = reader.ReadInt16();
                    if (formatTag != 1) // PCMのみサポート
                        throw new InvalidDataException("非圧縮(PCM)フォーマットのみサポートしています。このファイルは圧縮フォーマットです。");

                    int channels = reader.ReadInt16();
                    return channels;
                }
                else
                {
                    fs.Seek(chunkSize, SeekOrigin.Current);
                }

                if (chunkSize % 2 != 0 && fs.Position < fs.Length)
                    fs.Seek(1, SeekOrigin.Current);
            }

            throw new InvalidDataException("フォーマットチャンクが見つかりません。");
        }
    }
}
