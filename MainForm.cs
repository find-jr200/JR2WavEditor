using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WavEditor
{
    /// <summary>
    /// WAVエディタのメインフォーム
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly WavFile _wavFile = new WavFile();
        private readonly AnchorEditor _anchorEditor = new AnchorEditor();
        private readonly List<float[]> _undoList = new List<float[]>();
        private readonly List<float[]> _redoList = new List<float[]>();

        private void PushUndoState(float[] samples)
        {
            _undoList.Add(samples);
            if (_undoList.Count > 3)
            {
                _undoList.RemoveAt(0);
            }
            _redoList.Clear();
        }

        // BPFパラメータ設定値
        private int _bpfTaps = 200;
        private double _bpfLowCutoff = 500.0;
        private double _bpfHighCutoff = 10000.0;
        private double _bpfKaiserBeta = 5.0;

        public MainForm()
        {
            InitializeComponent();
            KeyPreview = true;
            SetupEventHandlers();
            UpdateMenuState();
            UpdateLanguageMenuCheckState();
            ApplyLanguage();

            // 埋め込みリソースからアイコンをロードして設定
            using (var stream = typeof(MainForm).Assembly.GetManifestResourceStream("WavEditor.app_icon.ico"))
            {
                if (stream != null)
                {
                    this.Icon = new System.Drawing.Icon(stream);
                }
            }
        }

        /// <summary>
        /// イベントハンドラーの設定
        /// </summary>
        private void SetupEventHandlers()
        {
            // ファイルメニュー
            openMenuItem.Click += OnOpenFile;
            saveAsMenuItem.Click += OnSaveAs;
            overwriteSaveMenuItem.Click += OnOverwriteSave;
            exitMenuItem.Click += (s, e) => Close();

            // 表示メニュー
            increaseDisplayIntervalMenuItem.Click += OnIncreaseDisplayInterval;
            decreaseDisplayIntervalMenuItem.Click += OnDecreaseDisplayInterval;
            increaseAnchorIntervalMenuItem.Click += OnIncreaseAnchorInterval;
            decreaseAnchorIntervalMenuItem.Click += OnDecreaseAnchorInterval;

            // 編集メニュー
            undoMenuItem.Click += OnUndoClick;
            redoMenuItem.Click += OnRedoClick;
            deleteMenuItem.Click += OnDeleteClick;
            zeroSelectionMenuItem.Click += OnZeroSelectionClick;
            replaceSelectionMenuItem.Click += OnReplaceSelectionClick;
            replaceSelectionWithValueMenuItem.Click += OnReplaceSelectionWithValueClick;
            ctxZeroSelectionMenuItem.Click += OnZeroSelectionClick;
            ctxReplaceSelectionMenuItem.Click += OnReplaceSelectionClick;
            ctxReplaceSelectionWithValueMenuItem.Click += OnReplaceSelectionWithValueClick;

            // ツールメニュー
            bpfMenuItem.Click += OnBpfClick;
            normalizeMenuItem.Click += OnNormalizeClick;
            shapeMenuItem.Click += OnShapeClick;
            cjrMenuItem.Click += OnCjrConvertClick;
            saturateMenuItem.Click += OnSaturateClick;

            // オプションメニュー
            settingsMenuItem.Click += OnSettingsClick;

            // ヘルプメニュー
            helpMenuItem.Click += helpMenuItem_Click;
            versionMenuItem.Click += versionMenuItem_Click;
            langJapaneseMenuItem.Click += OnLangJapaneseClick;
            langEnglishMenuItem.Click += OnLangEnglishClick;

            // スクロールバー
            hScrollBar.Scroll += OnScroll;

            // 波形パネルのアンカー移動
            waveformPanel.AnchorMoved += OnAnchorMoved;
            waveformPanel.ScrollRequested += OnWaveformPanelScrollRequested;
            waveformPanel.SelectionChanged += (s, e) => UpdateMenuState();

            // リサイズ時にスクロールバーを更新
            waveformPanel.Resize += (s, e) => UpdateScrollBar();

            // ドラッグ＆ドロップ
            AllowDrop = true;
            DragEnter += OnDragEnter;
            DragDrop += OnDragDrop;

            // キーボード操作
            KeyDown += OnKeyDown;

            // フォームクローズ時の確認
            FormClosing += OnFormClosing;
        }

        /// <summary>
        /// メニュー項目の有効/無効状態を更新
        /// </summary>
        private void UpdateMenuState()
        {
            bool hasData = _wavFile.Samples.Length > 0;
            saveAsMenuItem.Enabled = hasData;
            overwriteSaveMenuItem.Enabled = hasData && _wavFile.FilePath != null;
            increaseDisplayIntervalMenuItem.Enabled = waveformPanel.DisplayInterval < Constant.MaxDisplayInterval;
            decreaseDisplayIntervalMenuItem.Enabled = waveformPanel.DisplayInterval > Constant.MinDisplayInterval;
            increaseAnchorIntervalMenuItem.Enabled = _anchorEditor.AnchorInterval < Constant.MaxAnchorInterval;
            decreaseAnchorIntervalMenuItem.Enabled = _anchorEditor.AnchorInterval > Constant.MinAnchorInterval;
            bpfMenuItem.Enabled = hasData;
            normalizeMenuItem.Enabled = hasData;
            shapeMenuItem.Enabled = hasData;
            cjrMenuItem.Enabled = hasData;
            saturateMenuItem.Enabled = hasData;
            undoMenuItem.Enabled = _undoList.Count > 0;
            redoMenuItem.Enabled = _redoList.Count > 0;
            deleteMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            zeroSelectionMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            replaceSelectionMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            replaceSelectionWithValueMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            ctxZeroSelectionMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            ctxReplaceSelectionMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
            ctxReplaceSelectionWithValueMenuItem.Enabled = hasData && waveformPanel.SelectionStart != null && waveformPanel.SelectionEnd != null;
        }

        /// <summary>
        /// ステータスバーの情報を更新
        /// </summary>
        private void UpdateStatusBar()
        {
            if (_wavFile.Samples.Length > 0)
            {
                double durationSec = (double)_wavFile.Samples.Length / _wavFile.SampleRate;
                statusLabel.Text = LanguageManager.GetString(
                    $"サンプリング: {_wavFile.SampleRate}Hz | ビット深度: {_wavFile.BitsPerSample}bit | " +
                    $"元ch数: {_wavFile.OriginalChannels} | サンプル数: {_wavFile.Samples.Length:N0} | " +
                    $"長さ: {durationSec:F2}秒 | " +
                    $"表示間隔: {waveformPanel.DisplayInterval - 1} | アンカー間隔: {_anchorEditor.AnchorInterval}",
                    $"Rate: {_wavFile.SampleRate}Hz | Depth: {_wavFile.BitsPerSample}bit | " +
                    $"Orig Channels: {_wavFile.OriginalChannels} | Samples: {_wavFile.Samples.Length:N0} | " +
                    $"Length: {durationSec:F2}s | " +
                    $"Disp Interval: {waveformPanel.DisplayInterval - 1} | Anchor Interval: {_anchorEditor.AnchorInterval}");
            }
            else
            {
                statusLabel.Text = LanguageManager.GetString("WAVファイルを読み込んでください", "Please load a WAV file");
            }
        }

        /// <summary>
        /// スクロールバーの範囲を更新
        /// </summary>
        private void UpdateScrollBar()
        {
            if (_wavFile.Samples.Length == 0)
            {
                hScrollBar.Maximum = 0;
                hScrollBar.Value = 0;
                return;
            }

            int visibleSamples = waveformPanel.VisibleSampleCount;
            int maxScroll = Math.Max(0, _wavFile.Samples.Length - visibleSamples);
            hScrollBar.Maximum = maxScroll + hScrollBar.LargeChange - 1;
            hScrollBar.LargeChange = Math.Max(1, visibleSamples);
            hScrollBar.SmallChange = Math.Max(1, visibleSamples / 10);

            if (hScrollBar.Value > maxScroll)
                hScrollBar.Value = maxScroll;
        }

        /// <summary>
        /// 波形表示を更新
        /// </summary>
        private void RefreshWaveform()
        {
            waveformPanel.Samples = _wavFile.Samples;
            waveformPanel.AnchorEditor = _anchorEditor;
            timeRuler.SampleRate = _wavFile.SampleRate;
            timeRuler.DisplayInterval = waveformPanel.DisplayInterval;
            timeRuler.ScrollPosition = waveformPanel.ScrollPosition;

            // ブロックの検出と更新
            UpdateBlocks();
            blockNameRuler.UpdatePosition(waveformPanel.ScrollPosition, waveformPanel.DisplayInterval);

            waveformPanel.Invalidate();
            timeRuler.Invalidate();
            blockNameRuler.Invalidate();
            UpdateMenuState();
            UpdateStatusBar();
        }

        private void UpdateBlocks()
        {
            if (_wavFile.Samples == null || _wavFile.Samples.Length == 0)
            {
                blockNameRuler.SetBlocks(new List<BlockRange>());
                return;
            }
            var blocks = BlockDetector.DetectBlocks(_wavFile.Samples, _wavFile.SampleRate);
            blockNameRuler.SetBlocks(blocks);
        }

        // ===== イベントハンドラ =====

        private void LoadWavFile(string filePath)
        {
            // ファイルサイズチェック (500MB制限)
            try
            {
                if (File.Exists(filePath))
                {
                    long fileSize = new FileInfo(filePath).Length;
                    long maxLimit = Constant.FileSizeLimit;
                    if (fileSize > maxLimit)
                    {
                        MessageBox.Show(
                            LanguageManager.GetString("500MBを超えるファイルはオープンできません。", "Files exceeding 500MB cannot be opened."),
                            LanguageManager.GetString("読み込みエラー", "Load Error"),
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.GetString($"ファイルの確認中にエラーが発生しました。\n{ex.Message}", $"An error occurred while checking the file.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 変更があれば保存確認
            if (_wavFile.IsModified)
            {
                var result = MessageBox.Show(
                    LanguageManager.GetString("変更が保存されていません。保存しますか？", "Changes are not saved. Do you want to save?"),
                    LanguageManager.GetString("確認", "Confirm"),
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes)
                {
                    OnOverwriteSave(this, EventArgs.Empty);
                    if (_wavFile.IsModified) return; // 保存がキャンセルされた
                }
            }

            // 拡張子チェック
            string ext = Path.GetExtension(filePath).ToLower();
            if (ext != ".wav")
            {
                MessageBox.Show(
                    LanguageManager.GetString("WAVファイル以外は読み込めません。", "Only WAV files can be loaded."),
                    LanguageManager.GetString("読み込みエラー", "Load Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int channels = WavFile.GetChannels(filePath);
                ChannelMode mode = ChannelMode.Average;
                if (channels == 2)
                {
                    using (var dlg = new ChannelSelectionDialog())
                    {
                        if (dlg.ShowDialog(this) == DialogResult.OK)
                        {
                            mode = dlg.SelectedMode;
                        }
                        else
                        {
                            return; // キャンセルされたら読み込みを中止
                        }
                    }
                }

                _wavFile.Load(filePath, mode);
                _undoList.Clear();
                _redoList.Clear();
                waveformPanel.SelectionStart = null;
                waveformPanel.SelectionEnd = null;
                waveformPanel.ScrollPosition = 0;
                hScrollBar.Value = 0;

                Text = $"JR2WAV Editor - {Path.GetFileName(filePath)}";
                UpdateScrollBar();
                RefreshWaveform();
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(ex.Message, LanguageManager.GetString("読み込みエラー", "Load Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.GetString($"ファイルの読み込みに失敗しました。\n{ex.Message}", $"Failed to load file.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnOpenFile(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog();
            dlg.Filter = LanguageManager.GetString("WAVファイル (*.wav)|*.wav|すべてのファイル (*.*)|*.*", "WAV Files (*.wav)|*.wav|All Files (*.*)|*.*");
            dlg.Title = LanguageManager.GetString("WAVファイルを開く", "Open WAV File");

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadWavFile(dlg.FileName);
            }
        }

        private void OnDragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void OnDragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data == null || !e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[]? files = (string[]?)e.Data.GetData(DataFormats.FileDrop);
            if (files == null || files.Length == 0) return;

            LoadWavFile(files[0]);
        }

        private void OnBpfClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                // 変更前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                // BPFの実行 (KaiserBpfを使用)
                IBpfFilter bpf = new KaiserBpf(nTaps: _bpfTaps, lowCutoff: _bpfLowCutoff, highCutoff: _bpfHighCutoff, beta: _bpfKaiserBeta);
                float[] filtered = bpf.ApplyFilter(_wavFile.Samples, _wavFile.SampleRate);

                _wavFile.Samples = filtered;
                _wavFile.IsModified = true;

                RefreshWaveform();
                MessageBox.Show(
                    LanguageManager.GetString("バンドパスフィルタ(BPF)を適用しました。", "Band-pass filter (BPF) applied."),
                    LanguageManager.GetString("情報", "Information"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // エラー時はプッシュした履歴を元に戻す
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"フィルタの適用に失敗しました。\n{ex.Message}", $"Failed to apply filter.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnNormalizeClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                // 変更前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                // ピークノーマライズの実行 (目標ピーク値 0.99)
                var normalizer = new PeakNormalizer(targetPeak: 0.99f);
                float[] normalized = normalizer.Apply(_wavFile.Samples);

                _wavFile.Samples = normalized;
                _wavFile.IsModified = true;

                RefreshWaveform();
                MessageBox.Show(
                    LanguageManager.GetString("ピークノーマライズを適用しました。", "Peak normalization applied."),
                    LanguageManager.GetString("情報", "Information"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // エラー時はプッシュした履歴を元に戻す
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"ノーマライズの適用に失敗しました。\n{ex.Message}", $"Failed to apply peak normalization.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnShapeClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                // 変更前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                // 自動波形整形の実行
                var shaper = new WaveShaper();
                float[] shaped = shaper.Shape(_wavFile.Samples, _wavFile.SampleRate);

                // LPF (ローパスフィルタ処理) の適用
                var lpf = new KaiserLpf(200);
                float[] filtered = lpf.ApplyFilter(shaped, _wavFile.SampleRate);

                _wavFile.Samples = filtered;
                _wavFile.IsModified = true;

                // サンプル数が変わる可能性があるため、スクロールバーの範囲を再計算
                UpdateScrollBar();
                RefreshWaveform();

                MessageBox.Show(
                    LanguageManager.GetString("自動波形整形を適用しました。", "Auto-waveform shaping applied."),
                    LanguageManager.GetString("情報", "Information"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // エラー時はプッシュした履歴を元に戻す
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"自動波形整形の適用に失敗しました。\n{ex.Message}", $"Failed to apply auto-waveform shaping.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnSaturateClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                // 変更前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                float[] samples = (float[])_wavFile.Samples.Clone();
                for (int i = 0; i < samples.Length; i++)
                {
                    samples[i] *= 1.2f;
                }

                _wavFile.Samples = samples;
                _wavFile.IsModified = true;

                RefreshWaveform();
            }
            catch (Exception ex)
            {
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"飽和処理の適用に失敗しました。\n{ex.Message}", $"Failed to apply saturation.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnSettingsClick(object? sender, EventArgs e)
        {
            using (var dialog = new SettingsDialog(_bpfTaps, _bpfLowCutoff, _bpfHighCutoff, _bpfKaiserBeta))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _bpfTaps = dialog.BpfTaps;
                    _bpfLowCutoff = dialog.BpfLowCutoff;
                    _bpfHighCutoff = dialog.BpfHighCutoff;
                    _bpfKaiserBeta = dialog.BpfKaiserBeta;
                }
            }
        }

        private void OnCjrConvertClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                var converter = new CjrConverter(_wavFile.Samples, _wavFile.SampleRate);
                byte[] cjrData = converter.Convert();

                Cursor = Cursors.Default;

                // 成功 - 保存ダイアログを表示
                using var dlg = new SaveFileDialog();
                dlg.Filter = LanguageManager.GetString("CJRファイル (*.cjr)|*.cjr", "CJR Files (*.cjr)|*.cjr");
                dlg.DefaultExt = "cjr";
                dlg.Title = LanguageManager.GetString("CJRファイルの保存", "Save CJR File");

                if (_wavFile.FilePath != null)
                {
                    dlg.FileName = Path.GetFileNameWithoutExtension(_wavFile.FilePath) + ".cjr";
                    dlg.InitialDirectory = Path.GetDirectoryName(_wavFile.FilePath);
                }

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(dlg.FileName, cjrData);
                    MessageBox.Show(
                        LanguageManager.GetString(
                            $"CJRファイルを保存しました。\n\nファイル: {Path.GetFileName(dlg.FileName)}\nサイズ: {cjrData.Length} バイト",
                            $"CJR file saved.\n\nFile: {Path.GetFileName(dlg.FileName)}\nSize: {cjrData.Length} bytes"),
                        LanguageManager.GetString("CJR変換成功", "CJR Conversion Successful"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (CjrConvertException ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, LanguageManager.GetString("CJR変換エラー", "CJR Conversion Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (ex.ErrorSampleIndex >= 0 && _wavFile.Samples.Length > 0)
                {
                    int visibleSamples = waveformPanel.VisibleSampleCount;
                    int targetScroll = ex.ErrorSampleIndex - (visibleSamples / 2);
                    int maxScroll = Math.Max(0, _wavFile.Samples.Length - visibleSamples);
                    targetScroll = Math.Clamp(targetScroll, 0, maxScroll);

                    hScrollBar.Value = targetScroll;
                    ScrollWaveformTo(targetScroll);
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(
                    LanguageManager.GetString($"CJR変換に失敗しました。\n{ex.Message}", $"Failed to convert to CJR.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnUndoClick(object? sender, EventArgs e)
        {
            if (_undoList.Count == 0) return;

            try
            {
                // 現在の状態を Redo に記録
                _redoList.Add((float[])_wavFile.Samples.Clone());
                if (_redoList.Count > 3)
                {
                    _redoList.RemoveAt(0);
                }

                // Undo から適用
                int lastIdx = _undoList.Count - 1;
                _wavFile.Samples = _undoList[lastIdx];
                _undoList.RemoveAt(lastIdx);

                _wavFile.IsModified = true;
                waveformPanel.SelectionStart = null;
                waveformPanel.SelectionEnd = null;

                UpdateScrollBar();
                RefreshWaveform();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.GetString($"元に戻す処理に失敗しました。\n{ex.Message}", $"Failed to undo.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnRedoClick(object? sender, EventArgs e)
        {
            if (_redoList.Count == 0) return;

            try
            {
                // 現在の状態を Undo に記録
                _undoList.Add((float[])_wavFile.Samples.Clone());
                if (_undoList.Count > 3)
                {
                    _undoList.RemoveAt(0);
                }

                // Redo から適用
                int lastIdx = _redoList.Count - 1;
                _wavFile.Samples = _redoList[lastIdx];
                _redoList.RemoveAt(lastIdx);

                _wavFile.IsModified = true;
                waveformPanel.SelectionStart = null;
                waveformPanel.SelectionEnd = null;

                UpdateScrollBar();
                RefreshWaveform();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.GetString($"やり直し処理に失敗しました。\n{ex.Message}", $"Failed to redo.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnDeleteClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;
            if (waveformPanel.SelectionStart == null || waveformPanel.SelectionEnd == null) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                int start = waveformPanel.SelectionStart.Value;
                int end = waveformPanel.SelectionEnd.Value;
                int min = Math.Min(start, end);
                int max = Math.Max(start, end);

                // 削除前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                int deleteLen = max - min + 1;
                int newLen = _wavFile.Samples.Length - deleteLen;
                float[] newSamples = new float[newLen];

                Array.Copy(_wavFile.Samples, 0, newSamples, 0, min);
                Array.Copy(_wavFile.Samples, max + 1, newSamples, min, _wavFile.Samples.Length - (max + 1));

                _wavFile.Samples = newSamples;
                _wavFile.IsModified = true;

                // 選択範囲をクリア
                waveformPanel.SelectionStart = null;
                waveformPanel.SelectionEnd = null;

                UpdateScrollBar();
                RefreshWaveform();
            }
            catch (Exception ex)
            {
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"データの削除に失敗しました。\n{ex.Message}", $"Failed to delete data.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void OnZeroSelectionClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;
            if (waveformPanel.SelectionStart == null || waveformPanel.SelectionEnd == null) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                int start = waveformPanel.SelectionStart.Value;
                int end = waveformPanel.SelectionEnd.Value;
                int min = Math.Min(start, end);
                int max = Math.Max(start, end);

                // 実行前のデータを履歴に保存
                PushUndoState((float[])_wavFile.Samples.Clone());

                // 選択範囲内のデータを0にする
                float[] samples = (float[])_wavFile.Samples.Clone();
                for (int i = min; i <= max; i++)
                {
                    samples[i] = 0f;
                }
                _wavFile.Samples = samples;
                _wavFile.IsModified = true;

                RefreshWaveform();
            }
            catch (Exception ex)
            {
                if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                MessageBox.Show(
                    LanguageManager.GetString($"選択範囲の無音化に失敗しました。\n{ex.Message}", $"Failed to silence selection.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// 波形で置換
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnReplaceSelectionClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;
            if (waveformPanel.SelectionStart == null || waveformPanel.SelectionEnd == null) return;

            using (var dialog = new ReplaceSelectionDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                Cursor = Cursors.WaitCursor;
                try
                {
                    int start = waveformPanel.SelectionStart.Value;
                    int end = waveformPanel.SelectionEnd.Value;
                    int min = Math.Min(start, end);
                    int max = Math.Max(start, end);

                    // 1. 振幅の決定 (ゼロクロス2回分のスキャン)
                    float maxAbs = 0f;
                    int zeroCrossCount = 0;
                    int p = min - 1;

                    if (p >= 0)
                    {
                        int prevSign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                        maxAbs = Math.Abs(_wavFile.Samples[p]);
                        p--;
                        while (p >= 0 && zeroCrossCount < 2)
                        {
                            int sign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                            if (sign != prevSign)
                            {
                                zeroCrossCount++;
                                prevSign = sign;
                            }
                            if (zeroCrossCount < 2)
                            {
                                float abs = Math.Abs(_wavFile.Samples[p]);
                                if (abs > maxAbs) maxAbs = abs;
                            }
                            p--;
                        }
                    }

                    // 前方に十分なデータがない場合は後方データをチェック
                    if (zeroCrossCount < 2)
                    {
                        maxAbs = 0f;
                        zeroCrossCount = 0;
                        p = max + 1;
                        if (p < _wavFile.Samples.Length)
                        {
                            int prevSign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                            maxAbs = Math.Abs(_wavFile.Samples[p]);
                            p++;
                            while (p < _wavFile.Samples.Length && zeroCrossCount < 2)
                            {
                                int sign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                                if (sign != prevSign)
                                {
                                    zeroCrossCount++;
                                    prevSign = sign;
                                }
                                if (zeroCrossCount < 2)
                                {
                                    float abs = Math.Abs(_wavFile.Samples[p]);
                                    if (abs > maxAbs) maxAbs = abs;
                                }
                                p++;
                            }
                        }
                    }

                    // 前後どちらも十分なデータがない、または波形が小さい場合は1.0を振幅とする
                    float amplitude = (zeroCrossCount < 2 || maxAbs < 0.1f) ? 1.0f : maxAbs;

                    // 2. 矩形波データの生成
                    double halfPeriodLen = _wavFile.SampleRate / (2.0 * dialog.SelectedFrequency);
                    int numHalfCycles = (int)Math.Round(dialog.SelectedCycles * 2.0);
                    int totalSamples = (int)Math.Round(halfPeriodLen * numHalfCycles);

                    float[] generated = new float[totalSamples];
                    for (int i = 0; i < totalSamples; i++)
                    {
                        double elapsedHalfCycles = (double)i / _wavFile.SampleRate * 2.0 * dialog.SelectedFrequency;
                        int halfCycleIdx = (int)Math.Floor(elapsedHalfCycles);

                        bool isPositiveState = (halfCycleIdx % 2 == 0);
                        if (!dialog.IsPositive)
                        {
                            isPositiveState = !isPositiveState;
                        }

                        generated[i] = isPositiveState ? amplitude : -amplitude;
                    }

                    // 生成したデータにLPFを適用 (自動波形整形と同じ仕様)
                    var lpf = new KaiserLpf(200);
                    float[] filteredGenerated = lpf.ApplyFilter(generated, _wavFile.SampleRate);

                    // 最大振幅 (amplitude) を超えた絶対値を持つサンプルの振幅を最大振幅値に制限 (クランプ)
                    for (int i = 0; i < filteredGenerated.Length; i++)
                    {
                        if (Math.Abs(filteredGenerated[i]) > amplitude)
                        {
                            filteredGenerated[i] = filteredGenerated[i] >= 0f ? amplitude : -amplitude;
                        }
                    }

                    // 3. データの置換 (履歴保存、配列生成、コピー)
                    PushUndoState((float[])_wavFile.Samples.Clone());

                    int deleteLen = max - min + 1;
                    int newLen = _wavFile.Samples.Length - deleteLen + totalSamples;
                    float[] newSamples = new float[newLen];

                    Array.Copy(_wavFile.Samples, 0, newSamples, 0, min);
                    Array.Copy(filteredGenerated, 0, newSamples, min, totalSamples);
                    Array.Copy(_wavFile.Samples, max + 1, newSamples, min + totalSamples, _wavFile.Samples.Length - (max + 1));

                    _wavFile.Samples = newSamples;
                    _wavFile.IsModified = true;

                    // 選択範囲をクリア
                    waveformPanel.SelectionStart = null;
                    waveformPanel.SelectionEnd = null;

                    UpdateScrollBar();
                    RefreshWaveform();
                }
                catch (Exception ex)
                {
                    if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                    MessageBox.Show($"選択範囲の置換に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        /// <summary>
        /// 値で置換
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnReplaceSelectionWithValueClick(object? sender, EventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;
            if (waveformPanel.SelectionStart == null || waveformPanel.SelectionEnd == null) return;

            using (var dialog = new ReplaceSelectionWithValueDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                Cursor = Cursors.WaitCursor;
                try
                {
                    int start = waveformPanel.SelectionStart.Value;
                    int end = waveformPanel.SelectionEnd.Value;
                    int min = Math.Min(start, end);
                    int max = Math.Max(start, end);

                    // 1. 振幅の決定 (ゼロクロス2回分のスキャン)
                    float maxAbs = 0f;
                    int zeroCrossCount = 0;
                    int p = min - 1;

                    if (p >= 0)
                    {
                        int prevSign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                        maxAbs = Math.Abs(_wavFile.Samples[p]);
                        p--;
                        while (p >= 0 && zeroCrossCount < 2)
                        {
                            int sign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                            if (sign != prevSign)
                            {
                                zeroCrossCount++;
                                prevSign = sign;
                            }
                            if (zeroCrossCount < 2)
                            {
                                float abs = Math.Abs(_wavFile.Samples[p]);
                                if (abs > maxAbs) maxAbs = abs;
                            }
                            p--;
                        }
                    }

                    // 前方に十分なデータがない場合は後方データをチェック
                    if (zeroCrossCount < 2)
                    {
                        maxAbs = 0f;
                        zeroCrossCount = 0;
                        p = max + 1;
                        if (p < _wavFile.Samples.Length)
                        {
                            int prevSign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                            maxAbs = Math.Abs(_wavFile.Samples[p]);
                            p++;
                            while (p < _wavFile.Samples.Length && zeroCrossCount < 2)
                            {
                                int sign = _wavFile.Samples[p] >= 0f ? 1 : -1;
                                if (sign != prevSign)
                                {
                                    zeroCrossCount++;
                                    prevSign = sign;
                                }
                                if (zeroCrossCount < 2)
                                {
                                    float abs = Math.Abs(_wavFile.Samples[p]);
                                    if (abs > maxAbs) maxAbs = abs;
                                }
                                p++;
                            }
                        }
                    }

                    // 前後どちらも十分なデータがない、または波形が小さい場合は1.0を振幅とする
                    float amplitude = (zeroCrossCount < 2 || maxAbs < 0.1f) ? 1.0f : maxAbs;

                    // 2. 1バイトデータのビットストリーム化
                    // スタートビット(0) + データ8ビット(LSBファースト) + ストップビット3ビット(1, 1, 1) = 12ビット
                    int[] bits = new int[12];
                    bits[0] = 0; // スタートビット
                    for (int i = 0; i < 8; i++)
                    {
                        bits[i + 1] = (dialog.SelectedValue >> i) & 1;
                    }
                    bits[9] = 1;  // ストップビット1
                    bits[10] = 1; // ストップビット2
                    bits[11] = 1; // ストップビット3

                    // 3. 波形の生成
                    double hp2400 = (double)_wavFile.SampleRate / 4800.0;
                    double hp1200 = (double)_wavFile.SampleRate / 2400.0;

                    List<float> generatedList = new List<float>();
                    float currentSign = dialog.IsPositive ? 1.0f : -1.0f;
                    double cumulativeDuration = 0.0;

                    foreach (int bit in bits)
                    {
                        int halfCycles;
                        double expectedHalfPeriodLen;

                        if (bit == 0)
                        {
                            // bit 0 (2400Hz)
                            halfCycles = (dialog.SelectedBaudRate == 1200) ? 8 : 2;
                            expectedHalfPeriodLen = hp2400;
                        }
                        else
                        {
                            // bit 1 (1200Hz)
                            halfCycles = (dialog.SelectedBaudRate == 1200) ? 4 : 1;
                            expectedHalfPeriodLen = hp1200;
                        }

                        for (int h = 0; h < halfCycles; h++)
                        {
                            cumulativeDuration += expectedHalfPeriodLen;
                            int targetLength = (int)Math.Round(cumulativeDuration);
                            int lengthToGenerate = targetLength - generatedList.Count;

                            float sampleValue = currentSign * amplitude;
                            for (int s = 0; s < lengthToGenerate; s++)
                            {
                                generatedList.Add(sampleValue);
                            }

                            currentSign = -currentSign;
                        }
                    }

                    float[] generated = generatedList.ToArray();

                    // 生成したデータにLPFを適用 (自動波形整形と同じ仕様)
                    var lpf = new KaiserLpf(200);
                    float[] filteredGenerated = lpf.ApplyFilter(generated, _wavFile.SampleRate);

                    // 最大振幅 (amplitude) を超えた絶対値を持つサンプルの振幅を最大振幅値に制限 (クランプ)
                    for (int i = 0; i < filteredGenerated.Length; i++)
                    {
                        if (Math.Abs(filteredGenerated[i]) > amplitude)
                        {
                            filteredGenerated[i] = filteredGenerated[i] >= 0f ? amplitude : -amplitude;
                        }
                    }

                    // 4. データの置換 (履歴保存、配列生成、コピー)
                    PushUndoState((float[])_wavFile.Samples.Clone());

                    int deleteLen = max - min + 1;
                    int newLen = _wavFile.Samples.Length - deleteLen + filteredGenerated.Length;
                    float[] newSamples = new float[newLen];

                    Array.Copy(_wavFile.Samples, 0, newSamples, 0, min);
                    Array.Copy(filteredGenerated, 0, newSamples, min, filteredGenerated.Length);
                    Array.Copy(_wavFile.Samples, max + 1, newSamples, min + filteredGenerated.Length, _wavFile.Samples.Length - (max + 1));

                    _wavFile.Samples = newSamples;
                    _wavFile.IsModified = true;

                    // 選択範囲をクリア
                    waveformPanel.SelectionStart = null;
                    waveformPanel.SelectionEnd = null;

                    UpdateScrollBar();
                    RefreshWaveform();
                }
                catch (Exception ex)
                {
                    if (_undoList.Count > 0) _undoList.RemoveAt(_undoList.Count - 1);
                    MessageBox.Show($"選択範囲の値置換に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void OnWaveformPanelScrollRequested(object? sender, int newScrollPos)
        {
            int visible = waveformPanel.VisibleSampleCount;
            int maxScroll = Math.Max(0, _wavFile.Samples.Length - visible);
            newScrollPos = Math.Clamp(newScrollPos, 0, maxScroll);

            hScrollBar.Value = newScrollPos;
            ScrollWaveformTo(newScrollPos);
        }

        private void OnSaveAs(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter = LanguageManager.GetString("WAVファイル (*.wav)|*.wav", "WAV Files (*.wav)|*.wav");
            dlg.Title = LanguageManager.GetString("名前を付けて保存", "Save As");
            dlg.FileName = _wavFile.FilePath != null ? Path.GetFileName(_wavFile.FilePath) : "output.wav";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _wavFile.Save(dlg.FileName);
                    Text = $"JR2WAV Editor - {Path.GetFileName(dlg.FileName)}";
                    UpdateMenuState();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        LanguageManager.GetString($"ファイルの保存に失敗しました。\n{ex.Message}", $"Failed to save file.\n{ex.Message}"),
                        LanguageManager.GetString("エラー", "Error"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OnOverwriteSave(object? sender, EventArgs e)
        {
            if (_wavFile.FilePath == null)
            {
                OnSaveAs(sender, e);
                return;
            }

            try
            {
                _wavFile.Save(_wavFile.FilePath);
                UpdateMenuState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LanguageManager.GetString($"ファイルの保存に失敗しました。\n{ex.Message}", $"Failed to save file.\n{ex.Message}"),
                    LanguageManager.GetString("エラー", "Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnIncreaseDisplayInterval(object? sender, EventArgs e)
        {
            if (waveformPanel.DisplayInterval < Constant.MaxDisplayInterval)
            {
                waveformPanel.DisplayInterval++;
                UpdateScrollBar();
                RefreshWaveform();
            }
        }

        private void OnDecreaseDisplayInterval(object? sender, EventArgs e)
        {
            if (waveformPanel.DisplayInterval > Constant.MinDisplayInterval)
            {
                waveformPanel.DisplayInterval--;
                UpdateScrollBar();
                RefreshWaveform();
            }
        }

        private void OnIncreaseAnchorInterval(object? sender, EventArgs e)
        {
            if (_anchorEditor.IncreaseInterval())
            {
                RefreshWaveform();
            }
        }

        private void OnDecreaseAnchorInterval(object? sender, EventArgs e)
        {
            if (_anchorEditor.DecreaseInterval())
            {
                RefreshWaveform();
            }
        }

        private void ScrollWaveformTo(int scrollPos)
        {
            waveformPanel.ScrollPosition = scrollPos;
            timeRuler.ScrollPosition = scrollPos;
            blockNameRuler.UpdatePosition(scrollPos, waveformPanel.DisplayInterval);
            waveformPanel.Invalidate();
            timeRuler.Invalidate();
            blockNameRuler.Invalidate();
        }

        private void OnScroll(object? sender, ScrollEventArgs e)
        {
            ScrollWaveformTo(hScrollBar.Value);
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (_wavFile.Samples.Length == 0) return;

            int visibleSamples = waveformPanel.VisibleSampleCount;
            int maxScroll = Math.Max(0, _wavFile.Samples.Length - visibleSamples);

            if (e.KeyCode == Keys.Left)
            {
                int change = e.Shift ? hScrollBar.LargeChange : hScrollBar.SmallChange;
                int newValue = Math.Max(0, hScrollBar.Value - change);
                if (newValue != hScrollBar.Value)
                {
                    hScrollBar.Value = newValue;
                    ScrollWaveformTo(newValue);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                int change = e.Shift ? hScrollBar.LargeChange : hScrollBar.SmallChange;
                int newValue = Math.Min(maxScroll, hScrollBar.Value + change);
                if (newValue != hScrollBar.Value)
                {
                    hScrollBar.Value = newValue;
                    ScrollWaveformTo(newValue);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void OnAnchorMoved(object? sender, EventArgs e)
        {
            _wavFile.IsModified = true;
            UpdateMenuState();
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_wavFile.IsModified)
            {
                var result = MessageBox.Show(
                    LanguageManager.GetString("変更が保存されていません。保存しますか？", "Changes are not saved. Do you want to save?"),
                    LanguageManager.GetString("確認", "Confirm"),
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                if (result == DialogResult.Yes)
                {
                    OnOverwriteSave(sender, e);
                    if (_wavFile.IsModified)
                    {
                        e.Cancel = true; // 保存がキャンセルされた
                    }
                }
            }
        }

        private void versionMenuItem_Click(object? sender, EventArgs e)
        {
            var asm = System.Reflection.Assembly.GetExecutingAssembly();
            var version = asm.GetName().Version;
            string versionStr = version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "0.0.0";
            MessageBox.Show(
                LanguageManager.GetString($"JR2Wav Editor バージョン {versionStr}", $"JR2Wav Editor Version {versionStr}"),
                LanguageManager.GetString("バージョン情報", "Version Information"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// デフォルトブラウザで"https://find-jr200.github.io/jr2waved/"を開く
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void helpMenuItem_Click(object? sender, EventArgs e)
        {
            var psi = new ProcessStartInfo
            {
                FileName = LanguageManager.GetString( "https://find-jr200.github.io/jr2waved/index.html", "https://find-jr200.github.io/jr2waved/index_en.html"),
                UseShellExecute = true
            };

            Process.Start(psi);
        }

        private void OnLangJapaneseClick(object? sender, EventArgs e)
        {
            LanguageManager.CurrentLanguage = AppLanguage.Japanese;
            UpdateLanguageMenuCheckState();
            ApplyLanguage();
        }

        private void OnLangEnglishClick(object? sender, EventArgs e)
        {
            LanguageManager.CurrentLanguage = AppLanguage.English;
            UpdateLanguageMenuCheckState();
            ApplyLanguage();
        }

        private void UpdateLanguageMenuCheckState()
        {
            langJapaneseMenuItem.Checked = (LanguageManager.CurrentLanguage == AppLanguage.Japanese);
            langEnglishMenuItem.Checked = (LanguageManager.CurrentLanguage == AppLanguage.English);
        }

        private void ApplyLanguage()
        {
            // メニューバー
            fileMenu.Text = LanguageManager.GetString("ファイル(&F)", "&File");
            openMenuItem.Text = LanguageManager.GetString("読み込み(&O)...", "&Open...");
            saveAsMenuItem.Text = LanguageManager.GetString("名前を付けて保存(&A)...", "Save &As...");
            overwriteSaveMenuItem.Text = LanguageManager.GetString("上書き保存(&S)", "&Save");
            exitMenuItem.Text = LanguageManager.GetString("終了(&X)", "E&xit");

            editMenu.Text = LanguageManager.GetString("編集(&E)", "&Edit");
            undoMenuItem.Text = LanguageManager.GetString("元に戻す(&U)", "&Undo");
            redoMenuItem.Text = LanguageManager.GetString("やり直し(&R)", "&Redo");
            deleteMenuItem.Text = LanguageManager.GetString("削除(&D)", "&Delete");
            zeroSelectionMenuItem.Text = LanguageManager.GetString("選択範囲を0にする(&Z)", "Replace Selection with &Zero");
            replaceSelectionMenuItem.Text = LanguageManager.GetString("選択範囲を波形で置換(&W)...", "Replace Selection with &Waveform...");
            replaceSelectionWithValueMenuItem.Text = LanguageManager.GetString("選択範囲を値で置換(&V)...", "Replace Selection with &Value...");

            viewMenu.Text = LanguageManager.GetString("表示(&V)", "&View");
            increaseDisplayIntervalMenuItem.Text = LanguageManager.GetString("表示間隔を広げる(&W)", "Increase Display Interval(&W)");
            decreaseDisplayIntervalMenuItem.Text = LanguageManager.GetString("表示間隔を狭める(&N)", "Decrease Display Interval(&N)");
            increaseAnchorIntervalMenuItem.Text = LanguageManager.GetString("アンカー間隔を広げる(&E)", "Increase Anchor Interval(&E)");
            decreaseAnchorIntervalMenuItem.Text = LanguageManager.GetString("アンカー間隔を狭める(&R)", "Decrease Anchor Interval(&R)");

            toolMenu.Text = LanguageManager.GetString("ツール(&T)", "&Tools");
            bpfMenuItem.Text = LanguageManager.GetString("BPF(&B)", "&BPF");
            normalizeMenuItem.Text = LanguageManager.GetString("ノーマライズ(&N)", "&Normalize");
            saturateMenuItem.Text = LanguageManager.GetString("飽和(&S)", "&Saturate");
            shapeMenuItem.Text = LanguageManager.GetString("自動波形整形(&A)", "&Auto-Waveform Shaping");
            cjrMenuItem.Text = LanguageManager.GetString("CJR変換(&C)...", "&Convert to CJR...");
            optionMenu.Text = LanguageManager.GetString("オプション(&O)", "&Options");
            settingsMenuItem.Text = LanguageManager.GetString("BPF設定(&S)...", "BPF &Settings...");

            helpMenu.Text = LanguageManager.GetString("Help(&H)", "&Help");
            helpMenuItem.Text = LanguageManager.GetString("ヘルプ(&H)...", "&Help...");
            languageMenuItem.Text = LanguageManager.GetString("言語 (Language)", "&Language");
            langJapaneseMenuItem.Text = "日本語 (&Japanese)";
            langEnglishMenuItem.Text = "&English";
            versionMenuItem.Text = LanguageManager.GetString("バージョン情報(&V)...", "&Version Info...");

            // コンテキストメニュー
            ctxZeroSelectionMenuItem.Text = LanguageManager.GetString("選択範囲を0にする(&Z)", "Replace Selection with &Zero");
            ctxReplaceSelectionMenuItem.Text = LanguageManager.GetString("選択範囲を波形で置換(&W)...", "Replace Selection with &Waveform...");
            ctxReplaceSelectionWithValueMenuItem.Text = LanguageManager.GetString("選択範囲を値で置換(&V)...", "Replace Selection with &Value...");

            // その他の表示パーツ
            UpdateStatusBar();
            UpdateBlocks();
        }
    }
}
