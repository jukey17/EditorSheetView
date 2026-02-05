using System.Collections.Generic;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public interface ISheetUndoSerializer<TRowData>
    {
        string Serialize(IReadOnlyList<TRowData> rows);
        List<TRowData> Deserialize(string snapshot);
    }
}
