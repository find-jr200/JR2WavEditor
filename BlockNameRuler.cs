using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// ゲージの上にデータごとのブロック（ヘッダブロック、データブロック、フッタブロック）の名称を繰り返し描画するエリア
    /// </summary>
    public class BlockNameRuler : UserControl
    {
        private List<BlockRange> _blocks = new List<BlockRange>();
        private int _scrollPosition = 0;
        private int _displayInterval = 3;

        private readonly Brush _bgBrush = new SolidBrush(Color.FromArgb(25, 25, 30));
        private readonly Pen _borderPen = new Pen(Color.FromArgb(50, 50, 55));
        private readonly Pen _gridPen = new Pen(Color.FromArgb(60, 150, 200, 100)); // 透明度のある青い境界線
        private readonly Brush _textBrush = new SolidBrush(Color.FromArgb(0, 200, 255)); // 明るい水色テキスト
        private readonly Font _font = new Font("Segoe UI", 9f, FontStyle.Bold);

        public BlockNameRuler()
        {
            this.DoubleBuffered = true;
            this.Height = 22; // 22ピクセルの高さ
            this.Dock = DockStyle.Top;
        }

        /// <summary>
        /// 描画対象のブロックリストを設定する
        /// </summary>
        public void SetBlocks(List<BlockRange> blocks)
        {
            _blocks = blocks ?? new List<BlockRange>();
            Invalidate();
        }

        /// <summary>
        /// 現在のスクロール・ズーム（表示間隔）を更新し再描画する
        /// </summary>
        public void UpdatePosition(int scrollPos, int displayInterval)
        {
            _scrollPosition = scrollPos;
            _displayInterval = displayInterval;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            // 背景
            g.FillRectangle(_bgBrush, ClientRectangle);
            g.DrawLine(_borderPen, 0, h - 1, w, h - 1);

            if (_blocks == null || _blocks.Count == 0) return;

            foreach (var block in _blocks)
            {
                int startSample = block.StartSample;
                int endSample = block.EndSample;

                // 描画X座標を計算 (1サンプルあたり_displayIntervalピクセル)
                int xStart = (startSample - _scrollPosition) * _displayInterval;
                int xEnd = (endSample - _scrollPosition) * _displayInterval;

                // 画面外のブロックはスキップ
                if (xEnd < 0 || xStart > w) continue;

                // クリップ（描画の安全範囲を切り抜く）
                int drawXStart = Math.Max(0, xStart);
                int drawXEnd = Math.Min(w, xEnd);
                int drawWidth = drawXEnd - drawXStart;

                if (drawWidth <= 0) continue;

                // ブロックの開始・終了位置の境界線
                if (xStart >= 0)
                {
                    g.DrawLine(_gridPen, xStart, 0, xStart, h);
                }
                if (xEnd <= w)
                {
                    g.DrawLine(_gridPen, xEnd, 0, xEnd, h);
                }

                // 繰り返し描画するテキスト
                string displayName = block.Name;
                if (LanguageManager.CurrentLanguage == AppLanguage.English)
                {
                    if (displayName == "ヘッダブロック")
                        displayName = "Header Block";
                    else if (displayName == "フッタブロック")
                        displayName = "Footer Block";
                    else if (displayName.StartsWith("データブロック"))
                        displayName = "Data Block " + displayName.Substring("データブロック".Length);
                }
                string text = displayName + "　　";
                SizeF textSize = g.MeasureString(text, _font);
                if (textSize.Width <= 0) continue;

                // クリップを設定して、文字がブロックの境界をはみ出さないようにする
                var prevClip = g.Clip;
                g.SetClip(new Rectangle(drawXStart, 0, drawWidth, h));

                // xStartからxEndまで、テキストを隙間なく繰り返す
                float currentX = xStart;
                while (currentX < xEnd)
                {
                    g.DrawString(text, _font, _textBrush, currentX, (h - textSize.Height) / 2f);
                    currentX += textSize.Width;
                }

                g.Clip = prevClip;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _bgBrush.Dispose();
                _borderPen.Dispose();
                _gridPen.Dispose();
                _textBrush.Dispose();
                _font.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
