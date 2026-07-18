using System;

namespace WavEditor
{
    /// <summary>
    /// カイザー窓を用いたFIRバンドパスフィルタを適用するクラス
    /// </summary>
    public class KaiserBpf : IBpfFilter
    {
        private readonly int _nTaps;
        private readonly double _lowCutoff;
        private readonly double _highCutoff;
        private readonly double _beta; // カイザー窓のパラメータ (ベータ値)

        /// <summary>
        /// バンドパスフィルタのパラメータを設定するコンストラクタ
        /// </summary>
        /// <param name="nTaps">タップ数 (デフォルト 200)</param>
        /// <param name="lowCutoff">通過帯域の下限周波数 (Hz, デフォルト 500)</param>
        /// <param name="highCutoff">通過帯域の上限周波数 (Hz, デフォルト 10000)</param>
        /// <param name="beta">カイザー窓のベータパラメータ (デフォルト 5.0)</param>
        public KaiserBpf(int nTaps = 200, double lowCutoff = 500, double highCutoff = 10000, double beta = 5.0)
        {
            if (nTaps <= 0) throw new ArgumentException("タップ数は1以上である必要があります。", nameof(nTaps));
            if (lowCutoff >= highCutoff) throw new ArgumentException("下限周波数は上限周波数より小さくなければなりません。");
            if (beta < 0.5 || beta > 15.0) throw new ArgumentException("ベータ値は0.5から15.0の範囲である必要があります。", nameof(beta));

            _nTaps = nTaps;
            _lowCutoff = lowCutoff;
            _highCutoff = highCutoff;
            _beta = beta;
        }

        /// <summary>
        /// 入力信号にFIRバンドパスフィルタを適用する
        /// </summary>
        /// <param name="signal">入力波形データ (-1.0 ～ +1.0)</param>
        /// <param name="sampleRate">サンプリング周波数 (Hz)</param>
        /// <returns>フィルタ適用後の波形データ</returns>
        public float[] ApplyFilter(float[] signal, int sampleRate)
        {
            if (signal == null || signal.Length == 0) return Array.Empty<float>();

            // フィルタ設計
            double[] h = DesignFilter(sampleRate);
            int delay = _nTaps / 2; // 遅延補正用のシフト量

            float[] output = new float[signal.Length];

            // 畳み込み演算 (境界は端点値でパディング)
            for (int t = 0; t < signal.Length; t++)
            {
                double sum = 0;
                for (int n = 0; n < _nTaps; n++)
                {
                    int idx = t - n + delay;
                    if (idx < 0) idx = 0;
                    else if (idx >= signal.Length) idx = signal.Length - 1;

                    sum += h[n] * signal[idx];
                }
                output[t] = (float)sum;
            }

            return output;
        }

        /// <summary>
        /// 窓関数法によるカイザー窓FIRバンドパスフィルタの設計
        /// </summary>
        private double[] DesignFilter(int sampleRate)
        {
            double[] h = new double[_nTaps];
            double tau = (_nTaps - 1) / 2.0;

            // 各遮断角周波数の計算 (正規化角周波数)
            double wc1 = 2.0 * Math.PI * _lowCutoff / sampleRate;
            double wc2 = 2.0 * Math.PI * _highCutoff / sampleRate;

            double i0Beta = I0(_beta);

            for (int n = 0; n < _nTaps; n++)
            {
                // 1. 理想的なバンドパスフィルタのインパルス応答 hd[n]
                double hd;
                double diff = n - tau;
                if (Math.Abs(diff) < 1e-9)
                {
                    hd = (wc2 - wc1) / Math.PI;
                }
                else
                {
                    hd = (Math.Sin(wc2 * diff) - Math.Sin(wc1 * diff)) / (Math.PI * diff);
                }

                // 2. カイザー窓関数の計算
                double term = (2.0 * n) / (_nTaps - 1) - 1.0;
                double windowValue = I0(_beta * Math.Sqrt(Math.Max(0.0, 1.0 - term * term))) / i0Beta;

                // 3. 理想のインパルス応答に窓関数を適用
                h[n] = hd * windowValue;
            }

            // 4. 中心周波数でのゲインを 1.0 (0dB) にするために正規化 (他のBPFと揃える)
            double fc1 = _lowCutoff / sampleRate;
            double fc2 = _highCutoff / sampleRate;
            double f0 = Math.Sqrt(fc1 * fc2); // 中心周波数 (幾何平均)
            double omegaCenter = 2.0 * Math.PI * f0;
            double gainReal = 0;
            for (int n = 0; n < _nTaps; n++)
            {
                gainReal += h[n] * Math.Cos(omegaCenter * (n - tau));
            }

            if (Math.Abs(gainReal) > 1e-7)
            {
                for (int n = 0; n < _nTaps; n++)
                {
                    h[n] /= gainReal;
                }
            }

            return h;
        }

        /// <summary>
        /// 第1種変形ベッセル関数の第0次項 I0(x) の近似計算
        /// </summary>
        private static double I0(double x)
        {
            double sum = 1.0;
            double u = 1.0;
            for (int k = 1; k <= 30; k++)
            {
                u *= (x / 2.0) / k;
                sum += u * u;
            }
            return sum;
        }
    }
}
