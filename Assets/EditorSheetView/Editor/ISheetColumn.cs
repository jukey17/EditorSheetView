using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 行データのセル描画と比較を行うためのインターフェースです。
    /// </summary>
    /// <remarks>
    /// 実装例は <see cref="SheetFieldColumn"/> や <see cref="SheetPropertyColumn"/> です。
    /// </remarks>
    public interface ISheetColumn
    {
        /// <summary>
        /// 指定矩形に行データのセルを描画します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="rowData">描画対象の行データです。</param>
        void DrawCell(Rect rect, object rowData);

        /// <summary>
        /// 2つの行データを並び替え用途で比較します。
        /// </summary>
        /// <param name="a">比較対象の行データです。</param>
        /// <param name="b">比較対象の行データです。</param>
        /// <returns>比較結果の並び順値を返却します。</returns>
        int Compare(object a, object b);
    }
}
