using System;
using System.Collections.Generic;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public sealed class SheetUndoState<TRowData>
    {
        public List<TRowData> Rows { get; }
        public int[] RowIds { get; }
        public string SearchString { get; }
        public int SortedColumnIndex { get; }
        public bool SortAscending { get; }
        public int[] Selection { get; }

        public SheetUndoState(
            List<TRowData> rows,
            int[] rowIds,
            string searchString,
            int sortedColumnIndex,
            bool sortAscending,
            int[] selection)
        {
            Rows = rows ?? new List<TRowData>();
            RowIds = rowIds ?? Array.Empty<int>();
            SearchString = searchString ?? string.Empty;
            SortedColumnIndex = sortedColumnIndex;
            SortAscending = sortAscending;
            Selection = selection ?? Array.Empty<int>();
        }
    }
}
