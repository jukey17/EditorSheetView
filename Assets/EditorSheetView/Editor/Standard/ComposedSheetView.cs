using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Standard
{
    /// <summary>
    /// 標準構成のシートビューを提供するクラスです。
    /// </summary>
    public sealed class ComposedSheetView<TRowData> : ISheetRemoveRowHandler, IDisposable
    {
        private const float ButtonWidth = 120.0f;
        private const int UndoHistory = 64;

        private SheetTreeView<TRowData> _treeView;
        private readonly ISheetRowDataFactory<TRowData> _rowDataFactory;
        private readonly ISheetColumnFactory _columnFactory;
        private readonly SheetViewState<TRowData> _sheetViewState;
        private readonly ISheetRowDataCloner<TRowData> _rowDataCloner;
        private readonly ISheetUndoSerializer<TRowData> _undoSerializer;
        private readonly ILogger _logger;
        private string _searchString = "";
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;
        private SheetUndoBuffer _undoBuffer;
        private SheetUndoHandler<TRowData> _undoHandler;
        private bool _isEnabled = true;
        private bool _isDisposed;

        /// <summary>
        /// 標準構成のシートビューを初期化します。
        /// </summary>
        /// <param name="rowDataFactory">行データ生成ファクトリです。</param>
        /// <param name="rowDataCloner">行の複製処理です。未指定の場合は <see cref="JsonSheetRowDataCloner{TRowData}"/> を利用します。</param>
        /// <param name="undoSerializer">Undo用シリアライザです。未指定の場合は <see cref="JsonSheetUndoSerializer{TRowData}"/> を利用します。</param>
        /// <param name="viewStateStorage">表示状態の保存先です。未指定の場合は <see cref="EditorPrefsSheetViewStateStorage"/> を利用します。</param>
        /// <param name="uniqueKey">状態保存に使う一意キーです。</param>
        /// <param name="logger">ログ出力先です。指定しない場合は <see cref="Debug.unityLogger"/> を使用します。</param>
        public ComposedSheetView(ISheetRowDataFactory<TRowData> rowDataFactory,
            ISheetRowDataCloner<TRowData> rowDataCloner = null,
            ISheetUndoSerializer<TRowData> undoSerializer = null,
            ISheetViewStateStorage viewStateStorage = null,
            string uniqueKey = null,
            ILogger logger = null)
        {
            _rowDataFactory = rowDataFactory ?? throw new ArgumentNullException(nameof(rowDataFactory));
            _rowDataCloner = rowDataCloner ?? new JsonSheetRowDataCloner<TRowData>();
            _undoSerializer = undoSerializer ?? new JsonSheetUndoSerializer<TRowData>();
            _logger = logger ?? Debug.unityLogger;
            var drawerFactory = new SheetCellEditorFactory();
            _columnFactory = new SheetColumnFactory(drawerFactory, this);

            var stateKey = uniqueKey ?? rowDataFactory.GetType().FullName;
            _sheetViewState = new SheetViewState<TRowData>(_columnFactory, viewStateStorage, stateKey);
        }

        /// <summary>
        /// 表示状態を保存します。
        /// </summary>
        public void SaveState()
        {
            ThrowIfDisposed();
            _sheetViewState.Save();
        }

        /// <summary>
        /// 表示状態を読み込み、ビューを更新します。
        /// </summary>
        public void LoadState()
        {
            ThrowIfDisposed();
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
                ThrowIfDisposed();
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
            ThrowIfDisposed();
            EnsureTreeView();
            return _treeView.ToArray();
        }

        /// <summary>
        /// 行データを複数件追加します。
        /// </summary>
        /// <param name="rowDataCollection">追加する行データ列挙です。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
        public void AddRangeRowData(IEnumerable<TRowData> rowDataCollection, bool reload = true)
        {
            ThrowIfDisposed();
            EnsureTreeView();
            _treeView.AddRangeRowData(rowDataCollection, reload);
        }

        /// <summary>
        /// すべての行を削除します。
        /// </summary>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
        public void ClearRows(bool reload = true)
        {
            ThrowIfDisposed();
            EnsureTreeView();
            _treeView.ClearRows(reload);
        }

        /// <summary>
        /// 表示有効状態へ遷移させます。
        /// </summary>
        public void Enable()
        {
            ThrowIfDisposed();
            _isEnabled = true;
        }

        /// <summary>
        /// 表示無効状態へ遷移させます。
        /// </summary>
        public void Disable()
        {
            ThrowIfDisposed();
            _isEnabled = false;
        }

        private void DisposeUndoResources()
        {
            if (_treeView != null)
            {
                _treeView.VisibleColumnsChanged -= OnVisibleColumnsChanged;
                _treeView = null;
            }

            if (_undoHandler != null)
            {
                _undoHandler.Dispose();
                _undoHandler = null;
            }

            if (_undoBuffer != null)
            {
                UnityEngine.Object.DestroyImmediate(_undoBuffer);
                _undoBuffer = null;
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _isEnabled = false;
            DisposeUndoResources();
        }

        /// <summary>
        /// 検索フィルタを設定します。
        /// </summary>
        /// <param name="filter">検索フィルタです。</param>
        public void SetSearchFilter(Func<TRowData, string, bool> filter)
        {
            ThrowIfDisposed();
            _searchFilter = filter;
            _treeView?.SetSearchFilter(filter);
        }

        /// <summary>
        /// 検索対象文字列の生成処理を設定します。
        /// </summary>
        /// <param name="provider">検索文字列生成処理です。</param>
        public void SetSearchTextProvider(Func<TRowData, string> provider)
        {
            ThrowIfDisposed();
            _searchTextProvider = provider;
            _treeView?.SetSearchTextProvider(provider);
        }

        /// <summary>
        /// シートビューを描画します。
        /// </summary>
        public void Draw()
        {
            ThrowIfDisposed();

            if (_treeView == null)
            {
                EnsureTreeView();
            }

            using (new GUILayout.VerticalScope("box"))
            {
                using (new GUILayout.HorizontalScope())
                {
                    using (var changeCheckScope = new EditorGUI.ChangeCheckScope())
                    {
                        var newSearch = EditorGUILayout.TextField("Search", _searchString);
                        if (changeCheckScope.changed)
                        {
                            _undoHandler?.Record("Search");
                            _searchString = newSearch;
                            _treeView.searchString = _searchString;
                            _treeView.Reload();
                            _undoHandler?.CaptureSnapshot();
                        }
                    }
                }

                using (new EditorGUI.DisabledScope(!_isEnabled))
                {
                    _treeView.DrawExpand();

                    using (new GUILayout.HorizontalScope())
                    {
                        var selectionCount = _treeView.GetSelectionArray().Length;
                        var removeLabel = $"Remove Selected ({selectionCount})";
                        GUILayout.FlexibleSpace();

                        if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                        {
                            _treeView.AddRowData(_rowDataFactory.CreateDefault());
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
        }

        private void EnsureTreeView()
        {
            ThrowIfDisposed();

            if (_treeView != null)
            {
                return;
            }

            _undoBuffer ??= ScriptableObject.CreateInstance<SheetUndoBuffer>();
            // NOTE: 一時バッファとして保持し、アセット化しません。
            _undoBuffer.hideFlags = HideFlags.HideAndDontSave;

            var undoContext = new UndoContext(this);
            var undoHandler = new SheetUndoHandler<TRowData>(
                _undoBuffer,
                _undoSerializer,
                undoContext,
                UndoHistory);

            if (_columnFactory is SheetColumnFactory factory)
            {
                factory.SetUndoHandler(undoHandler);
            }

            _undoHandler = undoHandler;

            _treeView = new SheetTreeView<TRowData>(
                _sheetViewState,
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

        void ISheetRemoveRowHandler.OnRemove(object rowData)
        {
            ThrowIfDisposed();

            if (rowData is TRowData typedRowData)
            {
                _treeView?.RemoveRowData(typedRowData);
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

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(ComposedSheetView<TRowData>));
            }
        }

        private sealed class UndoContext : ISheetUndoContext<TRowData>
        {
            private readonly ComposedSheetView<TRowData> _owner;

            public UndoContext(ComposedSheetView<TRowData> owner)
            {
                _owner = owner;
            }

            public SheetUndoState<TRowData> CaptureState()
            {
                var treeView = _owner._treeView;
                // NOTE: TreeViewが未生成の場合も想定して空配列を用意します。
                if (treeView == null)
                {
                    return new SheetUndoState<TRowData>(
                        new List<TRowData>(),
                        Array.Empty<int>(),
                        _owner._searchString,
                        -1,
                        true,
                        Array.Empty<int>());
                }

                var sort = treeView.GetSortState();
                return new SheetUndoState<TRowData>(
                    new List<TRowData>(treeView.ToArray()),
                    treeView.GetRowIdArray(),
                    _owner._searchString,
                    sort.columnIndex,
                    sort.ascending,
                    treeView.GetSelectionArray());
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
                treeView.SetRowDataList(state.RowDataList, rowIdList, false);
                _owner.SetSearchString(state.SearchString);
                treeView.SetSortState(state.SortedColumnIndex, state.SortAscending);
                treeView.Reload();
                // NOTE: 再描画後に選択を復元します。
                treeView.SetSelectionArray(state.Selection);
            }
        }
    }
}

