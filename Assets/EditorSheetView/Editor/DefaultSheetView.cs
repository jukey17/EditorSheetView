using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetView<TRowData> : ISheetViewRemoveHandler
    {
        private const float ButtonWidth = 100.0f;

        public SheetTreeView<TRowData> TreeView { get; private set; }

        private readonly IRowDataFactory<TRowData> _rowDataFactory;
        private readonly ISheetViewColumnFactory _columnFactory;
        private readonly SheetViewState<TRowData> _sheetViewState;

        public DefaultSheetView(IRowDataFactory<TRowData> rowDataFactory)
        {
            _rowDataFactory = rowDataFactory;
            var drawerFactory = new DefaultColumnDrawerFactory();
            _columnFactory = new DefaultSheetViewColumnFactory(drawerFactory, this);
            _sheetViewState = new SheetViewState<TRowData>(_columnFactory);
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

        public void Draw()
        {
            if (TreeView == null)
            {
                return;
            }

            using (new GUILayout.VerticalScope("box"))
            {
                TreeView.DrawExpand();

                using (new GUILayout.HorizontalScope())
                {
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                    {
                        TreeView.AddRow(_rowDataFactory.CreateDefault());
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
        }

        void ISheetViewRemoveHandler.OnRemove(object rowData)
        {
            TreeView?.RemoveRow((TRowData)rowData);
        }
    }
}
