using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetTreeView<TRowData> : TreeView<int>
    {
        public TRowData[] Rows => _rowList.ToArray();

        private readonly List<TRowData> _rowList = new();
        private readonly ISheetViewColumn[] _columns;

        public SheetTreeView(TreeViewState<int> treeViewState, MultiColumnHeaderState multiColumnHeaderState,
            ISheetViewColumnFactory columnFactory)
            : base(treeViewState, new MultiColumnHeader(multiColumnHeaderState))
        {
            _columns = columnFactory.CreateTreeViewColumns<TRowData>();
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

        public void ClearRows(bool reload = true)
        {
            _rowList.Clear();
            if (reload)
            {
                Reload();
            }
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
            var items = _rowList.Select(data => new RowItem(data))
                .Cast<TreeViewItem<int>>()
                .ToList();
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
                    column.Draw(rect, item.Data);
                }
            }
            else
            {
                base.RowGUI(args);
            }
        }

        private sealed class RowItem : TreeViewItem<int>
        {
            public TRowData Data { get; }

            public RowItem(TRowData data)
            {
                Data = data;
            }
        }
    }
}
