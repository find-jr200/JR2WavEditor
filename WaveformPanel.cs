using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// WAV波形を表示し、アンカーポイントのドラッグ編集を行うカスタムコントロール
    /// </summary>
    public class WaveformPanel : Control
    {
        /// <summary>表示するサンプルデータ</summary>
        public float[]? Samples { get; set; }

        /// <summary>アンカーエディタ</summary>
        public AnchorEditor? AnchorEditor { get; set; }

        /// <summary>スクロール位置 (開始サンプルインデックス)</summary>
        public int ScrollPosition { get; set; } = 0;

        /// <summary>表示間隔 (サンプル間のピクセル数)。デフォルト2（1ドット表示+1ブランク）</summary>
        public int DisplayInterval { get; set; } = Constant.DefaultDisplayInterval;

        /// <summary>アンカーが移動されたときのイベント</summary>
        public event EventHandler? AnchorMoved;

        /// <summary>スクロール要求イベント</summary>
        public event EventHandler<int>? ScrollRequested;

        /// <summary>選択範囲が変更されたときのイベント</summary>
        public event EventHandler? SelectionChanged;

        /// <summary>表示可能なサンプル数を返す</summary>
        public int VisibleSampleCount => ClientSize.Width / DisplayInterval;

        // 選択範囲 (サンプルインデックス)
        public int? SelectionStart { get; set; }
        public int? SelectionEnd { get; set; }

        /// <summary>選択範囲内を右クリックしたときに表示するコンテキストメニュー</summary>
        public ContextMenuStrip? SelectionContextMenu { get; set; }

        // ドラッグ状態
        private enum DragMode
        {
            None,
            Anchor,
            SelectionRange,
            SelectionStartMarker,
            SelectionEndMarker
        }
        private DragMode _currentDragMode = DragMode.None;
        private int _draggingAnchorIndex = -1;
        private int _dragStartIdx = -1;

        // 自動スクロール用のタイマー
        private readonly System.Windows.Forms.Timer _scrollTimer;

        // 描画用リソース
        private readonly Pen _waveformPen = new Pen(Color.FromArgb(0, 200, 120), 1f);
        private readonly Pen _centerLinePen = new Pen(Color.FromArgb(60, 60, 70), 1f);
        private readonly Pen _anchorLinePen = new Pen(Color.FromArgb(80, 80, 100), 1f);
        private readonly Brush _bgBrush = new SolidBrush(Color.FromArgb(25, 25, 30));
        private readonly Brush _anchorBrush = new SolidBrush(Color.FromArgb(255, 100, 80));
        private readonly Brush _anchorDragBrush = new SolidBrush(Color.FromArgb(255, 200, 50));
        private readonly Pen _anchorConnectPen = new Pen(Color.FromArgb(100, 255, 100, 80), 1f);

        private readonly Brush _selectionBgBrush = new SolidBrush(Color.FromArgb(50, 255, 255, 150)); // 薄い黄色
        private readonly Brush _startMarkerBrush = new SolidBrush(Color.FromArgb(255, 50, 50)); // 赤い三角
        private readonly Brush _endMarkerBrush = new SolidBrush(Color.FromArgb(50, 100, 255)); // 青い三角

        // アンカーマーカーのヒット判定用サイズ（ピクセル）
        private const int AnchorMarkerSize = 6;
        private const int AnchorHitRadius = 8;

        public WaveformPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Cursor = Cursors.Cross;

            _scrollTimer = new System.Windows.Forms.Timer();
            _scrollTimer.Interval = 200;
            _scrollTimer.Tick += ScrollTimer_Tick;
        }

        private void ScrollTimer_Tick(object? sender, EventArgs e)
        {
            if (Samples == null) return;

            Point pt = PointToClient(Cursor.Position);
            int visible = VisibleSampleCount;
            int currentScroll = ScrollPosition;
            int newScroll = currentScroll;

            if (pt.X < 0)
            {
                newScroll = Math.Max(0, currentScroll - visible);
            }
            else if (pt.X > ClientSize.Width)
            {
                int maxScroll = Math.Max(0, Samples.Length - visible);
                newScroll = Math.Min(maxScroll, currentScroll + visible);
            }

            if (newScroll != currentScroll)
            {
                ScrollRequested?.Invoke(this, newScroll);
                UpdateSelectionFromMouse(pt.X);
            }
        }

        private void UpdateSelectionFromMouse(int mouseX)
        {
            if (Samples == null) return;
            int sampleIdx = ScrollPosition + (mouseX / DisplayInterval);
            sampleIdx = Math.Clamp(sampleIdx, 0, Samples.Length - 1);

            if (_currentDragMode == DragMode.SelectionRange)
            {
                SelectionEnd = sampleIdx;
            }
            else if (_currentDragMode == DragMode.SelectionStartMarker)
            {
                SelectionStart = sampleIdx;
            }
            else if (_currentDragMode == DragMode.SelectionEndMarker)
            {
                SelectionEnd = sampleIdx;
            }
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            float centerY = h / 2f - 5f;

            // 背景
            g.FillRectangle(_bgBrush, ClientRectangle);

            if (Samples == null || Samples.Length == 0)
            {
                // 中央ライン (無音レベル)
                g.DrawLine(_centerLinePen, 0, centerY, w, centerY);
                return;
            }

            // 選択範囲の背景塗りつぶし (黄色)
            if (SelectionStart != null && SelectionEnd != null)
            {
                int min = Math.Min(SelectionStart.Value, SelectionEnd.Value);
                int max = Math.Max(SelectionStart.Value, SelectionEnd.Value);

                int xStart = (min - ScrollPosition) * DisplayInterval;
                int xEnd = (max - ScrollPosition) * DisplayInterval;

                int drawStart = Math.Max(0, xStart);
                int drawEnd = Math.Min(w, xEnd);

                if (drawEnd > drawStart)
                {
                    g.FillRectangle(_selectionBgBrush, drawStart, 0, drawEnd - drawStart, h);
                }
            }

            // 中央ライン (無音レベル)
            g.DrawLine(_centerLinePen, 0, centerY, w, centerY);

            // 波形描画
            int visibleSamples = VisibleSampleCount;

            // アンカー接続ライン
            if (AnchorEditor != null)
            {
                int endSample = Math.Min(ScrollPosition + visibleSamples, Samples.Length - 1);
                int[] anchorIndices = AnchorEditor.GetAnchorIndicesInRange(ScrollPosition, endSample, Samples.Length);

                // アンカー間の接続線を描画
                if (anchorIndices.Length >= 2)
                {
                    for (int i = 0; i < anchorIndices.Length - 1; i++)
                    {
                        int idx1 = anchorIndices[i];
                        int idx2 = anchorIndices[i + 1];
                        int x1 = (idx1 - ScrollPosition) * DisplayInterval;
                        int x2 = (idx2 - ScrollPosition) * DisplayInterval;
                        float y1 = centerY - Samples[idx1] * (centerY - 10);
                        float y2 = centerY - Samples[idx2] * (centerY - 10);
                        g.DrawLine(_anchorConnectPen, x1, y1, x2, y2);
                    }
                }
            }

            // サンプルドット描画
            for (int i = 0; i < visibleSamples; i++)
            {
                int sampleIndex = ScrollPosition + i;
                if (sampleIndex >= Samples.Length) break;

                int x = i * DisplayInterval;
                float value = Samples[sampleIndex];
                float y = centerY - value * (centerY - 10); // 上下に10pxのマージン

                // ドットを描画 (1ピクセルの矩形)
                g.FillRectangle(_waveformPen.Brush, x, y, 1, 1);
            }

            // アンカーポイント描画
            if (AnchorEditor != null)
            {
                int endSample = Math.Min(ScrollPosition + visibleSamples, Samples.Length - 1);
                int[] anchorIndices = AnchorEditor.GetAnchorIndicesInRange(ScrollPosition, endSample, Samples.Length);

                foreach (int anchorIdx in anchorIndices)
                {
                    int x = (anchorIdx - ScrollPosition) * DisplayInterval;
                    float value = Samples[anchorIdx];
                    float y = centerY - value * (centerY - 10);

                    // 縦ガイドライン
                    g.DrawLine(_anchorLinePen, x, 0, x, h);

                    // アンカーマーカー (菱形)
                    Brush brush = (_currentDragMode == DragMode.Anchor && _draggingAnchorIndex == anchorIdx) ? _anchorDragBrush : _anchorBrush;
                    PointF[] diamond = new PointF[]
                    {
                        new PointF(x, y - AnchorMarkerSize),
                        new PointF(x + AnchorMarkerSize, y),
                        new PointF(x, y + AnchorMarkerSize),
                        new PointF(x - AnchorMarkerSize, y),
                    };
                    g.FillPolygon(brush, diamond);
                }
            }

            // 選択開始マーカー (赤い上向き三角)
            if (SelectionStart != null)
            {
                int x = (SelectionStart.Value - ScrollPosition) * DisplayInterval;
                if (x >= 0 && x <= w)
                {
                    PointF[] triangle = new PointF[]
                    {
                        new PointF(x, h - 10),
                        new PointF(x - 5, h),
                        new PointF(x + 5, h)
                    };
                    g.FillPolygon(_startMarkerBrush, triangle);
                }
            }

            // 選択終了マーカー (青い上向き三角)
            if (SelectionEnd != null)
            {
                int x = (SelectionEnd.Value - ScrollPosition) * DisplayInterval;
                if (x >= 0 && x <= w)
                {
                    PointF[] triangle = new PointF[]
                    {
                        new PointF(x, h - 10),
                        new PointF(x - 5, h),
                        new PointF(x + 5, h)
                    };
                    g.FillPolygon(_endMarkerBrush, triangle);
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Right)
            {
                if (Samples == null || SelectionContextMenu == null) return;

                // 選択範囲が存在し、クリックされた位置がその範囲内か判定
                if (SelectionStart != null && SelectionEnd != null)
                {
                    int rightClickIdx = ScrollPosition + (e.X / DisplayInterval);
                    rightClickIdx = Math.Clamp(rightClickIdx, 0, Samples.Length - 1);

                    int min = Math.Min(SelectionStart.Value, SelectionEnd.Value);
                    int max = Math.Max(SelectionStart.Value, SelectionEnd.Value);

                    if (rightClickIdx >= min && rightClickIdx <= max)
                    {
                        SelectionContextMenu.Show(this, e.Location);
                    }
                }
                return;
            }

            if (e.Button != MouseButtons.Left) return;
            if (Samples == null) return;

            // Shift+クリックによる範囲選択の作成・変更
            if ((ModifierKeys & Keys.Shift) == Keys.Shift)
            {
                if (SelectionStart != null)
                {
                    int shiftClickIdx = ScrollPosition + (e.X / DisplayInterval);
                    shiftClickIdx = Math.Clamp(shiftClickIdx, 0, Samples.Length - 1);

                    if (shiftClickIdx != SelectionStart.Value)
                    {
                        SelectionEnd = shiftClickIdx;
                        _currentDragMode = DragMode.SelectionEndMarker;
                    }
                    else
                    {
                        SelectionEnd = null;
                        _currentDragMode = DragMode.None;
                    }
                    Invalidate();
                    SelectionChanged?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }

            // 1. アンカーポイントのドラッグ判定 (優先)
            if (AnchorEditor != null)
            {
                int clickedAnchor = FindAnchorAtPosition(e.X, e.Y);
                if (clickedAnchor >= 0)
                {
                    _currentDragMode = DragMode.Anchor;
                    _draggingAnchorIndex = clickedAnchor;
                    Cursor = Cursors.SizeNS;
                    Invalidate();
                    return;
                }
            }

            int clickIdx = ScrollPosition + (e.X / DisplayInterval);
            clickIdx = Math.Clamp(clickIdx, 0, Samples.Length - 1);
            int h = ClientSize.Height;

            // 2. 選択開始マーカー (赤い三角) のドラッグ判定
            if (SelectionStart != null && e.Y >= h - 15)
            {
                int startX = (SelectionStart.Value - ScrollPosition) * DisplayInterval;
                if (Math.Abs(e.X - startX) <= 8)
                {
                    _currentDragMode = DragMode.SelectionStartMarker;
                    Cursor = Cursors.SizeWE;
                    return;
                }
            }

            // 3. 選択終了マーカー (青い三角) のドラッグ判定
            if (SelectionEnd != null && e.Y >= h - 15)
            {
                int endX = (SelectionEnd.Value - ScrollPosition) * DisplayInterval;
                if (Math.Abs(e.X - endX) <= 8)
                {
                    _currentDragMode = DragMode.SelectionEndMarker;
                    Cursor = Cursors.SizeWE;
                    return;
                }
            }

            // 4. どこをクリックしても現在の選択範囲を解除し、新規の単独選択ポイントを設定 (ドラッグ開始点とする)
            SelectionStart = clickIdx;
            SelectionEnd = null;
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);

            _dragStartIdx = clickIdx;
            _currentDragMode = DragMode.SelectionRange;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_currentDragMode == DragMode.None || Samples == null) return;

            if (_currentDragMode == DragMode.Anchor)
            {
                if (AnchorEditor == null) return;
                float centerY = ClientSize.Height / 2f - 5f;
                float newValue = -(e.Y - centerY) / (centerY - 10);
                newValue = Math.Clamp(newValue, -1.0f, 1.0f);
                AnchorEditor.MoveAnchor(Samples, _draggingAnchorIndex, newValue);
                Invalidate();
            }
            else
            {
                // 自動スクロールの判定 (ウィンドウ外ドラッグ時)
                if (e.X < 0 || e.X > ClientSize.Width)
                {
                    _scrollTimer.Start();
                }
                else
                {
                    _scrollTimer.Stop();
                }

                UpdateSelectionFromMouse(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _scrollTimer.Stop();

            if (_currentDragMode == DragMode.Anchor)
            {
                _currentDragMode = DragMode.None;
                _draggingAnchorIndex = -1;
                Cursor = Cursors.Cross;
                Invalidate();
                AnchorMoved?.Invoke(this, EventArgs.Empty);
            }
            else if (_currentDragMode != DragMode.None)
            {
                _currentDragMode = DragMode.None;
                Cursor = Cursors.Cross;

                // ドラッグ終了時に開始点と終了点が同一であれば、単一選択にする
                if (SelectionStart != null && SelectionEnd != null && SelectionStart.Value == SelectionEnd.Value)
                {
                    SelectionEnd = null;
                }

                Invalidate();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// 指定したピクセル座標にあるアンカーポイントのサンプルインデックスを返す。
        /// 見つからなければ-1を返す。
        /// </summary>
        private int FindAnchorAtPosition(int mouseX, int mouseY)
        {
            if (Samples == null || AnchorEditor == null) return -1;

            float centerY = ClientSize.Height / 2f - 5f;
            int visibleSamples = VisibleSampleCount;
            int endSample = Math.Min(ScrollPosition + visibleSamples, Samples.Length - 1);
            int[] anchorIndices = AnchorEditor.GetAnchorIndicesInRange(ScrollPosition, endSample, Samples.Length);

            foreach (int anchorIdx in anchorIndices)
            {
                int x = (anchorIdx - ScrollPosition) * DisplayInterval;
                float value = Samples[anchorIdx];
                float y = centerY - value * (centerY - 10);

                double dist = Math.Sqrt((mouseX - x) * (mouseX - x) + (mouseY - y) * (mouseY - y));
                if (dist <= AnchorHitRadius)
                {
                    return anchorIdx;
                }
            }
            return -1;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _scrollTimer.Dispose();
                _waveformPen.Dispose();
                _centerLinePen.Dispose();
                _anchorLinePen.Dispose();
                _bgBrush.Dispose();
                _anchorBrush.Dispose();
                _anchorDragBrush.Dispose();
                _anchorConnectPen.Dispose();
                _selectionBgBrush.Dispose();
                _startMarkerBrush.Dispose();
                _endMarkerBrush.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
