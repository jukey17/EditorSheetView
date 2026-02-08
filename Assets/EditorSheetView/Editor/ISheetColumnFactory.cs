using UnityEditor.IMGUI.Controls;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行データ型に応じた列定義を生成するためのファクトリインターフェースです。
    /// </summary>
    /// <remarks>
    /// 既定実装は <see cref="DefaultSheetColumnFactory"/> です。
    /// </remarks>
    public interface ISheetColumnFactory
    {
        /// <summary>
        /// <see cref="TreeView{T}"/> 用の列実装を生成します。
        /// </summary>
        /// <typeparam name="TRowData">行データ型です。</typeparam>
        /// <returns>生成した列配列を返却します。</returns>
        public ISheetColumn[] CreateTreeViewColumns<TRowData>();
        /// <summary>
        /// <see cref="MultiColumnHeaderState"/> 用の列定義を生成します。
        /// </summary>
        /// <typeparam name="TRowData">行データ型です。</typeparam>
        /// <returns>生成したヘッダー列定義配列を返却します。</returns>
        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>();
    }
}
