using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 既定構成のシートビューを提供するクラスです。
    /// </summary>
    public sealed class DefaultSheetView<TRowData> : ISheetRemoveRowHandler, IDisposable
    {
        private const float ButtonWidth = 120.0f;
        private const int DefaultUndoHistory = 64;

        private SheetTreeView<TRowData> _treeView;
        private readonly ISheetRowDataFactory<TRowData> _rowDataFactory;
        private readonly ISheetColumnFactory _columnFactory;
        private readonly SheetViewState<TRowData> _sheetViewState;
        private readonly ISheetRowDataCloner<TRowData> _rowDataCloner;
        private readonly ILogger _logger;
        private string _searchString = "";
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;
        private ISheetUndoSerializer<TRowData> _undoSerializer;
        private SheetUndoBuffer _undoBuffer;
        private SheetUndoHandler<TRowData> _undoHandler;

        /// <summary>
        /// 既定構成のシートビューを初期化します。
        /// </summary>
        /// <param name="rowDataFactory">行データ生成ファクトリです。</param>
        /// <param name="rowDataCloner">行の複製処理です。</param>
        /// <param name="undoSerializer">Undo用シリアライザです。</param>
        /// <param name="uniqueKey">状態保存に使う一意キーです。</param>
        /// <param name="logger">ログ出力先です。指定しない場合は <see cref="Debug.unityLogger"/> を使用します。</param>
        public DefaultSheetView(
            ISheetRowDataFactory<TRowData> rowDataFactory,
            ISheetRowDataCloner<TRowData> rowDataCloner = null,
            ISheetUndoSerializer<TRowData> undoSerializer = null,
            string uniqueKey = null,
            ILogger logger = null)
        {
            _rowDataFactory = rowDataFactory;
            _rowDataCloner = rowDataCloner ?? new JsonSheetRowDataCloner<TRowData>();
            _logger = logger ?? Debug.unityLogger;
            var drawerFactory = new DefaultSheetCellEditorFactory();
            _columnFactory = new DefaultSheetColumnFactory(drawerFactory, this);
            _undoSerializer = undoSerializer;

            var stateKey = uniqueKey ?? rowDataFactory.GetType().FullName;
            _sheetViewState = new SheetViewState<TRowData>(_columnFactory, stateKey);
        }

        /// <summary>
        /// 表示状態を保存します。
        /// </summary>
        public void SaveState()
        {
            _sheetViewState.Save();
        }

        /// <summary>
        /// 表示状態を読み込み、ビューを更新します。
        /// </summary>
        public void LoadState()
        {
            _sheetViewState.Load();
            EnsureTreeView();
            _treeView.MarkViewStateDirty();
        }

        /// <summary>
        /// 現在の行数を取得します。
        /// </summary>
        public int RowCount
        {
            get
            {
                EnsureTreeView();
                return _treeView.RowCount;
            }
        }

        /// <summary>
        /// 行データを配列化して取得します。
        /// </summary>
        /// <returns>行データ配列を返却します。</returns>
        public TRowData[] ToArray()
        {
            EnsureTreeView();
            return _treeView.ToArray();
        }

        /// <summary>
        /// 行データを複数件追加します。
        /// </summary>
        /// <param name="rows">追加する行データ列挙です。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
        public void AddRangeRows(IEnumerable<TRowData> rows, bool reload = true)
        {
            EnsureTreeView();
            _treeView.AddRangeRows(rows, reload);
        }

        /// <summary>
        /// すべての行を削除します。
        /// </summary>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
        public void ClearRows(bool reload = true)
        {
            EnsureTreeView();
            _treeView.ClearRows(reload);
        }

        private void DisposeUndoResources()
        {
            if (_treeView != null)
            {
                _treeView.VisibleColumnsChanged -= OnVisibleColumnsChanged;
                _treeView = null;
            }

            if (_undoBuffer != null)
            {
                UnityEngine.Object.DestroyImmediate(_undoBuffer);
                _undoBuffer = null;
            }

            if (_undoHandler != null)
            {
                _undoHandler.Dispose();
                _undoHandler = null;
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            DisposeUndoResources();
        }

        /// <summary>
        /// 検索フィルタを設定します。
        /// </summary>
        /// <param name="filter">検索フィルタです。</param>
        public void SetSearchFilter(Func<TRowData, string, bool> filter)
        {
            _searchFilter = filter;
            _treeView?.SetSearchFilter(filter);
        }

        /// <summary>
        /// 検索対象文字列の生成処理を設定します。
        /// </summary>
        /// <param name="provider">検索文字列生成処理です。</param>
        public void SetSearchTextProvider(Func<TRowData, string> provider)
        {
            _searchTextProvider = provider;
            _treeView?.SetSearchTextProvider(provider);
        }

        /// <summary>
        /// シートビューを描画します。
        /// </summary>
        public void Draw()
        {
            if (_treeView == null)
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
                        _treeView.searchString = _searchString;
                        _treeView.Reload();
                        _undoHandler?.CaptureSnapshot();
                    }
                }

                _treeView.DrawExpand();

                using (new GUILayout.HorizontalScope())
                {
                    var selectionCount = _treeView.GetSelectionArray().Length;
                    var removeLabel = $"Remove Selected ({selectionCount})";
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                    {
                        _treeView.AddRow(_rowDataFactory.CreateDefault());
                    }

                    using (new EditorGUI.DisabledScope(selectionCount == 0))
                    {
                        if (GUILayout.Button(removeLabel, GUILayout.MinWidth(ButtonWidth)))
                        {
                            _treeView.RemoveSelectedRows();
                        }
                    }

                    if (GUILayout.Button("Clear", GUILayout.Width(ButtonWidth)))
                    {
                        _treeView.ClearRows();
                    }
                }
            }
        }

        private void EnsureTreeView()
        {
            if (_treeView != null)
            {
                return;
            }

            _undoSerializer ??= new JsonSheetUndoSerializer<TRowData>();
            _undoBuffer ??= ScriptableObject.CreateInstance<SheetUndoBuffer>();
            // NOTE: 一時バッファとして保持し、アセット化しません。
            _undoBuffer.hideFlags = HideFlags.HideAndDontSave;

            var undoContext = new DefaultSheetUndoContext(this);
            var undoHandler = new SheetUndoHandler<TRowData>(
                _undoBuffer,
                _undoSerializer,
                undoContext,
                DefaultUndoHistory);

            if (_columnFactory is DefaultSheetColumnFactory defaultFactory)
            {
                defaultFactory.SetUndoHandler(undoHandler);
            }

            _undoHandler = undoHandler;

            _treeView = new SheetTreeView<TRowData>(
                _sheetViewState.TreeViewState,
                _sheetViewState.ColumnHeaderState,
                _columnFactory,
                _undoHandler,
                _rowDataCloner,
                _logger);
            _treeView.VisibleColumnsChanged += OnVisibleColumnsChanged;
            if (_searchFilter != null)
            {
                _treeView.SetSearchFilter(_searchFilter);
            }

            if (_searchTextProvider != null)
            {
                _treeView.SetSearchTextProvider(_searchTextProvider);
            }

            _undoHandler.CaptureSnapshot();
        }

        void ISheetRemoveRowHandler.OnRemove(object removeRowData)
        {
            if (removeRowData is TRowData rowData)
            {
                _treeView?.RemoveRow(rowData);
            }
        }

        private void SetSearchString(string value)
        {
            _searchString = value ?? string.Empty;
            if (_treeView != null)
            {
                _treeView.searchString = _searchString;
            }
        }

        private void OnVisibleColumnsChanged()
        {
            SaveState();
        }

        private sealed class DefaultSheetUndoContext : ISheetUndoContext<TRowData>
        {
            private readonly DefaultSheetView<TRowData> _owner;

            public DefaultSheetUndoContext(DefaultSheetView<TRowData> owner)
            {
                _owner = owner;
            }

            public SheetUndoState<TRowData> CaptureState()
            {
                var treeView = _owner._treeView;
                // NOTE: TreeViewが未生成の場合も想定して空配列を用意します。
                var rows = treeView?.ToArray() ?? Array.Empty<TRowData>();
                var rowIds = treeView?.GetRowIdArray() ?? Array.Empty<int>();
                var sort = treeView?.GetSortState() ?? (-1, true);
                var selection = treeView?.GetSelectionArray() ?? Array.Empty<int>();

                return new SheetUndoState<TRowData>(
                    new List<TRowData>(rows),
                    rowIds,
                    _owner._searchString,
                    sort.columnIndex,
                    sort.ascending,
                    selection);
            }

            public void ApplyState(SheetUndoState<TRowData> state)
            {
                if (state == null)
                {
                    return;
                }

                var treeView = _owner._treeView;
                if (treeView == null)
                {
                    return;
                }

                var rowIdList = state.RowIds.Length > 0 ? new List<int>(state.RowIds) : null;
                treeView.SetRows(state.Rows, rowIdList, false);
                _owner.SetSearchString(state.SearchString);
                treeView.SetSortState(state.SortedColumnIndex, state.SortAscending);
                treeView.Reload();
                // NOTE: 再描画後に選択を復元します。
                treeView.SetSelectionArray(state.Selection);
            }
        }
    }
}


