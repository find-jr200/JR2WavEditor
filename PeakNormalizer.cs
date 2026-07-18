using System;

namespace WavEditor
{
    /// <summary>
    /// 波形データに対してピークノーマライズを適用するクラス
    /// </summary>
    public class PeakNormalizer
    {
        private readonly float _targetPeak;

        /// <summary>
        /// 目標となる最大ピーク値を指定して初期化する
        /// </summary>
        /// <param name="targetPeak">目標ピーク値 (デフォルト 0.99f)</param>
        public PeakNormalizer(float targetPeak = 0.99f)
        {
            if (targetPeak <= 0f || targetPeak > 1.0f)
                throw new ArgumentOutOfRangeException(nameof(targetPeak), "目標ピーク値は 0 より大きく 1.0 以下の範囲でなければなりません。");

            _targetPeak = targetPeak;
        }

        /// <summary>
        /// 入力信号にピークノーマライズを適用する
        /// </summary>
        /// <param name="signal">入力波形データ (-1.0 ～ +1.0)</param>
        /// <returns>ノーマライズされた波形データ</returns>
        public float[] Apply(float[] signal)
        {
            if (signal == null || signal.Length == 0)
                return Array.Empty<float>();

            // 1. ピーク絶対値を探索
            float maxAbs = 0f;
            for (int i = 0; i < signal.Length; i++)
            {
                float absVal = Math.Abs(signal[i]);
                if (absVal > maxAbs)
                {
                    maxAbs = absVal;
                }
            }

            // 2. ピークが無音に近い場合は、そのままのクローンを返す
            if (maxAbs < 1e-7f)
            {
                return (float[])signal.Clone();
            }

            // 3. スケール倍率を計算して全サンプルに適用
            float scale = _targetPeak / maxAbs;
            float[] output = new float[signal.Length];
            for (int i = 0; i < signal.Length; i++)
            {
                output[i] = signal[i] * scale;
            }

            return output;
        }
    }
}
