using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetColumn
    {
        public void DrawCell(Rect rect, object rowData);
    }
}
