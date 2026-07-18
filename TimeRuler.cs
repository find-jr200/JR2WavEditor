using System;
using System.Drawing;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// 時間軸ゲージコントロール。10msecごとに目盛り、1secごとに秒数ラベルを表示する。
    /// </summary>
    public class TimeRuler : Control
    {
        /// <summary>サンプリング周波数</summary>
        public int SampleRate { get; set; } = 44100;

        /// <summary>表示の開始サンプルインデックス</summary>
        public int ScrollPosition { get; set; } = 0;

        /// <summary>表示間隔 (サンプル間のピクセル数 = 1 + ブランク)</summary>
        public int DisplayInterval { get; set; } = 2;

        private readonly Font _labelFont = new Font("Segoe UI", 8f);
        private readonly Pen _majorTickPen = new Pen(Color.FromArgb(200, 200, 200), 1f);
        private readonly Pen _minorTickPen = new Pen(Color.FromArgb(130, 130, 130), 1f);
        private readonly Brush _labelBrush = new SolidBrush(Color.FromArgb(220, 220, 220));
        private readonly Brush _bgBrush = new SolidBrush(Color.FromArgb(35, 35, 40));

        public TimeRuler()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Height = 28;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.FillRectangle(_bgBrush, ClientRectangle);

            if (SampleRate <= 0) return;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            // 10msecあたりのサンプル数
            double samplesPerMs = SampleRate / 1000.0;
            double samplesPer10Ms = samplesPerMs * 10;
            double samplesPer1Sec = SampleRate;

            // 描画: 各ピクセルXについて対応するサンプルを計算し、目盛り位置を確認
            for (int x = 0; x < w; x++)
            {
                int sampleIndex = ScrollPosition + x / DisplayInterval;
                double timeMs = (double)sampleIndex / SampleRate * 1000.0;

                // 1秒ごとの主目盛り
                double timeSec = (double)sampleIndex / SampleRate;
                int prevSampleIndex = ScrollPosition + (x - 1) / DisplayInterval;

                // X座標に対応するサンプルの時間をチェック
                int currentSecMark = (int)(sampleIndex / samplesPer1Sec);
                int prevSecMark = x > 0 ? (int)(prevSampleIndex / samplesPer1Sec) : -1;

                if (currentSecMark != prevSecMark && x > 0)
                {
                    // 1秒ごとの主目盛り
                    g.DrawLine(_majorTickPen, x, 0, x, h);
                    string label = $"{currentSecMark}s";
                    g.DrawString(label, _labelFont, _labelBrush, x + 2, 2);
                }
                else
                {
                    // 10msecごとの副目盛り
                    int current10MsMark = (int)(sampleIndex / samplesPer10Ms);
                    int prev10MsMark = x > 0 ? (int)(prevSampleIndex / samplesPer10Ms) : -1;

                    if (current10MsMark != prev10MsMark && x > 0)
                    {
                        g.DrawLine(_minorTickPen, x, h / 2, x, h);
                        int msVal = (current10MsMark * 10) % 1000;
                        if (msVal != 0)
                        {
                            string label = $"{currentSecMark}s{msVal}m";
                            g.DrawString(label, _labelFont, _labelBrush, x + 2, h / 2 + 2);
                        }
                    }
                }
            }

            // 下端にライン
            g.DrawLine(_majorTickPen, 0, h - 1, w, h - 1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _labelFont.Dispose();
                _majorTickPen.Dispose();
                _minorTickPen.Dispose();
                _labelBrush.Dispose();
                _bgBrush.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
