using UnityEditor.IMGUI.Controls;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetViewColumnFactory
    {
        public ISheetViewColumn[] CreateTreeViewColumns<TRowData>();
        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>();
    }
}
