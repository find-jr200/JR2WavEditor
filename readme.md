# JR2WAV Editor - WAV Waveform Editor \& JR-200 Data Recovery Software

\---

### About JR2WAV Editor

JR2WAV Editor is a high-precision WAV waveform editing and data recovery tool designed to analyze cassette tape signals from the classic Panasonic "JR-200U" computer, perform noise reduction, shape waveforms, and convert/recover the programs into CJR format.  
It helps users visually inspect degraded audio data recorded from legacy cassette tapes, manually fine-tune samples, apply signal processing filters, and restore program binaries.

### Key Features

* **WAV Import \& Export**

  * **Supported Input**: Uncompressed WAV, 22kHz to 48kHz, 8/16-bit, Mono or Stereo.
  * **Stereo Conversion**: Stereo (2ch) files can be mixed/imported using "Left/Right Average", "Left Only", or "Right Only" options.
  * **Output Format**: Mono (1ch) WAV format with the same sampling rate as the original file.
* **Waveform Visualization \& Anchor Editing**

  * Drag diamond-shaped anchor points vertically to directly modify sample amplitudes.
  * Customize waveform horizontal zoom (dot interval) and anchor interval.
* **Timeline \& Block Structure Visualizer**

  * Time ruler with 10ms tick marks and 1-second interval labels.
  * Automatically analyzes and displays JR-200 cassette blocks (Header, Data, and Footer Blocks) on the timeline.
* **Range Selection \& Operations**

  * Delete ranges (filling the gap), zero-clear (silence), replace with custom values, or replace with standard pulse waves (1200Hz / 2400Hz).
* **Signal Processing Tools**

  * Bandpass Filter (BPF)  for noise reduction.
  * Automatic Waveform Shaping (binarization for cleaning up pulse signals).
  * Peak Normalization.
  * Real-time CJR decodability check and CJR file generation.

### System Requirements

* **OS**: Windows 10 / 11
* **Runtime**: .NET 8.0 or later

### Quick Start

1. Launch `JR2WavEd.exe`.
2. Go to **File** > **Open** and load a WAV file recorded from a JR-200 cassette tape. Drug \& drop is supported.
3. Apply filters like **Tool** > **Bandpass Filter** or **Automatic Waveform Shaping** if the wave is distorted and block analysis fails.
4. For segments with decoding errors, zoom in and manually edit individual samples by dragging anchors.
5. Check if the code decodes properly via **Tool** > **Convert to CJR** and export the recovered binary.

\---

### JR2WAV Editor について

JR2WAV Editorは、National JR-200用のカセットテープ音声を解析し、ノイズ除去や波形整形、データの復元（CJR形式への変換）を行うためのWAVファイル編集ツールです。  
経年劣化などで壊れて読み込めなくなったカセットテープのWAVデータを視覚的に確認しながら、サンプル単位での微調整やフィルタ処理を行うことで、プログラムデータの復旧を支援します。

### 主な機能

* **WAVファイルのインポート・エクスポート**

  * **入力対応形式**: サンプリング周波数 22kHz〜48kHz、ビット深度 8bit/16bit、非圧縮のモノラル/ステレオWAV形式。
  * **ステレオ対応**: ステレオ(2ch)ファイルの場合は、左右の平均・左チャンネルのみ・右チャンネルのみのいずれかの方法を選択してモノラル(1ch)データとして読み込みます。
  * **出力形式**: モノラル(1ch)固定。サンプリング周波数は読み込み元のファイルと同一のWAV形式。
* **波形描画とアンカー編集**

  * 波形上のアンカーポイントをマウスの左ドラッグで上下に動かし、サンプル単位で振幅（波形の形状）を直接修正できます。
  * 波形表示間隔（ズーム）およびアンカー間隔をメニューからカスタマイズ可能。
* **タイムライン \& ブロック構造表示**

  * 10ミリ秒（msec）ごとの目盛りと1秒（sec）ごとの秒数を示すタイムルーラーを搭載。
  * JR-200カセットテープのデータ構造を解析し、ヘッダブロック・データブロック・フッタブロックの位置と情報をタイムライン上に視覚的に表示します。
* **範囲選択と各種波形編集**

  * 選択範囲の削除（詰める）、無音化（0クリア）、指定した値での置換、標準的な矩形波（1200Hz/2400Hz）での置換などが可能です。
* **信号処理ツール**

  * バンドパスフィルタ（BPF）による低域・高域ノイズの除去。
  * 自動波形整形（2値化による波形のクリーンアップ）。
  * ピークノーマライズ（音量の最適化）。
  * CJR変換チェック機能（JR-200プログラム形式へのデコード検証およびファイル出力）。

### 動作環境

* **OS**: Windows 10 / 11
* **ランタイム**: .NET 8.0 以降

### クイックスタート

1. `JR2WavEd.exe` を起動します。
2. 「ファイル」メニュー ＞ 「読み込み」から、カセットテープから録音したWAVファイルを選択してインポートします。ドラッグ＆ドロップも可能。
3. 波形が崩れていてデータブロックが解析できない場合は、「ツール」メニュー ＞ 「バンドパスフィルタ」や「自動波形整形」などのフィルタ機能を試します。
4. それでもデコードエラーが残る部分は、ズームして波形上のアンカーポイントを直接マウスでドラッグし、正しいパルス波形になるように手動で修正します。
5. 「ツール」メニュー ＞ 「CJR化」から変換チェックを行い、エラーなく変換できる状態になったら「CJRファイルとして保存」でデータを復元します。

