using System;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetView<TRowData> : ISheetRemoveRowHandler
    {
        private const float ButtonWidth = 120.0f;
        private const int DefaultUndoHistory = 64;

        public SheetTreeView<TRowData> TreeView { get; private set; }

        private readonly ISheetRowDataFactory<TRowData> _rowDataFactory;
        private readonly ISheetColumnFactory _columnFactory;
        private readonly SheetViewState<TRowData> _sheetViewState;
        private string _searchString = "";
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;
        private ISheetUndoSerializer<TRowData> _undoSerializer;
        private SheetUndoBuffer _undoBuffer;
        private SheetUndoHandler<TRowData> _undoHandler;

        public DefaultSheetView(ISheetRowDataFactory<TRowData> rowDataFactory, string uniqueKey = null)
        {
            _rowDataFactory = rowDataFactory;
            var drawerFactory = new DefaultSheetCellEditorFactory();
            _columnFactory = new DefaultSheetColumnFactory(drawerFactory, this);

            var stateKey = uniqueKey ?? rowDataFactory.GetType().FullName;
            _sheetViewState = new SheetViewState<TRowData>(_columnFactory, stateKey);
        }

        public void SaveState()
        {
            _sheetViewState.Save();
        }

        public void LoadState()
        {
            _sheetViewState.Load();
            EnsureTreeView();
        }

        public void SetSearchFilter(Func<TRowData, string, bool> filter)
        {
            _searchFilter = filter;
            TreeView?.SetSearchFilter(filter);
        }

        public void SetSearchTextProvider(Func<TRowData, string> provider)
        {
            _searchTextProvider = provider;
            TreeView?.SetSearchTextProvider(provider);
        }

        public void SetUndoSerializer(ISheetUndoSerializer<TRowData> serializer)
        {
            _undoSerializer = serializer;
        }

        public void Draw()
        {
            if (TreeView == null)
            {
                return;
            }

            using (new GUILayout.VerticalScope("box"))
            {
                using (new GUILayout.HorizontalScope())
                {
                    GUILayout.Label("Search", GUILayout.Width(50));
                    var newSearch = EditorGUILayout.TextField(_searchString);
                    if (newSearch != _searchString)
                    {
                        _undoHandler?.Record("Search");
                        _searchString = newSearch;
                        TreeView.searchString = _searchString;
                        TreeView.Reload();
                        _undoHandler?.CaptureSnapshot();
                    }
                }

                TreeView.DrawExpand();

                using (new GUILayout.HorizontalScope())
                {
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                    {
                        TreeView.AddRow(_rowDataFactory.CreateDefault());
                    }

                    if (GUILayout.Button("Remove Selected", GUILayout.Width(ButtonWidth)))
                    {
                        TreeView.RemoveSelectedRows();
                    }

                    if (GUILayout.Button("Clear", GUILayout.Width(ButtonWidth)))
                    {
                        TreeView.ClearRows();
                    }
                }
            }
        }

        private void EnsureTreeView()
        {
            if (TreeView != null)
            {
                return;
            }

            _undoSerializer ??= new JsonSheetUndoSerializer<TRowData>();
            _undoBuffer ??= ScriptableObject.CreateInstance<SheetUndoBuffer>();
            _undoBuffer.hideFlags = HideFlags.HideAndDontSave;

            var undoHandler = new SheetUndoHandler<TRowData>(
                _undoBuffer,
                _undoSerializer,
                () => TreeView?.ToArray() ?? Array.Empty<TRowData>(),
                () => TreeView?.GetRowIdArray() ?? Array.Empty<int>(),
                (rows, rowIds) => TreeView?.SetRows(rows, rowIds, false),
                () => _searchString,
                SetSearchString,
                () => TreeView?.GetSortState() ?? (-1, true),
                (col, asc) => TreeView?.SetSortState(col, asc),
                () => TreeView?.GetSelectionArray() ?? Array.Empty<int>(),
                selection => TreeView?.SetSelectionArray(selection),
                () => TreeView?.Reload(),
                DefaultUndoHistory);

            if (_columnFactory is DefaultSheetColumnFactory defaultFactory)
            {
                defaultFactory.SetUndoHandler(undoHandler);
            }

            _undoHandler = undoHandler;

            TreeView = new SheetTreeView<TRowData>(
                _sheetViewState.TreeViewState,
                _sheetViewState.ColumnHeaderState,
                _columnFactory,
                _undoHandler);
            if (_searchFilter != null)
            {
                TreeView.SetSearchFilter(_searchFilter);
            }

            if (_searchTextProvider != null)
            {
                TreeView.SetSearchTextProvider(_searchTextProvider);
            }

            _undoHandler.CaptureSnapshot();
        }

        void ISheetRemoveRowHandler.OnRemove(object removeRowData)
        {
            if (removeRowData is TRowData rowData)
            {
                TreeView?.RemoveRow(rowData);
            }
        }

        private void SetSearchString(string value)
        {
            _searchString = value ?? string.Empty;
            if (TreeView != null)
            {
                TreeView.searchString = _searchString;
            }
        }
    }
}
