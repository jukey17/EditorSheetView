using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetViewColumn
    {
        public void Draw(Rect rect, object rowData);
    }
}
