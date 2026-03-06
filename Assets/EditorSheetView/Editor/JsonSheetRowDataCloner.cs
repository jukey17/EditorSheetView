using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="JsonUtility"/> を用いた既定の行複製処理です。
    /// </summary>
    /// <typeparam name="TRowData">行データの型です。</typeparam>
    public sealed class JsonSheetRowDataCloner<TRowData> : ISheetRowDataCloner<TRowData>
    {
        /// <summary>
        /// 行データを複製します。
        /// </summary>
        /// <param name="source">複製元の行データです。</param>
        /// <returns>複製した行データを返却します。</returns>
        public TRowData Clone(TRowData source)
        {
            var json = JsonUtility.ToJson(source);
            return JsonUtility.FromJson<TRowData>(json);
        }
    }
}

