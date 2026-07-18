using System;
using System.Collections.Generic;

namespace WavEditor
{
    /// <summary>
    /// WAVデータからJR-200テープフォーマットの各ブロックの範囲を検出するクラス
    /// </summary>
    public static class BlockDetector
    {
        private enum HpType
        {
            Hz2400,
            Hz1200,
            Silence,
            Unknown
        }

        private struct HalfPeriod
        {
            public int SampleIndex;
            public int Duration;
            public HpType Type;
        }

        /// <summary>
        /// サンプルデータからブロック（ヘッダ、データ、フッタ）の範囲をパースして返す
        /// </summary>
        public static List<BlockRange> DetectBlocks(float[] samples, int sampleRate)
        {
            var blocks = new List<BlockRange>();
            if (samples == null || samples.Length == 0) return blocks;

            // 1. 半周期の検出
            double hp2400 = sampleRate / 4800.0;
            double hp1200 = sampleRate / 2400.0;
            var hps = new List<HalfPeriod>();

            int start = 0;
            int currentSign = samples[0] >= 0f ? 1 : -1;
            float silenceThreshold = 0.1f;

            for (int i = 1; i < samples.Length; i++)
            {
                int sign = samples[i] >= 0f ? 1 : -1;
                if (sign != currentSign)
                {
                    int duration = i - start;

                    float maxAbs = 0f;
                    for (int k = start; k < i; k++)
                    {
                        float abs = Math.Abs(samples[k]);
                        if (abs > maxAbs) maxAbs = abs;
                    }

                    HpType type;
                    if (maxAbs < silenceThreshold)
                    {
                        type = HpType.Silence;
                    }
                    else
                    {
                        double mid = (hp2400 + hp1200) / 2.0;
                        if (duration < hp2400 * Constant.ShortLimit2400 || duration > hp1200 * Constant.LongLimit1200) // 2400ボー時のブロック最後に問題が起きるためConstant.LongLimit1200だったものを2.3に変更してみる
                            type = HpType.Unknown;
                        else
                            type = duration < mid ? HpType.Hz2400 : HpType.Hz1200;
                    }

                    hps.Add(new HalfPeriod { SampleIndex = start, Duration = duration, Type = type });
                    start = i;
                    currentSign = sign;
                }
            }

            // 2. ブロックパース (CjrConverter.cs の DecodeBlocks を模倣)
            int pos = 0;
            int baudRate = 600;
            bool headerRead = false;

            while (pos < hps.Count)
            {
                // リーダー検出
                pos = FindLeader(hps, pos);
                if (pos >= hps.Count) break;

                int blockStartPos = pos;
                int blockStartSample = hps[blockStartPos].SampleIndex;
                int unitsPerBit = (baudRate == 600) ? 8 : 2;

                var blockBytes = new List<byte>();
                bool ok = true;

                for (int i = 0; i < 4; i++)
                {
                    int b = ReadOneByte(hps, ref pos, unitsPerBit);
                    if (b < 0) { ok = false; break; }
                    blockBytes.Add((byte)b);
                }

                if (!ok || blockBytes.Count < 4)
                {
                    pos = blockStartPos + 1; // 誤検出を飛ばして進む
                    continue;
                }

                if (blockBytes[0] != 0x02 || blockBytes[1] != 0x2A)
                {
                    pos = blockStartPos + 1;
                    continue;
                }

                int blockNo = blockBytes[2];

                if (blockNo == 0x00 && !headerRead)
                {
                    // ヘッダブロック
                    for (int i = 0; i < 29; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) { ok = false; break; }
                        blockBytes.Add((byte)b);
                    }

                    if (ok && blockBytes.Count == 33)
                    {
                        int blockEndSample = GetSampleIndex(hps, pos);
                        blocks.Add(new BlockRange 
                        { 
                            Name = "ヘッダブロック", 
                            StartSample = blockStartSample, 
                            EndSample = blockEndSample 
                        });
                        baudRate = (blockBytes[23] == 0x00) ? 2400 : 600;
                        headerRead = true;
                    }
                    else
                    {
                        pos = blockStartPos + 1;
                    }
                }
                else if (blockNo == 0xFF)
                {
                    // フッタブロック
                    for (int i = 0; i < 2; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) { ok = false; break; }
                        blockBytes.Add((byte)b);
                    }

                    if (ok && blockBytes.Count == 6)
                    {
                        int blockEndSample = GetSampleIndex(hps, pos);
                        blocks.Add(new BlockRange 
                        { 
                            Name = "フッタブロック", 
                            StartSample = blockStartSample, 
                            EndSample = blockEndSample 
                        });
                    }
                    else
                    {
                        pos = blockStartPos + 1;
                    }
                }
                else
                {
                    // データブロック
                    int dataSize = blockBytes[3];
                    if (dataSize == 0) dataSize = 256;

                    int remaining = 2 + dataSize + 1;
                    for (int i = 0; i < remaining; i++)
                    {
                        int b = ReadOneByte(hps, ref pos, unitsPerBit);
                        if (b < 0) { ok = false; break; }
                        blockBytes.Add((byte)b);
                    }

                    int expectedSize = 6 + dataSize + 1;
                    if (ok && blockBytes.Count == expectedSize)
                    {
                        int blockEndSample = GetSampleIndex(hps, pos);
                        blocks.Add(new BlockRange 
                        { 
                            Name = $"データブロック{blockNo}", 
                            StartSample = blockStartSample, 
                            EndSample = blockEndSample 
                        });
                    }
                    else
                    {
                        pos = blockStartPos + 1;
                    }
                }
            }

