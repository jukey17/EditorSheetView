using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetFieldColumn : ISheetColumn
    {
        private readonly FieldInfo _fieldInfo;
        private readonly ISheetCellEditor _editor;
        private readonly ISheetUndoHandler _undoHandler;

        public SheetFieldColumn(FieldInfo fieldInfo, ISheetCellEditor editor, ISheetUndoHandler undoHandler = null)
        {
            _fieldInfo = fieldInfo;
            _editor = editor;
            _undoHandler = undoHandler;
        }

        public void DrawCell(Rect rect, object rowData)
        {
            if (_editor.TryEdit(rect, _fieldInfo.GetValue(rowData), out var next))
            {
                _undoHandler?.Record("Edit Cell");
                _fieldInfo.SetValue(rowData, next);
                _undoHandler?.CaptureSnapshot();
            }
        }

        public int Compare(object a, object b)
        {
            var valueA = _fieldInfo.GetValue(a);
            var valueB = _fieldInfo.GetValue(b);
            return SheetColumnsUtility.CompareValues(valueA, valueB);
        }
    }

    public sealed class SheetPropertyColumn : ISheetColumn
    {
        private readonly PropertyInfo _propertyInfo;
        private readonly ISheetCellEditor _editor;
        private readonly ISheetUndoHandler _undoHandler;

        public SheetPropertyColumn(PropertyInfo propertyInfo, ISheetCellEditor editor, ISheetUndoHandler undoHandler = null)
        {
            _propertyInfo = propertyInfo;
            _editor = editor;
            _undoHandler = undoHandler;
        }

        public void DrawCell(Rect rect, object rowData)
        {
            if (_editor.TryEdit(rect, _propertyInfo.GetValue(rowData), out var next))
            {
                _undoHandler?.Record("Edit Cell");
                _propertyInfo.SetValue(rowData, next);
                _undoHandler?.CaptureSnapshot();
            }
        }

        public int Compare(object a, object b)
        {
            var valueA = _propertyInfo.GetValue(a);
            var valueB = _propertyInfo.GetValue(b);
            return SheetColumnsUtility.CompareValues(valueA, valueB);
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

        public int Compare(object a, object b)
        {
            return 0;
        }
    }

    internal static class SheetColumnsUtility
    {
        internal static int CompareValues(object a, object b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            if (a is IComparable comparableA)
            {
                return comparableA.CompareTo(b);
            }

            // TODO: IComparable未実装の型に対する拡張
            return string.Compare(a.ToString(), b.ToString(), StringComparison.Ordinal);
        }
    }
}
