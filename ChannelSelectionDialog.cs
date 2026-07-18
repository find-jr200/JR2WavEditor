using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// ステレオWAV読み込み時のチャンネル選択ダイアログ
    /// </summary>
    [DesignerCategory("Code")]
    public class ChannelSelectionDialog : Form
    {
        private RadioButton radAverage = null!;
        private RadioButton radLeft = null!;
        private RadioButton radRight = null!;
        private Button btnOk = null!;
        private Button btnCancel = null!;

        /// <summary>
        /// 選択されたチャンネル読み込みモード
        /// </summary>
        public ChannelMode SelectedMode
        {
            get
            {
                if (radLeft.Checked) return ChannelMode.LeftOnly;
                if (radRight.Checked) return ChannelMode.RightOnly;
                return ChannelMode.Average;
            }
        }

        public ChannelSelectionDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = LanguageManager.GetString("チャンネル選択", "Select Channel");
            this.Size = new Size(380, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(45, 45, 50);
            this.ForeColor = Color.FromArgb(220, 220, 220);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(20)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // メッセージ
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F)); // radAverage
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F)); // radLeft
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F)); // radRight
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // ボタンパネル

            // メッセージ
            layout.Controls.Add(new Label 
            { 
                Text = LanguageManager.GetString("2チャンネルWAVファイルです。読み込み方法を選択してください:", "This is a 2-channel WAV file. Please select a load method:"), 
                AutoSize = true,
                ForeColor = Color.FromArgb(220, 220, 220),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            }, 0, 0);

            // 平均
            radAverage = new RadioButton
            {
                Text = LanguageManager.GetString("左右の平均（右＋左）", "Average of Left and Right"),
                Checked = true,
                ForeColor = Color.FromArgb(220, 220, 220),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(radAverage, 0, 1);

            // 左のみ
            radLeft = new RadioButton
            {
                Text = LanguageManager.GetString("左チャンネルのみ（左のみ）", "Left Channel Only"),
                ForeColor = Color.FromArgb(220, 220, 220),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(radLeft, 0, 2);

            // 右のみ
            radRight = new RadioButton
            {
                Text = LanguageManager.GetString("右チャンネルのみ（右のみ）", "Right Channel Only"),
                ForeColor = Color.FromArgb(220, 220, 220),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            layout.Controls.Add(radRight, 0, 3);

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
                Size = new Size(85, 28),
                BackColor = Color.FromArgb(60, 60, 65),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 85);

            btnOk = new Button 
            { 
                Text = "OK", 
                DialogResult = DialogResult.OK, 
                Size = new Size(85, 28),
                BackColor = Color.FromArgb(0, 122, 204),
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderColor = Color.FromArgb(0, 140, 230);

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOk);

            layout.Controls.Add(buttonPanel, 0, 4);

            this.Controls.Add(layout);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}
