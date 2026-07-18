namespace WavEditor
{
    /// <summary>
    /// バンドパスフィルタを適用するための共通インターフェース
    /// </summary>
    public interface IBpfFilter
    {
        /// <summary>
        /// 入力信号にFIRバンドパスフィルタを適用する
        /// </summary>
        /// <param name="signal">入力波形データ (-1.0 ～ +1.0)</param>
        /// <param name="sampleRate">サンプリング周波数 (Hz)</param>
        /// <returns>フィルタ適用後の波形データ</returns>
        float[] ApplyFilter(float[] signal, int sampleRate);
    }

    /// <summary>
    /// BPFフィルタの特性タイプ
    /// </summary>
    public enum FilterType
    {
        /// <summary>カイザー窓特性</summary>
        Kaiser
    }
}
