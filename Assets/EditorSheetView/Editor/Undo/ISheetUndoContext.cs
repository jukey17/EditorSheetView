namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undo用の状態取得と適用を行うためのコンテキストインターフェースです。
    /// </summary>
    public interface ISheetUndoContext<TRowData>
    {
        /// <summary>
        /// 現在の状態を取得します。
        /// </summary>
        /// <returns>取得した状態を返却します。</returns>
        SheetUndoState<TRowData> CaptureState();

        /// <summary>
        /// 取得済み状態を適用します。
        /// </summary>
        /// <param name="state">適用する状態です。</param>
        void ApplyState(SheetUndoState<TRowData> state);
    }
}
