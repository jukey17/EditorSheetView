using System;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;
using UnityEditor.IMGUI.Controls;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal interface ISheetSortStateActions
    {
        void Reload();
        void UpdateSelection();
    }

    internal sealed class SheetSortStateController<TRowData>
    {
        private readonly MultiColumnHeader _multiColumnHeader;
        private readonly ISheetColumn[] _columns;
        private readonly SheetRowStore<TRowData> _rowStore;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly ISheetSortStateActions _actions;
        private bool _isViewStateDirty;
        private bool _suppressSortingChanged;

        public SheetSortStateController(
            ISheetSortStateActions actions,
            MultiColumnHeader multiColumnHeader,
            ISheetColumn[] columns,
            SheetRowStore<TRowData> rowStore,
            ISheetUndoHandler undoHandler = null)
        {
            _actions = actions ?? throw new ArgumentNullException(nameof(actions));
            _multiColumnHeader = multiColumnHeader ?? throw new ArgumentNullException(nameof(multiColumnHeader));
            _columns = columns ?? throw new ArgumentNullException(nameof(columns));
            _rowStore = rowStore ?? throw new ArgumentNullException(nameof(rowStore));
            _undoHandler = undoHandler;
        }

        public (int columnIndex, bool ascending) GetSortState()
        {
            var columnHeaderState = _multiColumnHeader.state;
            if (columnHeaderState?.columns == null)
            {
                return (-1, true);
            }

            var index = columnHeaderState.sortedColumnIndex;
            if (index < 0 || index >= _columns.Length || index >= columnHeaderState.columns.Length)
            {
                return (-1, true);
            }

            var ascending = columnHeaderState.columns[index].sortedAscending;
            return (index, ascending);
        }

        public void SetSortState(int columnIndex, bool ascending)
        {
            // NOTE: sortingChangedの再入を抑止します。
            _suppressSortingChanged = true;
            try
            {
                if (columnIndex < 0 || columnIndex >= _columns.Length)
                {
                    _multiColumnHeader.sortedColumnIndex = -1;
                    SyncSortState(-1, true);
                    return;
                }

                _multiColumnHeader.SetSorting(columnIndex, ascending);
                SyncSortState(columnIndex, ascending);
            }
            finally
            {
                _suppressSortingChanged = false;
            }
        }

        public void OnSortingChanged(MultiColumnHeader header)
        {
            if (_suppressSortingChanged)
            {
                return;
            }

            var sortedColumnIndex = header.sortedColumnIndex;
            if (sortedColumnIndex < 0 || sortedColumnIndex >= _columns.Length)
            {
                SyncSortState(-1, true);
                return;
            }

            var ascending = header.IsSortedAscending(sortedColumnIndex);
            SyncSortState(sortedColumnIndex, ascending);

            SortRows(sortedColumnIndex, ascending, true, true);
        }

        public void MarkViewStateDirty()
        {
            _isViewStateDirty = true;
        }

        public void ApplyViewStateIfDirty()
        {
            if (!_isViewStateDirty)
            {
                return;
            }

            _isViewStateDirty = false;
            ApplySortStateFromHeader();
            _actions.Reload();
            _actions.UpdateSelection();
        }

        private void ApplySortStateFromHeader()
        {
            var sort = GetSortState();
            if (sort.columnIndex < 0)
            {
                return;
            }

            SortRows(sort.columnIndex, sort.ascending, false, false);
        }

        private void SyncSortState(int columnIndex, bool ascending)
        {
            var columnHeaderState = _multiColumnHeader.state;
            if (columnHeaderState?.columns == null)
            {
                return;
            }

            if (columnIndex < 0 || columnIndex >= columnHeaderState.columns.Length)
            {
                columnHeaderState.sortedColumnIndex = -1;
                return;
            }

            columnHeaderState.sortedColumnIndex = columnIndex;
            columnHeaderState.columns[columnIndex].sortedAscending = ascending;
        }

        private void SortRows(int columnIndex, bool ascending, bool reload, bool recordUndo)
        {
            if (columnIndex < 0 || columnIndex >= _columns.Length)
            {
                return;
            }

            if (recordUndo)
            {
                _undoHandler?.Record("Sort");
            }

            var column = _columns[columnIndex];
            // NOTE: 列ごとの比較規則に従って並び替えます。
            _rowStore.SortRows(column, ascending);

            if (reload)
            {
                _actions.Reload();
            }

            if (recordUndo)
            {
                _undoHandler?.CaptureSnapshot();
            }
        }
    }
}