            return blocks;
        }

        private static int FindLeader(List<HalfPeriod> hps, int pos)
        {
            int minLeader = 10;
            while (pos < hps.Count)
            {
                if (hps[pos].Type != HpType.Hz1200)
                {
                    pos++;
                    continue;
                }

                int start = pos;
                while (pos < hps.Count && hps[pos].Type == HpType.Hz1200)
                {
                    pos++;
                }

                int count = pos - start;
                if (count >= minLeader)
                {
                    return pos;
                }
            }
            return pos;
        }

        private static int ReadOneByte(List<HalfPeriod> hps, ref int pos, int unitsPerBit)
        {
            if (pos >= hps.Count) return -1;

            int bitCount = 1 + 8 + 3; // Start(1) + Data(8) + Stop(3)
            int expectedUnits = bitCount * unitsPerBit;

            int startPos = pos;
            int totalUnits = 0;

            while (pos < hps.Count && totalUnits < expectedUnits)
            {
                int u = (hps[pos].Type == HpType.Hz2400) ? 1 : ((hps[pos].Type == HpType.Hz1200) ? 2 : 0);
                if (u == 0) break;
                totalUnits += u;
                pos++;
            }

            if (totalUnits != expectedUnits)
            {
                pos = startPos;
                return -1;
            }

            int hpIdx = startPos;
            var bits = new List<int>();

            for (int b = 0; b < bitCount; b++)
            {
                int bitUnits = 0;
                var bitHps = new List<HalfPeriod>();
                while (hpIdx < pos && bitUnits < unitsPerBit)
                {
                    int u = (hps[hpIdx].Type == HpType.Hz2400) ? 1 : 2;
                    bitUnits += u;
                    bitHps.Add(hps[hpIdx]);
                    hpIdx++;
                }

                if (bitUnits != unitsPerBit) return -1;

                int hz2400Count = 0;
                foreach (var hp in bitHps)
                {
                    if (hp.Type == HpType.Hz2400) hz2400Count++;
                }

                bits.Add(hz2400Count > bitHps.Count / 2 ? 0 : 1);
            }

            if (bits[0] != 0) return -1;
            if (bits[9] != 1 || bits[10] != 1 || bits[11] != 1) return -1;

            int data = 0;
            for (int i = 0; i < 8; i++)
            {
                data |= (bits[i + 1] << i);
            }

            return data;
        }

        private static int GetSampleIndex(List<HalfPeriod> hps, int pos)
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
    }

    /// <summary>
    /// ブロックの範囲データ
    /// </summary>
    public class BlockRange
    {
        public string Name { get; set; } = "";
        public int StartSample { get; set; }
        public int EndSample { get; set; }
    }
}
