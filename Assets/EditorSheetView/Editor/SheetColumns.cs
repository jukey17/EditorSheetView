using System.Reflection;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetFieldColumn : ISheetColumn
    {
        private readonly FieldInfo _fieldInfo;
        private readonly ISheetCellEditor _editor;

        public SheetFieldColumn(FieldInfo fieldInfo, ISheetCellEditor editor)
        {
            _fieldInfo = fieldInfo;
            _editor = editor;
        }

        public void DrawCell(Rect rect, object rowData)
        {
            if (_editor.TryEdit(rect, _fieldInfo.GetValue(rowData), out var next))
            {
                _fieldInfo.SetValue(rowData, next);
            }
        }
    }

    public sealed class SheetPropertyColumn : ISheetColumn
    {
        private readonly PropertyInfo _propertyInfo;
        private readonly ISheetCellEditor _editor;

        public SheetPropertyColumn(PropertyInfo propertyInfo, ISheetCellEditor editor)
        {
            _propertyInfo = propertyInfo;
            _editor = editor;
        }

        public void DrawCell(Rect rect, object rowData)
        {
            if (_editor.TryEdit(rect, _propertyInfo.GetValue(rowData), out var next))
            {
                _propertyInfo.SetValue(rowData, next);
            }
        }
    }

    public sealed class SheetRemoveButtonColumn : ISheetColumn
    {
        private readonly GUIContent _content;
        private readonly ISheetRemoveRowHandler _handler;

        public SheetRemoveButtonColumn(ISheetRemoveRowHandler handler)
        {
            _content = new GUIContent("Remove");
            _handler = handler;
        }

        public SheetRemoveButtonColumn(GUIContent content, ISheetRemoveRowHandler handler)
        {
            _content = content;
            _handler = handler;
        }

        public void DrawCell(Rect rect, object rowData)
        {
            if (GUI.Button(rect, _content))
            {
                _handler.OnRemove(rowData);
            }
        }
    }
}
