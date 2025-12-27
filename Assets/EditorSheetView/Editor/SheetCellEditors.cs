using System;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class ToggleCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (bool)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Toggle(rect, currentValue);
            if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class IntCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (int)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.IntField(rect, currentValue);
            if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class LongCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (long)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.LongField(rect, currentValue);
            if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class FloatCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (float)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.FloatField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class DoubleCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (double)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.DoubleField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class Vector2CellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Vector2)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector2Field(rect, GUIContent.none, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class Vector3CellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Vector3)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector3Field(rect, GUIContent.none, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class Vector4CellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Vector4)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector4Field(rect, GUIContent.none, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class Vector2IntCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Vector2Int)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector2IntField(rect, GUIContent.none, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class Vector3IntCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Vector3Int)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Vector3IntField(rect, GUIContent.none, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class IntSliderCellEditor : ISheetCellEditor
    {
        private readonly int _min;
        private readonly int _max;

        public IntSliderCellEditor(int min, int max)
        {
            _min = min;
            _max = max;
        }

        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (int)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.IntSlider(rect, currentValue, _min, _max);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class FloatSliderCellEditor : ISheetCellEditor
    {
        private readonly float _min;
        private readonly float _max;

        public FloatSliderCellEditor(float min, float max)
        {
            _min = min;
            _max = max;
        }

        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (float)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.Slider(rect, currentValue, _min, _max);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class RectCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Rect)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.RectField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class RectIntCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (RectInt)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.RectIntField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class BoundsCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Bounds)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.BoundsField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class BoundsIntCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (BoundsInt)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.BoundsIntField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class ColorCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Color)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.ColorField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class GradientCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Gradient)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.GradientField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class CurveCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (AnimationCurve)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.CurveField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class TextCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (string)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.TextField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }


    public sealed class EnumCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Enum)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.EnumPopup(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }

    public sealed class EnumFlagsCellEditor : ISheetCellEditor
    {
        public bool TryEdit(Rect rect, object current, out object next)
        {
            var currentValue = (Enum)current;
            using var scope = new EditorGUI.ChangeCheckScope();
            var nextValue = EditorGUI.EnumFlagsField(rect, currentValue);
             if (scope.changed)
            {
                next = nextValue;
                return true;
            }

            next = current;
            return false;
        }
    }
}
