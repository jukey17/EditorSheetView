using System;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetCellEditorFactory
    {
        public ISheetCellEditor Create(Type type);
    }
}
