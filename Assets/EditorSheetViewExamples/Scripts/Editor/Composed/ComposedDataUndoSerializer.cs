using System;
using System.Collections.Generic;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="ComposedDataList"/> 形式でUndo用のスナップショットを扱うシリアライザです。
    /// </summary>
    public sealed class ComposedDataUndoSerializer : ISheetUndoSerializer<ComposedData>
    {
        /// <summary>
        /// 行データをJSON文字列に変換します。
        /// </summary>
        /// <param name="rows">行データ一覧です。</param>
        /// <returns>JSON文字列を返却します。</returns>
        public string Serialize(IReadOnlyList<ComposedData> rows)
        {
            // NOTE: ComposedDataList が配列を前提としているため詰め替えます。
            var array = rows == null ? Array.Empty<ComposedData>() : new ComposedData[rows.Count];
            if (rows != null)
            {
                for (var i = 0; i < rows.Count; i++)
                {
                    array[i] = rows[i];
                }
            }

            var list = new ComposedDataList(array);
            return list.ToJson();
        }

        /// <summary>
        /// JSON文字列から行データを復元します。
        /// </summary>
        /// <param name="snapshot">JSON文字列です。</param>
        /// <returns>復元した行データ一覧を返却します。</returns>
        public List<ComposedData> Deserialize(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot))
            {
                return new List<ComposedData>();
            }

            var list = ComposedDataList.FromJson(snapshot);
            if (list?.Rows == null)
            {
                return new List<ComposedData>();
            }

            return new List<ComposedData>(list.Rows);
        }
    }
}
