using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// メンバー情報からセルエディタを生成するためのインターフェースです。
    /// </summary>
    /// <remarks>
    /// 型別生成には <see cref="TypedSheetCellEditorFactory"/> が利用します。
    /// </remarks>
    public interface ISheetCellEditorCreator
    {
        /// <summary>
        /// 指定メンバーに対応するセルエディタを生成します。
        /// </summary>
        /// <param name="member">対象メンバー情報です。</param>
        /// <returns>生成したセルエディタを返却します。</returns>
        public ISheetCellEditor Create(MemberInfo member);
    }
}
