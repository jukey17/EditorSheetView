using System.Collections.Generic;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace EditorSheetViewExamples.Editor
{
    public sealed class ExampleDataUndoSerializer : ISheetUndoSerializer<ExampleData>
    {
        public string Serialize(IReadOnlyList<ExampleData> rows)
        {
            var array = rows == null ? new ExampleData[0] : new ExampleData[rows.Count];
            if (rows != null)
            {
                for (var i = 0; i < rows.Count; i++)
                {
                    array[i] = rows[i];
                }
            }

            var list = new ExampleDataList(array);
            return list.ToJson();
        }

        public List<ExampleData> Deserialize(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot))
            {
                return new List<ExampleData>();
            }

            var list = ExampleDataList.FromJson(snapshot);
            if (list?.Rows == null)
            {
                return new List<ExampleData>();
            }

            return new List<ExampleData>(list.Rows);
        }
    }
}
