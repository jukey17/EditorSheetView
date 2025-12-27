using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetCellEditor
    {
        bool TryEdit(Rect rect, object current, out object next);
    }
}
