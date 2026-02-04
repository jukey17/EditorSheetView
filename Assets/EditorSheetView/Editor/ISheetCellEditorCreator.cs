using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetCellEditorCreator
    {
        public ISheetCellEditor Create(MemberInfo member);
    }
}
