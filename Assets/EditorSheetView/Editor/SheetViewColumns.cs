using System.Reflection;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetViewFieldColumn : ISheetViewColumn
    {
        private readonly FieldInfo _fieldInfo;
        private readonly IColumnDrawer _drawer;

        public SheetViewFieldColumn(FieldInfo fieldInfo, IColumnDrawer drawer)
        {
            _fieldInfo = fieldInfo;
            _drawer = drawer;
        }

        public void Draw(Rect rect, object rowData)
        {
            var next = _drawer.Draw(rect, _fieldInfo.GetValue(rowData));
            if (next != null)
            {
                _fieldInfo.SetValue(rowData, next);
            }
        }
    }

    public sealed class SheetViewPropertyColumn : ISheetViewColumn
    {
        private readonly PropertyInfo _propertyInfo;
        private readonly IColumnDrawer _drawer;

        public SheetViewPropertyColumn(PropertyInfo propertyInfo, IColumnDrawer drawer)
        {
            _propertyInfo = propertyInfo;
            _drawer = drawer;
        }

        public void Draw(Rect rect, object rowData)
        {
            var next = _drawer.Draw(rect, _propertyInfo.GetValue(rowData));
            if (next != null)
            {
                _propertyInfo.SetValue(rowData, next);
            }
        }
    }

    public sealed class SheetViewRemoveButtonColumn : ISheetViewColumn
    {
        private readonly GUIContent _content;
        private readonly ISheetViewRemoveHandler _handler;

        public SheetViewRemoveButtonColumn(ISheetViewRemoveHandler handler)
        {
            _content = new GUIContent("Remove");
            _handler = handler;
        }

        public SheetViewRemoveButtonColumn(GUIContent content, ISheetViewRemoveHandler handler)
        {
            _content = content;
            _handler = handler;
        }

        public void Draw(Rect rect, object rowData)
        {
            if (GUI.Button(rect, _content))
            {
                _handler.OnRemove(rowData);
            }
        }
    }
}
