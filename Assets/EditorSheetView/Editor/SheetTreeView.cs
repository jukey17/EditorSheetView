using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetTreeView<TRowData> : TreeView<int>
    {
        public IReadOnlyList<TRowData> Rows => _rowList;

        public TRowData[] ToArray() => _rowList.ToArray();

        private readonly List<TRowData> _rowList = new();
        private readonly ISheetColumn[] _columns;
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;

        public SheetTreeView(TreeViewState<int> treeViewState, MultiColumnHeaderState multiColumnHeaderState,
            ISheetColumnFactory columnFactory)
            : base(treeViewState, new MultiColumnHeader(multiColumnHeaderState))
        {
            _columns = columnFactory.CreateTreeViewColumns<TRowData>();

            multiColumnHeader.sortingChanged += OnSortingChanged;

            Reload();
        }

        public void AddRow(TRowData row, bool reload = true)
        {
            _rowList.Add(row);
            if (reload)
            {
                Reload();
            }
        }

        public void AddRangeRows(IEnumerable<TRowData> rows, bool reload = true)
        {
            _rowList.AddRange(rows);
            if (reload)
            {
                Reload();
            }
        }

        public void RemoveRow(TRowData row, bool reload = true)
        {
            _rowList.Remove(row);
            if (reload)
            {
                Reload();
            }
        }

        public int RemoveSelectedRows(bool reload = true)
        {
            var selection = GetSelection();
            if (selection == null || selection.Count == 0)
            {
                return 0;
            }

            var removedCount = 0;
            var rowsToRemove = new List<TRowData>();
            foreach (var id in selection)
            {
                if (id >= 0 && id < _rowList.Count)
                {
                    rowsToRemove.Add(_rowList[id]);
                }
            }

            foreach (var row in rowsToRemove)
            {
                if (_rowList.Remove(row))
                {
                    removedCount++;
                }
            }

            if (reload && removedCount > 0)
            {
                SetSelection(new List<int>());
                Reload();
            }

            return removedCount;
        }

        public void ClearRows(bool reload = true)
        {
            _rowList.Clear();
            if (reload)
            {
                Reload();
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

        protected override TreeViewItem<int> BuildRoot()
        {
            var root = new TreeViewItem<int>(0, -1, "root");

            var items = new List<TreeViewItem<int>>(_rowList.Count);
            for (var i = 0; i < _rowList.Count; i++)
            {
                var row = _rowList[i];
                if (!string.IsNullOrEmpty(searchString))
                {
                    if (_searchFilter != null)
                    {
                        if (!_searchFilter(row, searchString))
                        {
                            continue;
                        }
                    }
                    else
                    {
                        var searchText = GetSearchText(row);
                        if (!searchText.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                    }
                }

                items.Add(new RowItem(row, GetSearchText(row)) { id = i, depth = 0 });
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
            if (id < 0 || id >= _rowList.Count)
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
            if (id < 0 || id >= _rowList.Count)
            {
                return;
            }

            var original = _rowList[id];
            var json = JsonUtility.ToJson(original);
            var copy = JsonUtility.FromJson<TRowData>(json);
            _rowList.Insert(id + 1, copy);
            Reload();
        }

        private void DeleteRow(int id)
        {
            if (id < 0 || id >= _rowList.Count)
            {
                return;
            }

            _rowList.RemoveAt(id);
            Reload();
        }

        private void OnSortingChanged(MultiColumnHeader header)
        {
            var sortedColumnIndex = header.sortedColumnIndex;
            if (sortedColumnIndex < 0 || sortedColumnIndex >= _columns.Length)
            {
                return;
            }

            var column = _columns[sortedColumnIndex];
            var ascending = header.IsSortedAscending(sortedColumnIndex);

            _rowList.Sort((a, b) =>
            {
                var result = column.Compare(a, b);
                return ascending ? result : -result;
            });

            Reload();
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
    }
}
