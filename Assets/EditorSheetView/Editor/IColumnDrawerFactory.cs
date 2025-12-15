using System;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface IColumnDrawerFactory
    {
        public IColumnDrawer Create(Type type);
    }
}
