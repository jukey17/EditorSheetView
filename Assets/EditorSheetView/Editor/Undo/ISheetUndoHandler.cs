using System;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undo処理の記録・適用を扱うためのインターフェースです。
    /// </summary>
    public interface ISheetUndoHandler : IDisposable
    {
        /// <summary>
        /// Undo記録を開始します。
        /// </summary>
        /// <param name="actionName">記録名です。</param>
        void Record(string actionName);
        /// <summary>
        /// 現在状態をスナップショットとして記録します。
        /// </summary>
        void CaptureSnapshot();
        /// <summary>
        /// 現在のUndoスナップショットを適用します。
        /// </summary>
        void ApplySnapshot();
    }
}
