using System.Collections.Generic;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undo用の行データをシリアライズするためのインターフェースです。
    /// </summary>
    public interface ISheetUndoSerializer<TRowData>
    {
        /// <summary>
        /// 行データをスナップショット文字列に変換します。
        /// </summary>
        /// <param name="rowDataList">行データ一覧です。</param>
        /// <returns>スナップショット文字列を返却します。</returns>
        string Serialize(IReadOnlyList<TRowData> rowDataList);
        /// <summary>
        /// スナップショット文字列から行データを復元します。
        /// </summary>
        /// <param name="snapshot">スナップショット文字列です。</param>
        /// <returns>復元した行データ一覧を返却します。</returns>
        List<TRowData> Deserialize(string snapshot);
    }
}
