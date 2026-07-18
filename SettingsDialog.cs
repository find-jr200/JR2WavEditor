using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// BPFのパラメータを設定するためのダイアログ
    /// </summary>
    [DesignerCategory("Code")] // Visual Studioがフォームデザイナーで開くのを回避し、直接コードとして開く
    public class SettingsDialog : Form
    {
        private NumericUpDown numTaps = null!;
        private NumericUpDown numLowCutoff = null!;
        private NumericUpDown numHighCutoff = null!;
        private NumericUpDown numKaiserBeta = null!;
        private Button btnOk = null!;
        private Button btnCancel = null!;

        public int BpfTaps => (int)numTaps.Value;
        public double BpfLowCutoff => (double)numLowCutoff.Value;
        public double BpfHighCutoff => (double)numHighCutoff.Value;
        public double BpfKaiserBeta => (double)numKaiserBeta.Value;

        public SettingsDialog(int currentTaps, double currentLow, double currentHigh, double currentBeta)
        {
            InitializeComponent(); // 引数なし

            // 複雑な初期化処理や代入ロジックはコンストラクタで処理する（デザイナーのエラー防止）
            numTaps.Value = Math.Clamp(currentTaps, 50, 500);
            numLowCutoff.Value = (decimal)Math.Clamp(currentLow, 100, 1200);
            numHighCutoff.Value = (decimal)Math.Clamp(currentHigh, 2400, 24000);
            numKaiserBeta.Value = (decimal)Math.Clamp(currentBeta, 0.5, 15.0);
        }

        private void InitializeComponent()
        {
            this.Text = LanguageManager.GetString("BPF設定", "BPF Settings");
            this.Size = new Size(350, 275);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(45, 45, 50);
            this.ForeColor = Color.FromArgb(220, 220, 220);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(15)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Taps数
            layout.Controls.Add(new Label 
            { 
                Text = LanguageManager.GetString("Taps数 (50 - 500):", "Taps (50 - 500):"), 
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(220, 220, 220)
            }, 0, 0);
            numTaps = new NumericUpDown
            {
                Minimum = 50,
                Maximum = 500,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            layout.Controls.Add(numTaps, 1, 0);

            // 下限周波数
            layout.Controls.Add(new Label 
            { 
                Text = LanguageManager.GetString("通過帯域 下限 (100 - 1200 Hz):", "Low Cutoff (100 - 1200 Hz):"), 
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(220, 220, 220)
            }, 0, 1);
            numLowCutoff = new NumericUpDown
            {
                Minimum = 100,
                Maximum = 1200,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            layout.Controls.Add(numLowCutoff, 1, 1);

            // 上限周波数
            layout.Controls.Add(new Label 
            { 
                Text = LanguageManager.GetString("通過帯域 上限 (2400 - 24000 Hz):", "High Cutoff (2400 - 24000 Hz):"), 
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(220, 220, 220)
            }, 0, 2);
            numHighCutoff = new NumericUpDown
            {
                Minimum = 2400,
                Maximum = 24000,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            layout.Controls.Add(numHighCutoff, 1, 2);

            // カイザー窓 Beta パラメータ
            layout.Controls.Add(new Label 
            { 
                Text = LanguageManager.GetString("カイザー窓 Beta (0.5 - 15.0):", "Kaiser Beta (0.5 - 15.0):"), 
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(220, 220, 220)
            }, 0, 3);

            numKaiserBeta = new NumericUpDown
            {
                Minimum = 0.5M,
                Maximum = 15.0M,
                DecimalPlaces = 1,
                Increment = 0.5M,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            layout.Controls.Add(numKaiserBeta, 1, 3);

            // ボタン配置用パネル
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0, 10, 0, 0)
            };

            btnCancel = new Button 
            { 
                Text = LanguageManager.GetString("キャンセル", "Cancel"), 
                DialogResult = DialogResult.Cancel, 
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(60, 60, 65),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 85);

            btnOk = new Button 
            { 
                Text = "OK", 
                DialogResult = DialogResult.OK, 
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(0, 122, 204),
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderColor = Color.FromArgb(0, 140, 230);

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOk);

            layout.Controls.Add(buttonPanel, 0, 4);
            layout.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(layout);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}
