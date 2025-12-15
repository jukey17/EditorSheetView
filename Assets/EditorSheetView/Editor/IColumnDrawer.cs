using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface IColumnDrawer
    {
        object Draw(Rect rect, object value);
    }
}
