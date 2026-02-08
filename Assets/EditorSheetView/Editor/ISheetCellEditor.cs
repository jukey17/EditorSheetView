using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// セル編集の実行可否と次の値を判定するためのインターフェースです。
    /// </summary>
    /// <remarks>
    /// 実装例は <see cref="ToggleCellEditor"/> などです。
    /// </remarks>
    public interface ISheetCellEditor
    {
        /// <summary>
        /// 指定矩形でセル編集を試行し、変更有無を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
        bool TryEdit(Rect rect, object current, out object next);
    }
}
