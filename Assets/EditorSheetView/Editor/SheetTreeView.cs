using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetTreeView<TRowData> : TreeView<int>
    {
        public TRowData[] ToArray()
        {
            var result = new TRowData[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Data;
            }

            return result;
        }

        public int RowCount => _rows.Count;

        public TRowData GetRow(int index)
        {
            return _rows[index].Data;
        }

        private readonly List<RowEntry> _rows = new();
        private readonly Dictionary<int, int> _idLookup = new();
        private readonly ISheetColumn[] _columns;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly MultiColumnHeader _multiColumnHeader;
        private bool _suppressSortingChanged;
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;
        private int _nextRowId;

        public SheetTreeView(
            TreeViewState<int> treeViewState,
            MultiColumnHeaderState multiColumnHeaderState,
            ISheetColumnFactory columnFactory,
            ISheetUndoHandler undoHandler)
            : base(treeViewState, new MultiColumnHeader(multiColumnHeaderState))
        {
            _multiColumnHeader = multiColumnHeader;
            _columns = columnFactory.CreateTreeViewColumns<TRowData>();
            _undoHandler = undoHandler;

            multiColumnHeader.sortingChanged += OnSortingChanged;

            Reload();
        }

        public void AddRow(TRowData row, bool reload = true)
        {
            _undoHandler?.Record("Add Row");
            _rows.Add(new RowEntry(row, GenerateRowId()));
            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        public void AddRangeRows(IEnumerable<TRowData> rows, bool reload = true)
        {
            _undoHandler?.Record("Add Rows");
            if (rows != null)
            {
                foreach (var row in rows)
                {
                    _rows.Add(new RowEntry(row, GenerateRowId()));
                }
            }

            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        public void RemoveRow(TRowData row, bool reload = true)
        {
            _undoHandler?.Record("Remove Row");

            var comparer = EqualityComparer<TRowData>.Default;
            for (var i = 0; i < _rows.Count; i++)
            {
                if (comparer.Equals(_rows[i].Data, row))
                {
                    _rows.RemoveAt(i);
                    break;
                }
            }

            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        public int RemoveSelectedRows(bool reload = true)
        {
            var selection = GetSelection();
            if (selection == null || selection.Count == 0)
            {
                return 0;
            }

            _undoHandler?.Record("Remove Selected");

            BuildIdLookup();

            var indicesToRemove = new List<int>();
            foreach (var id in selection)
            {
                if (_idLookup.TryGetValue(id, out var index))
                {
                    indicesToRemove.Add(index);
                }
            }

            if (indicesToRemove.Count == 0)
            {
                return 0;
            }

            indicesToRemove.Sort();

            var removedCount = 0;
            for (var i = indicesToRemove.Count - 1; i >= 0; i--)
            {
                _rows.RemoveAt(indicesToRemove[i]);
                removedCount++;
            }

            if (reload && removedCount > 0)
            {
                SetSelection(new List<int>());
                Reload();
            }

            if (removedCount > 0)
            {
                _undoHandler?.CaptureSnapshot();
            }

            return removedCount;
        }

        public void ClearRows(bool reload = true)
        {
            var hadRows = _rows.Count > 0;
            if (hadRows)
            {
                _undoHandler?.Record("Clear");
            }

            _rows.Clear();
            if (reload)
            {
                Reload();
            }

            if (hadRows)
            {
                _undoHandler?.CaptureSnapshot();
            }
        }

        public void SetSearchFilter(Func<TRowData, string, bool> filter)
        {
            _searchFilter = filter;
        }

        public void SetSearchTextProvider(Func<TRowData, string> provider)
        {
            _searchTextProvider = provider;
        }

        public void DrawExpand()
        {
            var rect = EditorGUILayout.GetControlRect(
                false,
                GUILayout.ExpandWidth(true),
                GUILayout.ExpandHeight(true));
            OnGUI(rect);
        }

        public void SetRows(List<TRowData> rows, bool reload = true)
        {
            _rows.Clear();
            if (rows != null)
            {
                foreach (var row in rows)
                {
                    _rows.Add(new RowEntry(row, GenerateRowId()));
                }
            }

            if (reload)
            {
                Reload();
            }
        }

        public (int columnIndex, bool ascending) GetSortState()
        {
            var index = _multiColumnHeader.sortedColumnIndex;
            if (index < 0 || index >= _columns.Length)
            {
                return (-1, true);
            }

            return (index, _multiColumnHeader.IsSortedAscending(index));
        }

        public void SetSortState(int columnIndex, bool ascending)
        {
            _suppressSortingChanged = true;
            try
            {
                if (columnIndex < 0 || columnIndex >= _columns.Length)
                {
                    _multiColumnHeader.sortedColumnIndex = -1;
                    return;
                }

                _multiColumnHeader.SetSorting(columnIndex, ascending);
            }
            finally
            {
                _suppressSortingChanged = false;
            }
        }

        public int[] GetSelectionArray()
        {
            var selection = GetSelection();
            if (selection == null || selection.Count == 0)
            {
                return Array.Empty<int>();
            }

            var result = new int[selection.Count];
            for (var i = 0; i < selection.Count; i++)
            {
                result[i] = selection[i];
            }

            return result;
        }

        public void SetSelectionArray(int[] selection)
        {
            if (selection == null || selection.Length == 0)
            {
                SetSelection(new List<int>());
                return;
            }

            SetSelection(new List<int>(selection), TreeViewSelectionOptions.None);
        }

        public void SetRows(List<TRowData> rows, List<int> rowIds, bool reload = true)
        {
            _rows.Clear();
            if (rows != null)
            {
                if (rowIds != null && rowIds.Count == rows.Count)
                {
                    var maxId = _nextRowId;
                    for (var i = 0; i < rows.Count; i++)
                    {
                        var id = rowIds[i];
                        _rows.Add(new RowEntry(rows[i], id));
                        if (id > maxId)
                        {
                            maxId = id;
                        }
                    }

                    _nextRowId = maxId;
                }
                else
                {
                    if (rowIds is { Count: > 0 })
                    {
                        Debug.LogWarning("Row id count does not match row count. Generating new ids.");
                    }

                    foreach (var row in rows)
                    {
                        _rows.Add(new RowEntry(row, GenerateRowId()));
                    }
                }
            }

            if (reload)
            {
                Reload();
            }
        }

        public int[] GetRowIdArray()
        {
            var result = new int[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Id;
            }

            return result;
        }

        protected override TreeViewItem<int> BuildRoot()
        {
            var root = new TreeViewItem<int>(0, -1, "root");

            BuildIdLookup();

            var items = new List<TreeViewItem<int>>(_rows.Count);
            for (var i = 0; i < _rows.Count; i++)
            {
                var rowId = _rows[i].Id;
                if (!_idLookup.TryGetValue(rowId, out var primaryIndex) || primaryIndex != i)
                {
                    continue;
                }

                var row = _rows[i].Data;
                var searchText = GetSearchText(row);
                if (!string.IsNullOrEmpty(searchString))
                {
                    if (_searchFilter != null)
                    {
                        if (!_searchFilter(row, searchString))
                        {
                            continue;
                        }
                    }
                    else if (!searchText.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                items.Add(new RowItem(row, searchText) { id = rowId, depth = 0 });
            }

            SetupParentsAndChildrenFromDepths(root, items);
            return root;
        }

        protected override void RowGUI(RowGUIArgs args)
        {
            if (args.item is RowItem item)
            {
                for (var i = 0; i < args.GetNumVisibleColumns(); i++)
                {
                    var rect = args.GetCellRect(i);
                    var columnIndex = args.GetColumn(i);
                    var column = _columns[columnIndex];
                    column.DrawCell(rect, item.Data);
                }
            }
            else
            {
                base.RowGUI(args);
            }
        }

        protected override void ContextClickedItem(int id)
        {
            if (!TryGetRowIndex(id, out _))
            {
                return;
            }

            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Duplicate"), false, () => DuplicateRow(id));
            menu.AddItem(new GUIContent("Delete"), false, () => DeleteRow(id));
            menu.ShowAsContext();
        }

        private void DuplicateRow(int id)
        {
            if (!TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Duplicate");
            var original = _rows[index].Data;
            var json = JsonUtility.ToJson(original);
            var copy = JsonUtility.FromJson<TRowData>(json);
            _rows.Insert(index + 1, new RowEntry(copy, GenerateRowId()));
            Reload();
            _undoHandler?.CaptureSnapshot();
        }

        private void DeleteRow(int id)
        {
            if (!TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Delete");
            _rows.RemoveAt(index);
            Reload();
            _undoHandler?.CaptureSnapshot();
        }

        private void OnSortingChanged(MultiColumnHeader header)
        {
            if (_suppressSortingChanged)
            {
                return;
            }

            _undoHandler?.Record("Sort");
            var sortedColumnIndex = header.sortedColumnIndex;
            if (sortedColumnIndex < 0 || sortedColumnIndex >= _columns.Length)
            {
                return;
            }

            var column = _columns[sortedColumnIndex];
            var ascending = header.IsSortedAscending(sortedColumnIndex);

            _rows.Sort((a, b) =>
            {
                var result = column.Compare(a.Data, b.Data);
                return ascending ? result : -result;
            });

            Reload();
            _undoHandler?.CaptureSnapshot();
        }

        private int GenerateRowId()
        {
            return ++_nextRowId;
        }

        private bool TryGetRowIndex(int id, out int index)
        {
            BuildIdLookup();
            return _idLookup.TryGetValue(id, out index);
        }

        private void BuildIdLookup()
        {
            _idLookup.Clear();

            for (var i = 0; i < _rows.Count; i++)
            {
                var id = _rows[i].Id;
                if (_idLookup.TryAdd(id, i))
                {
                    continue;
                }

                Debug.LogError($"Duplicate row id detected: {id}");
            }
        }

        private string GetSearchText(TRowData row)
        {
            if (_searchTextProvider != null)
            {
                return _searchTextProvider(row) ?? string.Empty;
            }

            return row?.ToString() ?? string.Empty;
        }

        private sealed class RowItem : TreeViewItem<int>
        {
            public TRowData Data { get; }

            public RowItem(TRowData data, string displayName)
            {
                Data = data;
                this.displayName = displayName ?? string.Empty;
            }
        }

        private struct RowEntry
        {
            public readonly TRowData Data;
            public readonly int Id;

            public RowEntry(TRowData data, int id)
            {
                Data = data;
                Id = id;
            }
        }
    }
}
