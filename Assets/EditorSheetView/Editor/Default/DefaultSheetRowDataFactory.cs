namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 既定コンストラクタを使って行データを生成するファクトリです。
    /// </summary>
    public sealed class DefaultSheetRowDataFactory<TRowData> : ISheetRowDataFactory<TRowData>
        where TRowData : new()
    {
        /// <summary>
        /// 既定の行データを生成します。
        /// </summary>
        /// <returns>生成した行データを返却します。</returns>
        public TRowData CreateDefault()
        {
            return new TRowData();
        }
    }
}
