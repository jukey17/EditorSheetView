using UnityEditor.IMGUI.Controls;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="SheetTreeView{TRowData}"/> が参照する表示状態を表すインターフェースです。
    /// </summary>
    public interface ISheetTreeViewState
    {
        /// <summary>
        /// ツリービュー状態を取得します。
        /// </summary>
        TreeViewState<int> TreeViewState { get; }

        /// <summary>
        /// マルチカラムヘッダー状態を取得します。
        /// </summary>
        MultiColumnHeaderState ColumnHeaderState { get; }
    }
}
