namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行データの既定値を生成するためのファクトリインターフェースです。
    /// </summary>
    public interface ISheetRowDataFactory<out TRowData>
    {
        /// <summary>
        /// 既定の行データを生成します。
        /// </summary>
        /// <returns>生成した行データを返却します。</returns>
        public TRowData CreateDefault();
    }
}
