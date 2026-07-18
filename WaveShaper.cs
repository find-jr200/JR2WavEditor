namespace WavEditor
{
    /// <summary>
    /// 歪んだ波形から本来の 1200Hz / 2400Hz の矩形波を再生成して整形するクラス
    /// </summary>
    public class WaveShaper
    {
        /// <summary>
        /// 自動波形整形を適用する
        /// </summary>
        /// <param name="signal">入力波形データ (-1.0 ～ +1.0)</param>
        /// <param name="sampleRate">サンプリング周波数 (Hz)</param>
        /// <returns>整形・再生成後の波形データ</returns>

        private readonly float limitLowVal = Constant.ShortLimit1200;
        private readonly float limitHighVal =Constant.LongLimit1200;


        public float[] Shape(float[] signal, int sampleRate)
        {
            if (signal == null || signal.Length == 0)
                return Array.Empty<float>();

            // T1 (1200Hz半周期のサンプル数) = sampleRate / (1200 * 2)
            double t1Samples = sampleRate / 2400.0;
            double limitLow = limitLowVal * t1Samples; // limitLowVal * T1
            double limitHigh = limitHighVal * t1Samples; // limitHighVal * T1

            // 理想的な半周期の出力サンプル数 (四捨五入)
            int count1200 = (int)Math.Round(t1Samples);
            int count2400 = (int)Math.Round(sampleRate / 4800.0);

            List<float> output = new List<float>(signal.Length);

            int start = 0;
            int currentSign = (signal[0] >= 0f) ? 1 : -1;

            for (int i = 1; i < signal.Length; i++)
            {
                int sign = (signal[i] >= 0f) ? 1 : -1;
                if (sign != currentSign)
                {
                    // ゼロクロス（正負の境界）を検出：直前の区間を処理
                    int samplePeriod = i - start;

                    // 区間内のサンプルの絶対値の最大値を算出
                    float maxAbs = 0f;
                    for (int k = start; k < i; k++)
                    {
                        float absVal = Math.Abs(signal[k]);
                        if (absVal > maxAbs) maxAbs = absVal;
                    }

                    ProcessPeriod(output, samplePeriod, currentSign, limitLow, limitHigh, count1200, count2400, maxAbs);

                    start = i;
                    currentSign = sign;
                }
            }

            // 最後の区間を処理
            int lastPeriod = signal.Length - start;
            if (lastPeriod > 0)
            {
                float maxAbs = 0f;
                for (int k = start; k < signal.Length; k++)
                {
                    float absVal = Math.Abs(signal[k]);
                    if (absVal > maxAbs) maxAbs = absVal;
                }
                ProcessPeriod(output, lastPeriod, currentSign, limitLow, limitHigh, count1200, count2400, maxAbs);
            }

            return output.ToArray();
        }

        /// <summary>
        /// ゼロクロス区間に対して仕様に基づいた矩形波または無音を出力バッファに追加する
        /// </summary>
        private void ProcessPeriod(
            List<float> output,
            int samplePeriod,
            int sign,
            double limitLow,
            double limitHigh,
            int count1200,
            int count2400,
            float maxAbs)
        {
            // 1. 絶対値の最大値が最大振幅の10% (0.1) 未満 → すべて振幅0で出力
            if (maxAbs < 0.1f)
            {
                for (int j = 0; j < samplePeriod; j++)
                {
                    output.Add(0f);
                }
                return;
            }

            // 最大振幅 (プラスなら 1.0, マイナスなら -1.0)
            float amplitude = (sign > 0) ? 1.0f : -1.0f;

            // 2. limitLowVal*T1 <= samplePeriod <= limitHighVal*T1 → 1200Hz矩形波の半周期を生成
            if (samplePeriod >= limitLow && samplePeriod <= limitHigh)
            {
                for (int j = 0; j < count1200; j++)
                {
                    output.Add(amplitude);
                }
            }
            // 3. samplePeriod < limitLowVal*T1 → 2400Hz矩形波の半周期を生成
            else if (samplePeriod < limitLow)
            {
                for (int j = 0; j < count2400; j++)
                {
                    output.Add(amplitude);
                }
            }
            // 4. limitHighVal*T1 < samplePeriod → 音声レベル0のデータを元のサンプル数分出力
            else
            {
                for (int j = 0; j < samplePeriod; j++)
                {
                    output.Add(0f);
                }
            }
        }
    }
}
