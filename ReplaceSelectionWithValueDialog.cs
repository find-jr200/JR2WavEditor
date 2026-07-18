using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// 選択範囲を特定の値（1バイト、1200/2400baud）の波形データで置換するための設定ダイアログ
    /// </summary>
    [DesignerCategory("Code")]
    public class ReplaceSelectionWithValueDialog : Form
    {
        public byte SelectedValue { get; private set; } = 0;
        public int SelectedBaudRate { get; private set; } = 1200;
        public bool IsPositive { get; private set; } = true;

        private Label lblValue = null!;
        private TextBox txtHexValue = null!;

        private GroupBox grpBaudRate = null!;
        private RadioButton rdoBaud1200 = null!;
        private RadioButton rdoBaud2400 = null!;

        private GroupBox grpPolarity = null!;
        private RadioButton rdoPositive = null!;
        private RadioButton rdoNegative = null!;

        private Button btnOK = null!;
        private Button btnCancel = null!;

        public ReplaceSelectionWithValueDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = LanguageManager.GetString("選択範囲を値で置換", "Replace Selection with Value");
            this.Size = new Size(340, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 35);
            this.ForeColor = Color.FromArgb(220, 220, 220);

            // 値ラベルとテキストボックス
            lblValue = new Label()
            {
                Text = LanguageManager.GetString("値 (16進数 00～ff):", "Value (Hex 00-ff):"),
                Location = new Point(15, 20),
                Size = new Size(130, 20)
            };
            txtHexValue = new TextBox()
            {
                Location = new Point(155, 17),
                Size = new Size(80, 23),
                MaxLength = 2,
                CharacterCasing = CharacterCasing.Upper,
                BackColor = Color.FromArgb(45, 45, 50),
                ForeColor = Color.FromArgb(220, 220, 220),
                BorderStyle = BorderStyle.FixedSingle
            };

            // ボーレートグループ
            grpBaudRate = new GroupBox()
            {
                Text = LanguageManager.GetString("ボーレート", "Baud Rate"),
                Location = new Point(15, 60),
                Size = new Size(140, 90),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            rdoBaud1200 = new RadioButton() { Text = "1200 baud", Checked = true, Location = new Point(15, 25), Size = new Size(110, 24) };
            rdoBaud2400 = new RadioButton() { Text = "2400 baud", Location = new Point(15, 55), Size = new Size(110, 24) };
            grpBaudRate.Controls.AddRange(new Control[] { rdoBaud1200, rdoBaud2400 });

            // 極性グループ
            grpPolarity = new GroupBox()
            {
                Text = LanguageManager.GetString("極性 (開始方向)", "Polarity (Start Direction)"),
                Location = new Point(170, 60),
                Size = new Size(140, 90),
                ForeColor = Color.FromArgb(220, 220, 220)
            };
            rdoPositive = new RadioButton() { Text = LanguageManager.GetString("プラス", "Positive"), Checked = true, Location = new Point(15, 25), Size = new Size(110, 24) };
            rdoNegative = new RadioButton() { Text = LanguageManager.GetString("マイナス", "Negative"), Location = new Point(15, 55), Size = new Size(110, 24) };
            grpPolarity.Controls.AddRange(new Control[] { rdoPositive, rdoNegative });

            // OKボタン
            btnOK = new Button()
            {
                Text = "OK",
                Location = new Point(125, 185),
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
                Location = new Point(225, 185),
                Size = new Size(85, 32),
                BackColor = Color.FromArgb(50, 50, 60),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 95);

            this.Controls.AddRange(new Control[] { lblValue, txtHexValue, grpBaudRate, grpPolarity, btnOK, btnCancel });
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            string input = txtHexValue.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show(
                    LanguageManager.GetString("値を入力してください。", "Please enter a value."),
                    LanguageManager.GetString("入力エラー", "Input Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtHexValue.Focus();
                return;
            }

            try
            {
                SelectedValue = Convert.ToByte(input, 16);
            }
            catch
            {
                MessageBox.Show(
                    LanguageManager.GetString("00からFFまでの有効な16進数を入力してください。", "Please enter a valid hex value from 00 to FF."),
                    LanguageManager.GetString("入力エラー", "Input Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtHexValue.Focus();
                return;
            }

            SelectedBaudRate = rdoBaud1200.Checked ? 1200 : 2400;
            IsPositive = rdoPositive.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
