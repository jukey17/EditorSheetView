using System;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetView<TRowData> : ISheetRemoveRowHandler
    {
        private const float ButtonWidth = 120.0f;

        public SheetTreeView<TRowData> TreeView { get; private set; }

        private readonly ISheetRowDataFactory<TRowData> _rowDataFactory;
        private readonly ISheetColumnFactory _columnFactory;
        private readonly SheetViewState<TRowData> _sheetViewState;
        private string _searchString = "";
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;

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
                        _searchString = newSearch;
                        TreeView.searchString = _searchString;
                        TreeView.Reload();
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

            TreeView = new SheetTreeView<TRowData>(_sheetViewState.TreeViewState, _sheetViewState.ColumnHeaderState,
                _columnFactory);
            if (_searchFilter != null)
            {
                TreeView.SetSearchFilter(_searchFilter);
            }

            if (_searchTextProvider != null)
            {
                TreeView.SetSearchTextProvider(_searchTextProvider);
            }
        }

        void ISheetRemoveRowHandler.OnRemove(object removeRowData)
        {
            if (removeRowData is TRowData rowData)
            {
                TreeView?.RemoveRow(rowData);
            }
        }
    }
}
