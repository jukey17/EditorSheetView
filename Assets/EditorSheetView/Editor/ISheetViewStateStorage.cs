namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="SheetViewState{TRowData}"/> の保存先を抽象化するインターフェースです。
    /// </summary>
    public interface ISheetViewStateStorage
    {
        /// <summary>
        /// 文字列値を保存します。
        /// </summary>
        /// <param name="key">保存キーです。</param>
        /// <param name="value">保存値です。</param>
        void SetString(string key, string value);

        /// <summary>
        /// 保存済みの文字列値を取得します。
        /// </summary>
        /// <param name="key">保存キーです。</param>
        /// <param name="value">取得した値です。</param>
        /// <returns>値が存在する場合は <c>true</c>、存在しない場合は <c>false</c> を返却します。</returns>
        bool TryGetString(string key, out string value);
    }
}
