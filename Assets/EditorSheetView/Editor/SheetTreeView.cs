using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行データを表形式で表示・編集するための <see cref="TreeView{T}"/> 実装です。
    /// </summary>
    /// <remarks>
    /// <see cref="ISheetColumn.DrawCell"/> で例外が発生した場合はセルにエラーアイコンを表示し、
    /// 初回のみログに記録します。
    /// </remarks>
    /// <example>
    /// <code>
    /// private sealed class ThrowingColumn : ISheetColumn
    /// {
    ///     public void DrawCell(Rect rect, object rowData)
    ///     {
    ///         throw new InvalidOperationException("fail");
    ///     }
    ///
    ///     public int Compare(object a, object b)
    ///     {
    ///         return 0;
    ///     }
    /// }
    /// </code>
    /// </example>
    public sealed partial class SheetTreeView<TRowData> : TreeView<int>
    {
        /// <summary>
        /// 現在の行データを配列化して取得します。
        /// </summary>
        /// <returns>行データ配列を返却します。</returns>
        public TRowData[] ToArray()
        {
            return _rowStore.ToArray();
        }

        /// <summary>
        /// 現在の行数を取得します。
        /// </summary>
        public int RowCount => _rowStore.RowCount;

        /// <summary>
        /// 列の表示状態が変更されたときに通知されます。
        /// </summary>
        /// <example>
        /// <code>
        /// treeView.VisibleColumnsChanged += () => sheetView.SaveState();
        /// </code>
        /// </example>
        public event Action VisibleColumnsChanged;

        /// <summary>
        /// 指定インデックスの行データを取得します。
        /// </summary>
        /// <param name="index">行インデックスです。</param>
        /// <returns>行データを返却します。</returns>
        public TRowData GetRowData(int index)
        {
            return _rowStore.GetRowData(index);
        }

        /// <summary>
        /// 選択中の行をクリップボードへJSON形式でコピーします。
        /// </summary>
        /// <returns>コピーした行数を返却します。</returns>
        public int CopySelectedRowsToClipboard()
        {
            var selection = GetSelection();
            return _rowContextMenuActions.CopyRows(selection);
        }

        /// <summary>
        /// クリップボードに貼り付け可能な行データがあるかどうかを取得します。
        /// </summary>
        /// <returns>貼り付け可能なデータがある場合は <see langword="true"/> を返却します。</returns>
        public bool CanPasteRowsFromClipboard()
        {
            return _rowContextMenuActions.CanPasteRowsFromClipboard();
        }

        /// <summary>
        /// クリップボード上の行データを貼り付けます。
        /// </summary>
        /// <returns>貼り付けた行数を返却します。</returns>
        public int PasteRowsFromClipboard()
        {
            var selection = GetSelection();
            if (selection is { Count: > 0 })
            {
                return _rowContextMenuActions.PasteRowsAfterSelection(selection);
            }

            return _rowContextMenuActions.PasteRowsAtEnd();
        }

        private readonly SheetRowStore<TRowData> _rowStore;
        private readonly ISheetColumn[] _columns;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly SheetCellDrawer _cellDrawer;
        private readonly SheetSortStateController<TRowData> _sortStateController;
        private readonly SheetRowContextMenuActions<TRowData> _rowContextMenuActions;
        private readonly SheetContextMenuController<TRowData> _contextMenuController;
        private readonly SheetCommandEventController _commandEventController;
        private readonly Dictionary<int, RowItem> _rowItemCache = new();
        // NOTE: BuildRootのたびにHashSetを生成しないように使い回し、再描画時の割り当てを抑制します。
        private readonly HashSet<int> _activeRowItemIds = new();
        // NOTE: Dictionaryを列挙しながら削除できないため退避先として使い回し、呼び出しごとのList生成を避けます。
        private readonly List<int> _rowItemIdsToRemove = new();
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;

        /// <summary>
        /// ツリービューを初期化します。
        /// </summary>
        /// <param name="treeViewState">表示状態です。</param>
        /// <param name="columnFactory">列生成ファクトリです。</param>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        /// <param name="rowDataCloner">行の複製処理です。</param>
        /// <param name="logger">ログ出力先です。指定しない場合は <see cref="Debug.unityLogger"/> を使用します。</param>
        public SheetTreeView(
            ISheetTreeViewState treeViewState,
            ISheetColumnFactory columnFactory,
            ISheetUndoHandler undoHandler,
            ISheetRowDataCloner<TRowData> rowDataCloner,
            ILogger logger = null)
            : base(
                RequireTreeViewState(treeViewState),
                new MultiColumnHeader(RequireColumnHeaderState(treeViewState)))
        {
            var effectiveColumnFactory = columnFactory ?? throw new ArgumentNullException(nameof(columnFactory));
            var effectiveRowDataCloner = rowDataCloner ?? throw new ArgumentNullException(nameof(rowDataCloner));

            _columns = effectiveColumnFactory.CreateTreeViewColumns<TRowData>();
            _undoHandler = undoHandler;
            _rowStore = new SheetRowStore<TRowData>(logger);
            _cellDrawer = new SheetCellDrawer(GetColumnName, logger);
            _sortStateController = new SheetSortStateController<TRowData>(
                new SheetSortStateActionsAdapter(this),
                multiColumnHeader,
                _columns,
                _rowStore,
                _undoHandler);
            _rowContextMenuActions = new SheetRowContextMenuActions<TRowData>(
                new SheetRowContextMenuActionsAdapter(this),
                _rowStore,
                effectiveRowDataCloner,
                _undoHandler);
            _contextMenuController = new SheetContextMenuController<TRowData>(
                new SheetContextMenuActionsAdapter(this),
                _rowStore,
                _rowContextMenuActions);
            _commandEventController = new SheetCommandEventController(new SheetCommandEventActionsAdapter(this));

            multiColumnHeader.sortingChanged += OnSortingChanged;
            multiColumnHeader.visibleColumnsChanged += OnVisibleColumnsChanged;

            Reload();
        }

        /// <summary>
        /// 行データを1件追加します。
        /// </summary>
        /// <param name="rowData">追加する行データです。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
        public void AddRowData(TRowData rowData, bool reload = true)
        {
            _undoHandler?.Record("Add Row");
            _rowStore.AddRowData(rowData);
            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        /// <summary>
        /// 行データを複数件追加します。
        /// </summary>
        /// <param name="rowDataCollection">追加する行データ列挙です。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
        public void AddRangeRowData(IEnumerable<TRowData> rowDataCollection, bool reload = true)
        {
            _undoHandler?.Record("Add Rows");
            _rowStore.AddRangeRowData(rowDataCollection);

            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        /// <summary>
        /// 指定行データを削除します。
        /// </summary>
        /// <param name="rowData">削除する行データです。</param>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
        public void RemoveRowData(TRowData rowData, bool reload = true)
        {
            _undoHandler?.Record("Remove Row");
            _rowStore.RemoveRowData(rowData);

            if (reload)
            {
                Reload();
            }

            _undoHandler?.CaptureSnapshot();
        }

        /// <summary>
        /// 選択中の行を削除して削除件数を返却します。
        /// </summary>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
        /// <returns>削除した行数を返却します。</returns>
        public int RemoveSelectedRows(bool reload = true)
        {
            var selection = GetSelection();
            if (selection == null || selection.Count == 0)
            {
                return 0;
            }

            _undoHandler?.Record("Remove Selected");
            var indicesToRemove = _rowStore.CollectIndicesByRowIds(selection);

            if (indicesToRemove.Count == 0)
            {
                return 0;
            }

            indicesToRemove.Sort();

            var removedCount = _rowStore.RemoveRowsByIndices(indicesToRemove);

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

        /// <summary>
        /// すべての行を削除します。
        /// </summary>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
        public void ClearRows(bool reload = true)
        {
            var hadRows = _rowStore.RowCount > 0;
            if (hadRows)
            {
                _undoHandler?.Record("Clear");
            }

            _rowStore.ClearRows();
            if (reload)
            {
                Reload();
            }

            if (hadRows)
            {
                _undoHandler?.CaptureSnapshot();
            }
        }

        /// <summary>
        /// 検索文字列に対する行フィルタを設定します。
        /// </summary>
        /// <param name="filter">行フィルタです。</param>
        public void SetSearchFilter(Func<TRowData, string, bool> filter)
        {
            _searchFilter = filter;
        }

        /// <summary>
        /// 行から検索対象文字列を生成するプロバイダを設定します。
        /// </summary>
        /// <param name="provider">検索文字列生成処理です。</param>
        public void SetSearchTextProvider(Func<TRowData, string> provider)
        {
            _searchTextProvider = provider;
        }

        /// <summary>
        /// 高さ拡張付きでビューを描画します。
        /// </summary>
        public void DrawExpand()
        {
            _sortStateController.ApplyViewStateIfDirty();
            var rect = EditorGUILayout.GetControlRect(
                false,
                GUILayout.ExpandWidth(true),
                GUILayout.ExpandHeight(true));
            OnGUI(rect);
            _commandEventController.Handle(Event.current);
        }

        /// <summary>
        /// 表示状態の更新を次回描画で反映するように通知します。
        /// </summary>
        public void MarkViewStateDirty()
        {
            _sortStateController.MarkViewStateDirty();
        }

        /// <summary>
        /// 行データを置き換えます。
        /// </summary>
        /// <param name="rowDataList">置き換える行データ一覧です。</param>
        /// <param name="reload">置き換え後に再読み込みするかどうかです。</param>
        public void SetRowDataList(List<TRowData> rowDataList, bool reload = true)
        {
            _rowStore.SetRowDataList(rowDataList);

            if (reload)
            {
                Reload();
            }
        }

        /// <summary>
        /// 現在のソート状態を取得します。
        /// </summary>
        /// <returns>列インデックスと昇順フラグを返却します。</returns>
        public (int columnIndex, bool ascending) GetSortState()
        {
            return _sortStateController.GetSortState();
        }

        /// <summary>
        /// ソート状態を設定します。
        /// </summary>
        /// <param name="columnIndex">対象列インデックスです。</param>
        /// <param name="ascending">昇順かどうかです。</param>
        public void SetSortState(int columnIndex, bool ascending)
        {
            _sortStateController.SetSortState(columnIndex, ascending);
        }

        /// <summary>
        /// 選択中の行IDを配列で取得します。
        /// </summary>
        /// <returns>行ID配列を返却します。</returns>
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

        /// <summary>
        /// 選択中の行IDを配列で設定します。
        /// </summary>
        /// <param name="selection">選択する行ID配列です。</param>
        public void SetSelectionArray(int[] selection)
        {
            if (selection == null || selection.Length == 0)
            {
                SetSelection(new List<int>());
                return;
            }

            SetSelection(new List<int>(selection), TreeViewSelectionOptions.None);
        }

        /// <summary>
        /// 行データと行IDを指定して置き換えます。
        /// </summary>
        /// <param name="rowDataList">置き換える行データ一覧です。</param>
        /// <param name="rowIds">行ID一覧です。</param>
        /// <param name="reload">置き換え後に再読み込みするかどうかです。</param>
        public void SetRowDataList(List<TRowData> rowDataList, List<int> rowIds, bool reload = true)
        {
            _rowStore.SetRowDataList(rowDataList, rowIds);

            if (reload)
            {
                Reload();
            }
        }

        /// <summary>
        /// 現在の行IDを配列で取得します。
        /// </summary>
        /// <returns>行ID配列を返却します。</returns>
        public int[] GetRowIdArray()
        {
            return _rowStore.GetRowIdArray();
        }

        protected override bool CanMultiSelect(TreeViewItem<int> item)
        {
            // NOTE: 複数選択の利用を明示するため常に許可します。
            return true;
        }

        protected override TreeViewItem<int> BuildRoot()
        {
            var root = new TreeViewItem<int>(0, -1, "root");

            // NOTE: 行IDからインデックスを引けるように辞書を更新します。
            _rowStore.BuildIdLookup();
            _activeRowItemIds.Clear();

            var rowEntries = _rowStore.Entries;
            var items = new List<TreeViewItem<int>>(rowEntries.Count);
            for (var i = 0; i < rowEntries.Count; i++)
            {
                var rowId = rowEntries[i].Id;
                if (!_rowStore.TryGetPrimaryIndex(rowId, out var primaryIndex) || primaryIndex != i)
                {
                    // NOTE: 重複IDの2件目以降は表示対象外とします。
                    continue;
                }

                _activeRowItemIds.Add(rowId);
                var rowData = rowEntries[i].Data;
                var searchText = GetSearchText(rowData);
                if (!string.IsNullOrEmpty(searchString))
                {
                    if (_searchFilter != null)
                    {
                        // NOTE: 既定検索より優先するフィルタを適用します。
                        if (!_searchFilter(rowData, searchString))
                        {
                            continue;
                        }
                    }
                    else if (!searchText.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                if (!_rowItemCache.TryGetValue(rowId, out var item))
                {
                    item = new RowItem(rowData, searchText);
                    _rowItemCache[rowId] = item;
                }
                else
                {
                    item.Update(rowData, searchText);
                }

                item.id = rowId;
                item.depth = 0;
                items.Add(item);
            }

            CleanupUnusedRowItems();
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
                    _cellDrawer.DrawCellWithGuard(rect, item.id, columnIndex, column, item.Data);
                }
            }
            else
            {
                base.RowGUI(args);
            }
        }

        protected override void ContextClickedItem(int id)
        {
            _contextMenuController.ShowForRow(id);
        }

        private void SetSelectionFromContextAction(IList<int> selection)
        {
            if (selection == null || selection.Count == 0)
            {
                SetSelection(new List<int>());
                return;
            }

            SetSelection(new List<int>(selection), TreeViewSelectionOptions.None);
        }

        private void OnSortingChanged(MultiColumnHeader header)
        {
            _sortStateController.OnSortingChanged(header);
        }

        private void OnVisibleColumnsChanged(MultiColumnHeader header)
        {
            Reload();
            VisibleColumnsChanged?.Invoke();
        }

        private string GetSearchText(TRowData rowData)
        {
            if (_searchTextProvider != null)
            {
                return _searchTextProvider(rowData) ?? string.Empty;
            }

            return rowData?.ToString() ?? string.Empty;
        }

        private string GetColumnName(int columnIndex)
        {
            var columnHeaderState = multiColumnHeader.state;
            if (columnHeaderState?.columns == null || columnIndex < 0 ||
                columnIndex >= columnHeaderState.columns.Length)
            {
                return $"Column {columnIndex}";
            }

            var content = columnHeaderState.columns[columnIndex]?.headerContent;
            if (content == null || string.IsNullOrEmpty(content.text))
            {
                return $"Column {columnIndex}";
            }

            return content.text;
        }

        private void CleanupUnusedRowItems()
        {
            _rowItemIdsToRemove.Clear();
            foreach (var rowItemPair in _rowItemCache)
            {
                if (_activeRowItemIds.Contains(rowItemPair.Key))
                {
                    continue;
                }

                _rowItemIdsToRemove.Add(rowItemPair.Key);
            }

            for (var i = 0; i < _rowItemIdsToRemove.Count; i++)
            {
                _rowItemCache.Remove(_rowItemIdsToRemove[i]);
            }
        }

        private static TreeViewState<int> RequireTreeViewState(ISheetTreeViewState treeViewState)
        {
            if (treeViewState == null)
            {
                throw new ArgumentNullException(nameof(treeViewState));
            }

            if (treeViewState.TreeViewState == null)
            {
                throw new ArgumentException("TreeViewStateが未設定です。", nameof(treeViewState));
            }

            return treeViewState.TreeViewState;
        }

        private static MultiColumnHeaderState RequireColumnHeaderState(ISheetTreeViewState treeViewState)
        {
            if (treeViewState == null)
            {
                throw new ArgumentNullException(nameof(treeViewState));
            }

            if (treeViewState.ColumnHeaderState == null)
            {
                throw new ArgumentException("ColumnHeaderStateが未設定です。", nameof(treeViewState));
            }

            return treeViewState.ColumnHeaderState;
        }

        private sealed class RowItem : TreeViewItem<int>
        {
            public TRowData Data { get; private set; }

            public RowItem(TRowData data, string displayName)
            {
                Update(data, displayName);
            }

            public void Update(TRowData data, string updateDisplayName)
            {
                Data = data;
                displayName = updateDisplayName ?? string.Empty;
            }
        }
    }
}

