using System;

namespace WavEditor
{
    /// <summary>
    /// カイザー窓関数を用いたFIRローパスフィルタを適用するクラス
    /// </summary>
    public class KaiserLpf
    {
        private readonly int _nTaps;
        private readonly double _cutoffRatio; // サンプリング周波数に対する遮断周波数の割合 (0.0 ～ 0.5)
        private readonly double _beta; // カイザー窓のパラメータ (ベータ値)

        /// <summary>
        /// ローパスフィルタのパラメータを設定するコンストラクタ
        /// </summary>
        /// <param name="nTaps">タップ数 (デフォルト 200)</param>
        /// <param name="cutoffRatio">遮断周波数のサンプリング周波数に対する割合 (デフォルト 0.4 = ナイキスト周波数の80%)</param>
        /// <param name="beta">カイザー窓のベータパラメータ (デフォルト 5.0)</param>
        public KaiserLpf(int nTaps = 200, double cutoffRatio = 0.4, double beta = 5.0)
        {
            if (nTaps <= 0) throw new ArgumentException("タップ数は1以上である必要があります。", nameof(nTaps));
            if (cutoffRatio <= 0.0 || cutoffRatio >= 0.5) throw new ArgumentException("カットオフ比率は0.0より大きく0.5未満である必要があります。", nameof(cutoffRatio));
            if (beta < 0.5 || beta > 15.0) throw new ArgumentException("ベータ値は0.5から15.0の範囲である必要があります。", nameof(beta));

            _nTaps = nTaps;
            _cutoffRatio = cutoffRatio;
            _beta = beta;
        }

        /// <summary>
        /// 入力信号にFIRローパスフィルタを適用する
        /// </summary>
        /// <param name="signal">入力波形データ (-1.0 ～ +1.0)</param>
        /// <param name="sampleRate">サンプリング周波数 (Hz)</param>
        /// <returns>フィルタ適用後の波形データ</returns>
        public float[] ApplyFilter(float[] signal, int sampleRate)
        {
            if (signal == null || signal.Length == 0) return Array.Empty<float>();

            // フィルタ設計
            double[] h = DesignFilter();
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
        /// 窓関数法によるカイザー窓FIRローパスフィルタの設計
        /// </summary>
        private double[] DesignFilter()
        {
            double[] h = new double[_nTaps];
            double tau = (_nTaps - 1) / 2.0;

            // 遮断角周波数の計算 (正規化角周波数)
            // cutoffRatio = 0.4 のとき、wc = 2 * PI * 0.4 = 0.8 * PI
            double wc = 2.0 * Math.PI * _cutoffRatio;

            double i0Beta = I0(_beta);

            for (int n = 0; n < _nTaps; n++)
            {
                // 1. 理想的なローパスフィルタのインパルス応答 hd[n]
                double hd;
                double diff = n - tau;
                if (Math.Abs(diff) < 1e-9)
                {
                    hd = wc / Math.PI;
                }
                else
                {
                    hd = Math.Sin(wc * diff) / (Math.PI * diff);
                }

                // 2. カイザー窓関数の計算
                double term = (2.0 * n) / (_nTaps - 1) - 1.0;
                double windowValue = I0(_beta * Math.Sqrt(Math.Max(0.0, 1.0 - term * term))) / i0Beta;

                // 3. 理想のインパルス応答に窓関数を適用
                h[n] = hd * windowValue;
            }

            // 4. DCゲイン（f=0におけるゲイン、すなわち係数の総和）を 1.0 (0dB) に正規化
            double sumCoef = 0;
            for (int n = 0; n < _nTaps; n++)
            {
                sumCoef += h[n];
            }

            if (Math.Abs(sumCoef) > 1e-7)
            {
                for (int n = 0; n < _nTaps; n++)
                {
                    h[n] /= sumCoef;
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
