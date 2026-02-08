using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// <see cref="JsonUtility"/> を用いたUndoスナップショットのシリアライザです。
    /// </summary>
    public sealed class JsonSheetUndoSerializer<TRowData> : ISheetUndoSerializer<TRowData>
    {
        [Serializable]
        private sealed class RowListWrapper
        {
            public List<TRowData> rows;
        }

        /// <summary>
        /// 行データをJSON文字列に変換します。
        /// </summary>
        /// <param name="rows">行データ一覧です。</param>
        /// <returns>JSON文字列を返却します。</returns>
        public string Serialize(IReadOnlyList<TRowData> rows)
        {
            // NOTE: JsonUtilityが配列/リスト単体を直接扱えないためラッパー化します。
            var wrapper = new RowListWrapper
            {
                rows = rows != null ? new List<TRowData>(rows) : new List<TRowData>()
            };
            return JsonUtility.ToJson(wrapper);
        }

        /// <summary>
        /// JSON文字列から行データを復元します。
        /// </summary>
        /// <param name="snapshot">JSON文字列です。</param>
        /// <returns>復元した行データ一覧を返却します。</returns>
        public List<TRowData> Deserialize(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot))
            {
                return new List<TRowData>();
            }

            var wrapper = JsonUtility.FromJson<RowListWrapper>(snapshot);
            return wrapper?.rows ?? new List<TRowData>();
        }
    }
}
