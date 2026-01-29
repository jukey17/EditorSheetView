using System;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetColumn
    {
        void DrawCell(Rect rect, object rowData);

        int Compare(object a, object b);
    }
}
