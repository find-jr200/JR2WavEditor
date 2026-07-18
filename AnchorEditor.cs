using System;

namespace WavEditor
{
    /// <summary>
    /// アンカーポイントの編集ロジックを管理するクラス
    /// </summary>
    public class AnchorEditor
    {
        /// <summary>アンカー間隔 (サンプル数)。デフォルトは3、1～10の範囲</summary>
        public int AnchorInterval { get; private set; } = Constant.DefaultAnchorInterval;

        /// <summary>
        /// アンカー間隔を1つ広げる
        /// </summary>
        /// <returns>変更が行われたかどうか</returns>
        public bool IncreaseInterval()
        {
            if (AnchorInterval < Constant.MaxAnchorInterval)
            {
                AnchorInterval++;
                return true;
            }
            return false;
        }

        /// <summary>
        /// アンカー間隔を1つ狭める
        /// </summary>
        /// <returns>変更が行われたかどうか</returns>
        public bool DecreaseInterval()
        {
            if (AnchorInterval > Constant.MinAnchorInterval)
            {
                AnchorInterval--;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 指定サンプルインデックスがアンカーポイントかどうか判定する
        /// </summary>
        public bool IsAnchorPoint(int sampleIndex)
        {
            return sampleIndex % AnchorInterval == 0;
        }

        /// <summary>
        /// 指定されたサンプルインデックスに最も近いアンカーポイントのインデックスを返す
        /// </summary>
        public int GetNearestAnchorIndex(int sampleIndex)
        {
            int lower = (sampleIndex / AnchorInterval) * AnchorInterval;
            int upper = lower + AnchorInterval;
            return (sampleIndex - lower <= upper - sampleIndex) ? lower : upper;
        }

        /// <summary>
        /// 指定範囲内のアンカーポイントインデックスを列挙する
        /// </summary>
        /// <param name="startSample">開始サンプルインデックス</param>
        /// <param name="endSample">終了サンプルインデックス（含む）</param>
        /// <param name="totalSamples">全体のサンプル数</param>
        /// <returns>アンカーポイントのサンプルインデックス列</returns>
        public int[] GetAnchorIndicesInRange(int startSample, int endSample, int totalSamples)
        {
            if (totalSamples == 0) return Array.Empty<int>();

            startSample = Math.Max(0, startSample);
            endSample = Math.Min(totalSamples - 1, endSample);

            int firstAnchor = ((startSample + AnchorInterval - 1) / AnchorInterval) * AnchorInterval;
            if (firstAnchor > endSample) return Array.Empty<int>();

            int count = ((endSample - firstAnchor) / AnchorInterval) + 1;
            int[] indices = new int[count];
            for (int i = 0; i < count; i++)
            {
                indices[i] = firstAnchor + i * AnchorInterval;
            }
            return indices;
        }

        /// <summary>
        /// アンカーポイントの値を変更し、前後のアンカー間を線形補間してサンプルデータを更新する
        /// </summary>
        /// <param name="samples">サンプルデータ配列</param>
        /// <param name="anchorSampleIndex">移動するアンカーポイントのサンプルインデックス</param>
        /// <param name="newValue">新しいサンプル値 (-1.0 ～ +1.0)</param>
        public void MoveAnchor(float[] samples, int anchorSampleIndex, float newValue)
        {
            if (samples == null || samples.Length == 0) return;
            if (anchorSampleIndex < 0 || anchorSampleIndex >= samples.Length) return;

            newValue = Math.Clamp(newValue, -1.0f, 1.0f);

            // アンカーポイントの値を設定
            samples[anchorSampleIndex] = newValue;

            // 前のアンカーからこのアンカーまでを補間
            int prevAnchor = anchorSampleIndex - AnchorInterval;
            if (prevAnchor >= 0)
            {
                InterpolateBetween(samples, prevAnchor, anchorSampleIndex);
            }
            else
            {
                // 先頭からこのアンカーまでを補間（先頭の値を保持）
                InterpolateBetween(samples, 0, anchorSampleIndex);
            }

            // このアンカーから次のアンカーまでを補間
            int nextAnchor = anchorSampleIndex + AnchorInterval;
            if (nextAnchor < samples.Length)
            {
                InterpolateBetween(samples, anchorSampleIndex, nextAnchor);
            }
            else
            {
                // このアンカーから末尾までを補間（末尾の値を保持）
                if (anchorSampleIndex < samples.Length - 1)
                {
                    InterpolateBetween(samples, anchorSampleIndex, samples.Length - 1);
                }
            }
        }

        /// <summary>
        /// 2つのアンカーポイント間を線形補間する
        /// </summary>
        private static void InterpolateBetween(float[] samples, int startIndex, int endIndex)
        {
            if (startIndex >= endIndex) return;

            float startVal = samples[startIndex];
            float endVal = samples[endIndex];
            int range = endIndex - startIndex;

            for (int i = 1; i < range; i++)
            {
                float t = (float)i / range;
                samples[startIndex + i] = startVal + (endVal - startVal) * t;
            }
        }
    }
}
