using UnityEditor.IMGUI.Controls;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetColumnFactory
    {
        public ISheetColumn[] CreateTreeViewColumns<TRowData>();
        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>();
    }
}
