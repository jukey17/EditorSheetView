using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetCellEditorFactory
    {
        public ISheetCellEditor Create(MemberInfo member);
    }
}
