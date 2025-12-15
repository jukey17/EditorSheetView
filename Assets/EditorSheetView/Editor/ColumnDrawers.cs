using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class ToggleColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (bool)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Toggle(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class IntColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (int)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.IntField(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class LongColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (long)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.LongField(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class FloatColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (float)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.FloatField(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class DoubleColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (double)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.DoubleField(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class Vector2ColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (Vector2)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector2Field(rect, GUIContent.none, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class Vector3ColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (Vector3)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector3Field(rect, GUIContent.none, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class Vector4ColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (Vector4)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector4Field(rect, GUIContent.none, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class TextColumnDrawer : IColumnDrawer
    {
        public object Draw(Rect rect, object value)
        {
            var currentValue = (string)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.TextField(rect, currentValue);
            return scope.changed ? nextValue : null;
        }
    }

    public sealed class EnumColumnDrawer : IColumnDrawer
    {
        private readonly bool _isFlags;

        public EnumColumnDrawer(Type type)
        {
            _isFlags = type.GetCustomAttribute<FlagsAttribute>() != null;
        }

        public object Draw(Rect rect, object value)
        {
            var currentValue = (Enum)value;
            using var scope = new EditorGUI.ChangeCheckScope();
            Enum nextValue;
            if (_isFlags)
            {
                nextValue = EditorGUI.EnumFlagsField(rect, currentValue);
            }
            else
            {
                nextValue = EditorGUI.EnumPopup(rect, currentValue);
            }

            return scope.changed ? nextValue : null;
        }
    }
}
