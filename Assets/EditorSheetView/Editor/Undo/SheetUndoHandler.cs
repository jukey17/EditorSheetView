using System;
using System.Collections.Generic;
using UnityEditor;
using UnityUndo = UnityEditor.Undo;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public sealed class SheetUndoHandler<TRowData> : ISheetUndoHandler
    {
        private readonly SheetUndoBuffer _buffer;
        private readonly ISheetUndoSerializer<TRowData> _serializer;
        private readonly Func<IReadOnlyList<TRowData>> _getRows;
        private readonly Action<List<TRowData>> _setRows;
        private readonly Func<string> _getSearch;
        private readonly Action<string> _setSearch;
        private readonly Func<(int col, bool asc)> _getSort;
        private readonly Action<int, bool> _setSort;
        private readonly Func<int[]> _getSelection;
        private readonly Action<int[]> _setSelection;
        private readonly Action _reload;
        private readonly int _maxHistory;
        private bool _isApplyingUndo;

        public bool IsApplyingUndo => _isApplyingUndo;

        public SheetUndoHandler(
            SheetUndoBuffer buffer,
            ISheetUndoSerializer<TRowData> serializer,
            Func<IReadOnlyList<TRowData>> getRows,
            Action<List<TRowData>> setRows,
            Func<string> getSearch,
            Action<string> setSearch,
            Func<(int col, bool asc)> getSort,
            Action<int, bool> setSort,
            Func<int[]> getSelection,
            Action<int[]> setSelection,
            Action reload,
            int maxHistory)
        {
            _buffer = buffer;
            _serializer = serializer;
            _getRows = getRows;
            _setRows = setRows;
            _getSearch = getSearch;
            _setSearch = setSearch;
            _getSort = getSort;
            _setSort = setSort;
            _getSelection = getSelection;
            _setSelection = setSelection;
            _reload = reload;
            _maxHistory = Math.Max(1, maxHistory);

            UnityUndo.undoRedoPerformed += ApplySnapshot;
        }

        public void Record(string actionName)
        {
            if (_isApplyingUndo || _buffer == null)
            {
                return;
            }

            UnityUndo.RecordObject(_buffer, actionName);
        }

        public void CaptureSnapshot()
        {
            if (_isApplyingUndo || _buffer == null)
            {
                return;
            }

            var snapshot = CreateSnapshot();
            PushSnapshot(snapshot);
            _buffer.Revision++;
            EditorUtility.SetDirty(_buffer);
        }

        public void ApplySnapshot()
        {
            if (_buffer == null || _serializer == null)
            {
                return;
            }

            var snapshots = _buffer.Snapshots;
            if (snapshots == null || snapshots.Count == 0)
            {
                return;
            }

            var index = _buffer.CurrentIndex;
            if (index < 0 || index >= snapshots.Count)
            {
                return;
            }

            _isApplyingUndo = true;
            try
            {
                var snapshot = snapshots[index];
                var rows = _serializer.Deserialize(snapshot.rowsSnapshot);
                _setRows(rows);
                _setSearch(snapshot.searchString ?? string.Empty);
                _setSort(snapshot.sortedColumnIndex, snapshot.sortAscending);
                _reload?.Invoke();
                _setSelection(snapshot.selection ?? new int[0]);
            }
            finally
            {
                _isApplyingUndo = false;
            }
        }

        private SheetUndoSnapshot CreateSnapshot()
        {
            var rowsSnapshot = _serializer.Serialize(_getRows());
            var search = _getSearch() ?? string.Empty;
            var (col, asc) = _getSort();
            var selection = _getSelection() ?? new int[0];

            return new SheetUndoSnapshot
            {
                rowsSnapshot = rowsSnapshot,
                searchString = search,
                sortedColumnIndex = col,
                sortAscending = asc,
                selection = selection
            };
        }

        private void PushSnapshot(SheetUndoSnapshot snapshot)
        {
            var snapshots = _buffer.Snapshots;
            if (snapshots.Count < _maxHistory)
            {
                snapshots.Add(snapshot);
                _buffer.Head = snapshots.Count - 1;
                _buffer.Count = snapshots.Count;
                _buffer.CurrentIndex = _buffer.Head;
                return;
            }

            if (_buffer.Head < 0 || _buffer.Head >= _maxHistory)
            {
                _buffer.Head = _maxHistory - 1;
            }

            var nextHead = (_buffer.Head + 1) % _maxHistory;
            snapshots[nextHead] = snapshot;
            _buffer.Head = nextHead;
            _buffer.Count = _maxHistory;
            _buffer.CurrentIndex = _buffer.Head;
        }
    }
}
