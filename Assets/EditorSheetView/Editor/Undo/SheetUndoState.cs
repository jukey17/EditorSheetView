using System;
using System.Collections.Generic;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undo用のビュー状態をまとめた不変データです。
    /// </summary>
    public sealed class SheetUndoState<TRowData>
    {
        /// <summary>
        /// 行データ一覧を取得します。
        /// </summary>
        public List<TRowData> RowDataList { get; }
        /// <summary>
        /// 行ID配列を取得します。
        /// </summary>
        public int[] RowIds { get; }
        /// <summary>
        /// 検索文字列を取得します。
        /// </summary>
        public string SearchString { get; }
        /// <summary>
        /// ソート対象列インデックスを取得します。
        /// </summary>
        public int SortedColumnIndex { get; }
        /// <summary>
        /// 昇順ソートかどうかを取得します。
        /// </summary>
        public bool SortAscending { get; }
        /// <summary>
        /// 選択中の行ID配列を取得します。
        /// </summary>
        public int[] Selection { get; }

        /// <summary>
        /// Undo状態を初期化します。
        /// </summary>
        /// <param name="rowDataList">行データ一覧です。</param>
        /// <param name="rowIds">行ID配列です。</param>
        /// <param name="searchString">検索文字列です。</param>
        /// <param name="sortedColumnIndex">ソート対象列インデックスです。</param>
        /// <param name="sortAscending">昇順ソートかどうかです。</param>
        /// <param name="selection">選択中の行ID配列です。</param>
        public SheetUndoState(
            List<TRowData> rowDataList,
            int[] rowIds,
            string searchString,
            int sortedColumnIndex,
            bool sortAscending,
            int[] selection)
        {
            RowDataList = rowDataList ?? new List<TRowData>();
            RowIds = rowIds ?? Array.Empty<int>();
            SearchString = searchString ?? string.Empty;
            SortedColumnIndex = sortedColumnIndex;
            SortAscending = sortAscending;
            Selection = selection ?? Array.Empty<int>();
        }
    }
}
