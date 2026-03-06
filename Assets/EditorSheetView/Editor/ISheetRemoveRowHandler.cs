namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行削除の通知を受け取るためのインターフェースです。
    /// </summary>
    public interface ISheetRemoveRowHandler
    {
        /// <summary>
        /// 指定行データの削除が要求されたことを通知します。
        /// </summary>
        /// <param name="rowData">削除対象の行データです。</param>
        public void OnRemove(object rowData);
    }
}
