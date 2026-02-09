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
    public sealed class SheetTreeView<TRowData> : TreeView<int>
    {
        /// <summary>
        /// 現在の行データを配列化して取得します。
        /// </summary>
        /// <returns>行データ配列を返却します。</returns>
        public TRowData[] ToArray()
        {
            var result = new TRowData[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Data;
            }

            return result;
        }

        /// <summary>
        /// 現在の行数を取得します。
        /// </summary>
        public int RowCount => _rows.Count;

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
        public TRowData GetRow(int index)
        {
            return _rows[index].Data;
        }

        private readonly List<RowEntry> _rows = new();
        private readonly Dictionary<int, int> _idLookup = new();
        private readonly ISheetColumn[] _columns;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly ISheetRowDataCloner<TRowData> _rowDataCloner;
        private readonly SheetCellDrawer _cellDrawer;
        private bool _isViewStateDirty;
        private bool _suppressSortingChanged;
        private Func<TRowData, string, bool> _searchFilter;
        private Func<TRowData, string> _searchTextProvider;
        private int _nextRowId;

        /// <summary>
        /// ツリービューを初期化します。
        /// </summary>
        /// <param name="treeViewState">ツリービュー状態です。</param>
        /// <param name="multiColumnHeaderState">ヘッダー状態です。</param>
        /// <param name="columnFactory">列生成ファクトリです。</param>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        /// <param name="rowDataCloner">行の複製処理です。</param>
        /// <param name="errorLogger">セル描画例外のログ出力コールバックです。指定しない場合は <see cref="Debug.LogError(object)"/> を使用します。</param>
        public SheetTreeView(
            TreeViewState<int> treeViewState,
            MultiColumnHeaderState multiColumnHeaderState,
            ISheetColumnFactory columnFactory,
            ISheetUndoHandler undoHandler,
            ISheetRowDataCloner<TRowData> rowDataCloner,
            Action<string> errorLogger = null)
            : base(treeViewState, new MultiColumnHeader(multiColumnHeaderState))
        {
            _columns = columnFactory.CreateTreeViewColumns<TRowData>();
            _undoHandler = undoHandler;
            _rowDataCloner = rowDataCloner;
            _cellDrawer = new SheetCellDrawer(GetColumnName, errorLogger);

            multiColumnHeader.sortingChanged += OnSortingChanged;
            multiColumnHeader.visibleColumnsChanged += OnVisibleColumnsChanged;

            Reload();
        }

        /// <summary>
        /// 行データを1件追加します。
        /// </summary>
        /// <param name="row">追加する行データです。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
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

        /// <summary>
        /// 行データを複数件追加します。
        /// </summary>
        /// <param name="rows">追加する行データ列挙です。</param>
        /// <param name="reload">追加後に再読み込みするかどうかです。</param>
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

        /// <summary>
        /// 指定行データを削除します。
        /// </summary>
        /// <param name="row">削除する行データです。</param>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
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
            // NOTE: 削除時のインデックスずれを防ぐため後ろから削除します。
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

        /// <summary>
        /// すべての行を削除します。
        /// </summary>
        /// <param name="reload">削除後に再読み込みするかどうかです。</param>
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
            ApplyViewStateIfDirty();
            var rect = EditorGUILayout.GetControlRect(
                false,
                GUILayout.ExpandWidth(true),
                GUILayout.ExpandHeight(true));
            OnGUI(rect);
        }

        /// <summary>
        /// 表示状態の更新を次回描画で反映するように通知します。
        /// </summary>
        public void MarkViewStateDirty()
        {
            _isViewStateDirty = true;
        }

        /// <summary>
        /// 行データを置き換えます。
        /// </summary>
        /// <param name="rows">置き換える行データ一覧です。</param>
        /// <param name="reload">置き換え後に再読み込みするかどうかです。</param>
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

        /// <summary>
        /// 現在のソート状態を取得します。
        /// </summary>
        /// <returns>列インデックスと昇順フラグを返却します。</returns>
        public (int columnIndex, bool ascending) GetSortState()
        {
            var columnHeaderState = multiColumnHeader.state;
            if (columnHeaderState?.columns == null)
            {
                return (-1, true);
            }

            var index = columnHeaderState.sortedColumnIndex;
            if (index < 0 || index >= _columns.Length || index >= columnHeaderState.columns.Length)
            {
                return (-1, true);
            }

            var ascending = columnHeaderState.columns[index].sortedAscending;
            return (index, ascending);
        }

        /// <summary>
        /// ソート状態を設定します。
        /// </summary>
        /// <param name="columnIndex">対象列インデックスです。</param>
        /// <param name="ascending">昇順かどうかです。</param>
        public void SetSortState(int columnIndex, bool ascending)
        {
            // NOTE: sortingChangedの再入を抑止します。
            _suppressSortingChanged = true;
            try
            {
                if (columnIndex < 0 || columnIndex >= _columns.Length)
                {
                    multiColumnHeader.sortedColumnIndex = -1;
                    SyncSortState(-1, true);
                    return;
                }

                multiColumnHeader.SetSorting(columnIndex, ascending);
                SyncSortState(columnIndex, ascending);
            }
            finally
            {
                _suppressSortingChanged = false;
            }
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
        /// <param name="rows">置き換える行データ一覧です。</param>
        /// <param name="rowIds">行ID一覧です。</param>
        /// <param name="reload">置き換え後に再読み込みするかどうかです。</param>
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

                    // NOTE: 行IDが不整合な場合は再生成して整合性を保ちます。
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

        /// <summary>
        /// 現在の行IDを配列で取得します。
        /// </summary>
        /// <returns>行ID配列を返却します。</returns>
        public int[] GetRowIdArray()
        {
            var result = new int[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Id;
            }

            return result;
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
            BuildIdLookup();

            var items = new List<TreeViewItem<int>>(_rows.Count);
            for (var i = 0; i < _rows.Count; i++)
            {
                var rowId = _rows[i].Id;
                if (!_idLookup.TryGetValue(rowId, out var primaryIndex) || primaryIndex != i)
                {
                    // NOTE: 重複IDの2件目以降は表示対象外とします。
                    continue;
                }

                var row = _rows[i].Data;
                var searchText = GetSearchText(row);
                if (!string.IsNullOrEmpty(searchString))
                {
                    if (_searchFilter != null)
                    {
                        // NOTE: 既定検索より優先するフィルタを適用します。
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
            if (!TryGetRowIndex(id, out _))
            {
                return;
            }

            var selection = GetSelection();
            var useSelection = selection is { Count: > 1 }
                               && SelectionContains(selection, id);

            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Duplicate"), false, () =>
            {
                if (useSelection)
                {
                    DuplicateSelectedRows(selection);
                    return;
                }

                DuplicateRow(id);
            });
            menu.AddItem(new GUIContent("Delete"), false, () =>
            {
                if (useSelection)
                {
                    RemoveSelectedRows();
                    return;
                }

                DeleteRow(id);
            });
            menu.ShowAsContext();
        }

        private void DuplicateRow(int id)
        {
            if (!TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Duplicate");
            var copy = _rowDataCloner.Clone(_rows[index].Data);
            _rows.Insert(index + 1, new RowEntry(copy, GenerateRowId()));
            Reload();
            _undoHandler?.CaptureSnapshot();
        }

        private void DuplicateSelectedRows(IList<int> selection)
        {
            if (selection == null || selection.Count == 0)
            {
                return;
            }

            BuildIdLookup();

            var indicesToDuplicate = new List<int>();
            foreach (var id in selection)
            {
                if (_idLookup.TryGetValue(id, out var index))
                {
                    indicesToDuplicate.Add(index);
                }
            }

            if (indicesToDuplicate.Count == 0)
            {
                return;
            }

            indicesToDuplicate.Sort();

            _undoHandler?.Record("Duplicate");
            // NOTE: 追加位置のずれを防ぐため後ろから複製します。
            for (var i = indicesToDuplicate.Count - 1; i >= 0; i--)
            {
                var index = indicesToDuplicate[i];
                var copy = _rowDataCloner.Clone(_rows[index].Data);
                _rows.Insert(index + 1, new RowEntry(copy, GenerateRowId()));
            }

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

        private static bool SelectionContains(IList<int> selection, int id)
        {
            if (selection == null)
            {
                return false;
            }

            for (var i = 0; i < selection.Count; i++)
            {
                if (selection[i] == id)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnSortingChanged(MultiColumnHeader header)
        {
            if (_suppressSortingChanged)
            {
                return;
            }

            var sortedColumnIndex = header.sortedColumnIndex;
            if (sortedColumnIndex < 0 || sortedColumnIndex >= _columns.Length)
            {
                SyncSortState(-1, true);
                return;
            }

            var ascending = header.IsSortedAscending(sortedColumnIndex);
            SyncSortState(sortedColumnIndex, ascending);

            SortRows(sortedColumnIndex, ascending, true, true);
        }

        private void OnVisibleColumnsChanged(MultiColumnHeader header)
        {
            Reload();
            VisibleColumnsChanged?.Invoke();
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

                // WARN: 重複IDは表示や選択の整合性が崩れるため警告します。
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

        private string GetColumnName(int columnIndex)
        {
            var columnHeaderState = multiColumnHeader.state;
            if (columnHeaderState?.columns == null || columnIndex < 0 || columnIndex >= columnHeaderState.columns.Length)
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

        private void ApplyViewStateIfDirty()
        {
            if (!_isViewStateDirty)
            {
                return;
            }

            _isViewStateDirty = false;
            ApplySortStateFromHeader();
            Reload();

            var selection = state.selectedIDs;
            SetSelectionArray(selection?.ToArray());
        }

        private void ApplySortStateFromHeader()
        {
            var sort = GetSortState();
            if (sort.columnIndex < 0)
            {
                return;
            }

            SortRows(sort.columnIndex, sort.ascending, false, false);
        }

        private void SyncSortState(int columnIndex, bool ascending)
        {
            var columnHeaderState = multiColumnHeader.state;
            if (columnHeaderState?.columns == null)
            {
                return;
            }

            if (columnIndex < 0 || columnIndex >= columnHeaderState.columns.Length)
            {
                columnHeaderState.sortedColumnIndex = -1;
                return;
            }

            columnHeaderState.sortedColumnIndex = columnIndex;
            columnHeaderState.columns[columnIndex].sortedAscending = ascending;
        }

        private void SortRows(int columnIndex, bool ascending, bool reload, bool recordUndo)
        {
            if (columnIndex < 0 || columnIndex >= _columns.Length)
            {
                return;
            }

            if (recordUndo)
            {
                _undoHandler?.Record("Sort");
            }

            var column = _columns[columnIndex];
            // NOTE: 列ごとの比較規則に従って並び替えます。
            _rows.Sort((a, b) =>
            {
                var result = column.Compare(a.Data, b.Data);
                return ascending ? result : -result;
            });

            if (reload)
            {
                Reload();
            }

            if (recordUndo)
            {
                _undoHandler?.CaptureSnapshot();
            }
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


