using System.Windows.Forms;

namespace WavEditor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem openMenuItem;
        private ToolStripMenuItem saveAsMenuItem;
        private ToolStripMenuItem overwriteSaveMenuItem;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem viewMenu;
        private ToolStripMenuItem increaseDisplayIntervalMenuItem;
        private ToolStripMenuItem decreaseDisplayIntervalMenuItem;
        private ToolStripMenuItem increaseAnchorIntervalMenuItem;
        private ToolStripMenuItem decreaseAnchorIntervalMenuItem;
        private ToolStripMenuItem toolMenu;
        private ToolStripMenuItem bpfMenuItem;
        private ToolStripMenuItem normalizeMenuItem;
        private ToolStripMenuItem shapeMenuItem;
        private ToolStripMenuItem cjrMenuItem;
        private ToolStripMenuItem saturateMenuItem;
        private ToolStripMenuItem optionMenu;
        private ToolStripMenuItem settingsMenuItem;
        private ToolStripMenuItem editMenu;
        private ToolStripMenuItem undoMenuItem;
        private ToolStripMenuItem redoMenuItem;
        private ToolStripMenuItem deleteMenuItem;
        private ToolStripMenuItem zeroSelectionMenuItem;
        private ToolStripMenuItem replaceSelectionMenuItem;
        private ToolStripMenuItem replaceSelectionWithValueMenuItem;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem helpMenuItem;
        private ToolStripMenuItem languageMenuItem;
        private ToolStripMenuItem langJapaneseMenuItem;
        private ToolStripMenuItem langEnglishMenuItem;
        private ToolStripMenuItem versionMenuItem;
        private ContextMenuStrip selectionContextMenu;
        private ToolStripMenuItem ctxZeroSelectionMenuItem;
        private ToolStripMenuItem ctxReplaceSelectionMenuItem;
        private ToolStripMenuItem ctxReplaceSelectionWithValueMenuItem;
        private BlockNameRuler blockNameRuler;
        private TimeRuler timeRuler;
        private WaveformPanel waveformPanel;
        private HScrollBar hScrollBar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripSeparator toolStripSeparator1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            openMenuItem = new ToolStripMenuItem();
            saveAsMenuItem = new ToolStripMenuItem();
            overwriteSaveMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();
            editMenu = new ToolStripMenuItem();
            undoMenuItem = new ToolStripMenuItem();
            redoMenuItem = new ToolStripMenuItem();
            deleteMenuItem = new ToolStripMenuItem();
            zeroSelectionMenuItem = new ToolStripMenuItem();
            replaceSelectionMenuItem = new ToolStripMenuItem();
            replaceSelectionWithValueMenuItem = new ToolStripMenuItem();
            viewMenu = new ToolStripMenuItem();
            increaseDisplayIntervalMenuItem = new ToolStripMenuItem();
            decreaseDisplayIntervalMenuItem = new ToolStripMenuItem();
            increaseAnchorIntervalMenuItem = new ToolStripMenuItem();
            decreaseAnchorIntervalMenuItem = new ToolStripMenuItem();
            toolMenu = new ToolStripMenuItem();
            bpfMenuItem = new ToolStripMenuItem();
            normalizeMenuItem = new ToolStripMenuItem();
            saturateMenuItem = new ToolStripMenuItem();
            shapeMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cjrMenuItem = new ToolStripMenuItem();
            optionMenu = new ToolStripMenuItem();
            settingsMenuItem = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            helpMenuItem = new ToolStripMenuItem();
            languageMenuItem = new ToolStripMenuItem();
            langJapaneseMenuItem = new ToolStripMenuItem();
            langEnglishMenuItem = new ToolStripMenuItem();
            versionMenuItem = new ToolStripMenuItem();
            blockNameRuler = new BlockNameRuler();
            timeRuler = new TimeRuler();
            waveformPanel = new WaveformPanel();
            selectionContextMenu = new ContextMenuStrip(components);
            ctxZeroSelectionMenuItem = new ToolStripMenuItem();
            ctxReplaceSelectionMenuItem = new ToolStripMenuItem();
            ctxReplaceSelectionWithValueMenuItem = new ToolStripMenuItem();
            hScrollBar = new HScrollBar();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            selectionContextMenu.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(40, 40, 45);
            menuStrip.ForeColor = Color.FromArgb(220, 220, 220);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, viewMenu, toolMenu, optionMenu, helpMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1024, 24);
            menuStrip.TabIndex = 6;
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { openMenuItem, saveAsMenuItem, overwriteSaveMenuItem, exitMenuItem });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(67, 20);
            fileMenu.Text = "ファイル(&F)";
            // 
            // openMenuItem
            // 
            openMenuItem.Name = "openMenuItem";
            openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openMenuItem.Size = new Size(257, 22);
            openMenuItem.Text = "読み込み(&O)...";
            // 
            // saveAsMenuItem
            // 
            saveAsMenuItem.Name = "saveAsMenuItem";
            saveAsMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            saveAsMenuItem.Size = new Size(257, 22);
            saveAsMenuItem.Text = "名前を付けて保存(&A)...";
            // 
            // overwriteSaveMenuItem
            // 
            overwriteSaveMenuItem.Name = "overwriteSaveMenuItem";
            overwriteSaveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            overwriteSaveMenuItem.Size = new Size(257, 22);
            overwriteSaveMenuItem.Text = "上書き保存(&S)";
            // 
            // exitMenuItem
            // 
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            exitMenuItem.Size = new Size(257, 22);
            exitMenuItem.Text = "終了(&X)";
            // 
            // editMenu
            // 
            editMenu.DropDownItems.AddRange(new ToolStripItem[] { undoMenuItem, redoMenuItem, deleteMenuItem, zeroSelectionMenuItem, replaceSelectionMenuItem, replaceSelectionWithValueMenuItem });
            editMenu.Name = "editMenu";
            editMenu.Size = new Size(57, 20);
            editMenu.Text = "編集(&E)";
            // 
            // undoMenuItem
            // 
            undoMenuItem.Name = "undoMenuItem";
            undoMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undoMenuItem.Size = new Size(217, 22);
            undoMenuItem.Text = "元に戻す(&U)";
            // 
            // redoMenuItem
            // 
            redoMenuItem.Name = "redoMenuItem";
            redoMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redoMenuItem.Size = new Size(217, 22);
            redoMenuItem.Text = "やり直し(&R)";
            // 
            // deleteMenuItem
            // 
            deleteMenuItem.Name = "deleteMenuItem";
            deleteMenuItem.ShortcutKeys = Keys.Delete;
            deleteMenuItem.Size = new Size(217, 22);
            deleteMenuItem.Text = "削除(&D)";
            // 
            // zeroSelectionMenuItem
            // 
            zeroSelectionMenuItem.Name = "zeroSelectionMenuItem";
            zeroSelectionMenuItem.Size = new Size(217, 22);
            zeroSelectionMenuItem.Text = "選択範囲を0にする(&Z)";
            // 
            // replaceSelectionMenuItem
            // 
            replaceSelectionMenuItem.Name = "replaceSelectionMenuItem";
            replaceSelectionMenuItem.Size = new Size(217, 22);
            replaceSelectionMenuItem.Text = "選択範囲を波形で置換(&W)...";
            // 
            // replaceSelectionWithValueMenuItem
            // 
            replaceSelectionWithValueMenuItem.Name = "replaceSelectionWithValueMenuItem";
            replaceSelectionWithValueMenuItem.Size = new Size(217, 22);
            replaceSelectionWithValueMenuItem.Text = "選択範囲を値で置換(&V)...";
            // 
            // viewMenu
            // 
            viewMenu.DropDownItems.AddRange(new ToolStripItem[] { increaseDisplayIntervalMenuItem, decreaseDisplayIntervalMenuItem, increaseAnchorIntervalMenuItem, decreaseAnchorIntervalMenuItem });
            viewMenu.Name = "viewMenu";
            viewMenu.Size = new Size(58, 20);
            viewMenu.Text = "表示(&V)";
            // 
            // increaseDisplayIntervalMenuItem
            // 
            increaseDisplayIntervalMenuItem.Name = "increaseDisplayIntervalMenuItem";
            increaseDisplayIntervalMenuItem.ShortcutKeys = Keys.Control | Keys.Add;
            increaseDisplayIntervalMenuItem.Size = new Size(297, 22);
            increaseDisplayIntervalMenuItem.Text = "表示間隔を広げる(&W)";
            // 
            // decreaseDisplayIntervalMenuItem
            // 
            decreaseDisplayIntervalMenuItem.Name = "decreaseDisplayIntervalMenuItem";
            decreaseDisplayIntervalMenuItem.ShortcutKeys = Keys.Control | Keys.Subtract;
            decreaseDisplayIntervalMenuItem.Size = new Size(297, 22);
            decreaseDisplayIntervalMenuItem.Text = "表示間隔を狭める(&N)";
            // 
            // increaseAnchorIntervalMenuItem
            // 
            increaseAnchorIntervalMenuItem.Name = "increaseAnchorIntervalMenuItem";
            increaseAnchorIntervalMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Add;
            increaseAnchorIntervalMenuItem.Size = new Size(297, 22);
            increaseAnchorIntervalMenuItem.Text = "アンカー間隔を広げる(&E)";
            // 
            // decreaseAnchorIntervalMenuItem
            // 
            decreaseAnchorIntervalMenuItem.Name = "decreaseAnchorIntervalMenuItem";
            decreaseAnchorIntervalMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Subtract;
            decreaseAnchorIntervalMenuItem.Size = new Size(297, 22);
            decreaseAnchorIntervalMenuItem.Text = "アンカー間隔を狭める(&R)";
            // 
            // toolMenu
            // 
            toolMenu.DropDownItems.AddRange(new ToolStripItem[] { bpfMenuItem, normalizeMenuItem, saturateMenuItem, shapeMenuItem, toolStripSeparator1, cjrMenuItem });
            toolMenu.Name = "toolMenu";
            toolMenu.Size = new Size(60, 20);
            toolMenu.Text = "ツール(&T)";
            // 
            // bpfMenuItem
            // 
            bpfMenuItem.Name = "bpfMenuItem";
            bpfMenuItem.Size = new Size(162, 22);
            bpfMenuItem.Text = "BPF(&B)";
            // 
            // normalizeMenuItem
            // 
            normalizeMenuItem.Name = "normalizeMenuItem";
            normalizeMenuItem.Size = new Size(162, 22);
            normalizeMenuItem.Text = "ノーマライズ(&N)";
            // 
            // saturateMenuItem
            // 
            saturateMenuItem.Name = "saturateMenuItem";
            saturateMenuItem.Size = new Size(162, 22);
            saturateMenuItem.Text = "飽和(&S)";
            // 
            // shapeMenuItem
            // 
            shapeMenuItem.Name = "shapeMenuItem";
            shapeMenuItem.Size = new Size(162, 22);
            shapeMenuItem.Text = "自動波形整形(&A)";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(159, 6);
            // 
            // cjrMenuItem
            // 
            cjrMenuItem.Name = "cjrMenuItem";
            cjrMenuItem.Size = new Size(162, 22);
            cjrMenuItem.Text = "CJR変換(&C)...";
            // 
            // optionMenu
            // 
            optionMenu.DropDownItems.AddRange(new ToolStripItem[] { settingsMenuItem });
            optionMenu.Name = "optionMenu";
            optionMenu.Size = new Size(79, 20);
            optionMenu.Text = "オプション(&O)";
            // 
            // settingsMenuItem
            // 
            settingsMenuItem.Name = "settingsMenuItem";
            settingsMenuItem.Size = new Size(121, 22);
            settingsMenuItem.Text = "設定(&S)...";
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new ToolStripItem[] { helpMenuItem, languageMenuItem, versionMenuItem });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(65, 20);
            helpMenu.Text = "ヘルプ(&H)";
            // 
            // helpMenuItem
            // 
            helpMenuItem.Name = "helpMenuItem";
            helpMenuItem.Size = new Size(180, 22);
            helpMenuItem.Text = "ヘルプ(&H)...";
            // 
            // languageMenuItem
            // 
            languageMenuItem.DropDownItems.AddRange(new ToolStripItem[] { langJapaneseMenuItem, langEnglishMenuItem });
            languageMenuItem.Name = "languageMenuItem";
            languageMenuItem.Size = new Size(180, 22);
            languageMenuItem.Text = "言語 (Language)";
            // 
            // langJapaneseMenuItem
            // 
            langJapaneseMenuItem.Name = "langJapaneseMenuItem";
            langJapaneseMenuItem.Size = new Size(168, 22);
            langJapaneseMenuItem.Text = "日本語 (Japanese)";
            // 
            // langEnglishMenuItem
            // 
            langEnglishMenuItem.Name = "langEnglishMenuItem";
            langEnglishMenuItem.Size = new Size(168, 22);
            langEnglishMenuItem.Text = "English";
            // 
            // versionMenuItem
            // 
            versionMenuItem.Name = "versionMenuItem";
            versionMenuItem.Size = new Size(180, 22);
            versionMenuItem.Text = "バージョン情報(&A)...";
            // 
            // blockNameRuler
            // 
            blockNameRuler.Dock = DockStyle.Top;
            blockNameRuler.Location = new Point(0, 24);
            blockNameRuler.Name = "blockNameRuler";
            blockNameRuler.Size = new Size(1024, 22);
            blockNameRuler.TabIndex = 3;
            // 
            // timeRuler
            // 
            timeRuler.DisplayInterval = 2;
            timeRuler.Dock = DockStyle.Top;
            timeRuler.Location = new Point(0, 46);
            timeRuler.Name = "timeRuler";
            timeRuler.SampleRate = 44100;
            timeRuler.ScrollPosition = 0;
            timeRuler.Size = new Size(1024, 28);
            timeRuler.TabIndex = 2;
            // 
            // waveformPanel
            // 
            waveformPanel.AnchorEditor = null;
            waveformPanel.BackColor = Color.FromArgb(25, 25, 30);
            waveformPanel.DisplayInterval = 2;
            waveformPanel.Dock = DockStyle.Fill;
            waveformPanel.Location = new Point(0, 74);
            waveformPanel.Name = "waveformPanel";
            waveformPanel.Samples = null;
            waveformPanel.ScrollPosition = 0;
            waveformPanel.SelectionContextMenu = selectionContextMenu;
            waveformPanel.SelectionEnd = null;
            waveformPanel.SelectionStart = null;
            waveformPanel.Size = new Size(1024, 487);
            waveformPanel.TabIndex = 1;
            // 
            // selectionContextMenu
            // 
            selectionContextMenu.Items.AddRange(new ToolStripItem[] { ctxZeroSelectionMenuItem, ctxReplaceSelectionMenuItem, ctxReplaceSelectionWithValueMenuItem });
            selectionContextMenu.Name = "selectionContextMenu";
            selectionContextMenu.Size = new Size(218, 70);
            // 
            // ctxZeroSelectionMenuItem
            // 
            ctxZeroSelectionMenuItem.Name = "ctxZeroSelectionMenuItem";
            ctxZeroSelectionMenuItem.Size = new Size(217, 22);
            ctxZeroSelectionMenuItem.Text = "選択範囲を0にする(&Z)";
            // 
            // ctxReplaceSelectionMenuItem
            // 
            ctxReplaceSelectionMenuItem.Name = "ctxReplaceSelectionMenuItem";
            ctxReplaceSelectionMenuItem.Size = new Size(217, 22);
            ctxReplaceSelectionMenuItem.Text = "選択範囲を波形で置換(&W)...";
            // 
            // ctxReplaceSelectionWithValueMenuItem
            // 
            ctxReplaceSelectionWithValueMenuItem.Name = "ctxReplaceSelectionWithValueMenuItem";
            ctxReplaceSelectionWithValueMenuItem.Size = new Size(217, 22);
            ctxReplaceSelectionWithValueMenuItem.Text = "選択範囲を値で置換(&V)...";
            // 
            // hScrollBar
            // 
            hScrollBar.Dock = DockStyle.Bottom;
            hScrollBar.LargeChange = 1;
            hScrollBar.Location = new Point(0, 561);
            hScrollBar.Name = "hScrollBar";
            hScrollBar.Size = new Size(1024, 17);
            hScrollBar.TabIndex = 4;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(35, 35, 40);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Location = new Point(0, 578);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1024, 22);
            statusStrip.TabIndex = 5;
            // 
            // statusLabel
            // 
            statusLabel.ForeColor = Color.FromArgb(180, 180, 180);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(165, 17);
            statusLabel.Text = "WAVファイルを読み込んでください";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(1024, 600);
            Controls.Add(waveformPanel);
            Controls.Add(timeRuler);
            Controls.Add(blockNameRuler);
            Controls.Add(hScrollBar);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JR2WAV Editor";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            selectionContextMenu.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
