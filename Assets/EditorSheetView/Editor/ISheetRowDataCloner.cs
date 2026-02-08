namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行データの複製処理を定義するインターフェースです。
    /// </summary>
    /// <typeparam name="TRowData">行データの型です。</typeparam>
    public interface ISheetRowDataCloner<TRowData>
    {
        /// <summary>
        /// 行データを複製します。
        /// </summary>
        /// <param name="source">複製元の行データです。</param>
        /// <returns>複製した行データを返却します。</returns>
        TRowData Clone(TRowData source);
    }
}

