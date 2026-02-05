using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public sealed class JsonSheetUndoSerializer<TRowData> : ISheetUndoSerializer<TRowData>
    {
        [Serializable]
        private sealed class RowListWrapper
        {
            public List<TRowData> rows;
        }

        public string Serialize(IReadOnlyList<TRowData> rows)
        {
            var wrapper = new RowListWrapper
            {
                rows = rows != null ? new List<TRowData>(rows) : new List<TRowData>()
            };
            return JsonUtility.ToJson(wrapper);
        }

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
