using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// 選択範囲を特定の周波数の矩形波データで置換するための設定ダイアログ
    /// </summary>
    [DesignerCategory("Code")]
    public class ReplaceSelectionDialog : Form
    {
        public int SelectedFrequency { get; private set; } = 1200;
        public bool IsPositive { get; private set; } = true;
        public double SelectedCycles { get; private set; } = 1.0;

        private GroupBox grpFrequency = null!;
        private RadioButton rdo1200 = null!;
        private RadioButton rdo2400 = null!;

        private GroupBox grpPolarity = null!;
        private RadioButton rdoPositive = null!;
        private RadioButton rdoNegative = null!;

        private GroupBox grpCycles = null!;
        private RadioButton rdoCycle05 = null!;
        private RadioButton rdoCycle1 = null!;
        private RadioButton rdoCycle2 = null!;
        private RadioButton rdoCycle4 = null!;

        private Button btnOK = null!;
        private Button btnCancel = null!;

        public ReplaceSelectionDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = LanguageManager.GetString("選択範囲を置換", "Replace Selection");
            this.Size = new Size(340, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 35);
            this.ForeColor = Color.FromArgb(220, 220, 220);

            // 周波数グループ
            grpFrequency = new GroupBox() 
            { 
                Text = LanguageManager.GetString("周波数", "Frequency"), 
                Location = new Point(15, 15), 
                Size = new Size(140, 90), 
                ForeColor = Color.FromArgb(220, 220, 220) 
            };
            rdo1200 = new RadioButton() { Text = "1200 Hz", Checked = true, Location = new Point(15, 25), Size = new Size(110, 24) };
            rdo2400 = new RadioButton() { Text = "2400 Hz", Location = new Point(15, 55), Size = new Size(110, 24) };
            grpFrequency.Controls.AddRange(new Control[] { rdo1200, rdo2400 });

            // 極性グループ
            grpPolarity = new GroupBox() 
            { 
                Text = LanguageManager.GetString("極性 (開始方向)", "Polarity (Start Direction)"), 
                Location = new Point(170, 15), 
                Size = new Size(140, 90), 
                ForeColor = Color.FromArgb(220, 220, 220) 
            };
            rdoPositive = new RadioButton() { Text = LanguageManager.GetString("プラス", "Positive"), Checked = true, Location = new Point(15, 25), Size = new Size(110, 24) };
            rdoNegative = new RadioButton() { Text = LanguageManager.GetString("マイナス", "Negative"), Location = new Point(15, 55), Size = new Size(110, 24) };
            grpPolarity.Controls.AddRange(new Control[] { rdoPositive, rdoNegative });

            // 個数グループ
            grpCycles = new GroupBox() 
            { 
                Text = LanguageManager.GetString("個数 (周期数)", "Count (Cycles)"), 
                Location = new Point(15, 120), 
                Size = new Size(295, 90), 
                ForeColor = Color.FromArgb(220, 220, 220) 
            };
            rdoCycle05 = new RadioButton() { Text = LanguageManager.GetString("0.5 周期", "0.5 Cycle"), Location = new Point(15, 35), Size = new Size(65, 24) };
            rdoCycle1 = new RadioButton() { Text = LanguageManager.GetString("1 周期", "1 Cycle"), Checked = true, Location = new Point(85, 35), Size = new Size(60, 24) };
            rdoCycle2 = new RadioButton() { Text = LanguageManager.GetString("2 周期", "2 Cycles"), Location = new Point(150, 35), Size = new Size(60, 24) };
            rdoCycle4 = new RadioButton() { Text = LanguageManager.GetString("4 周期", "4 Cycles"), Location = new Point(215, 35), Size = new Size(60, 24) };
            grpCycles.Controls.AddRange(new Control[] { rdoCycle05, rdoCycle1, rdoCycle2, rdoCycle4 });

            // OKボタン
            btnOK = new Button() 
            { 
                Text = "OK", 
                DialogResult = DialogResult.OK, 
                Location = new Point(125, 230), 
                Size = new Size(85, 32), 
                BackColor = Color.FromArgb(50, 50, 60), 
                FlatStyle = FlatStyle.Flat 
            };
            btnOK.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 95);
            btnOK.Click += BtnOK_Click;

            // キャンセルボタン
            btnCancel = new Button() 
            { 
                Text = LanguageManager.GetString("キャンセル", "Cancel"), 
                DialogResult = DialogResult.Cancel, 
                Location = new Point(225, 230), 
                Size = new Size(85, 32), 
                BackColor = Color.FromArgb(50, 50, 60), 
                FlatStyle = FlatStyle.Flat 
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 95);

            this.Controls.AddRange(new Control[] { grpFrequency, grpPolarity, grpCycles, btnOK, btnCancel });
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            SelectedFrequency = rdo1200.Checked ? 1200 : 2400;
            IsPositive = rdoPositive.Checked;

            if (rdoCycle05.Checked) SelectedCycles = 0.5;
            else if (rdoCycle1.Checked) SelectedCycles = 1.0;
            else if (rdoCycle2.Checked) SelectedCycles = 2.0;
            else if (rdoCycle4.Checked) SelectedCycles = 4.0;

            this.Close();
        }
    }
}
