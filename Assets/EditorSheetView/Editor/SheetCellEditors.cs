using System;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// bool値セルを <see cref="EditorGUI.Toggle(Rect,bool)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class ToggleCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// int値セルを <see cref="EditorGUI.IntField(Rect,int)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class IntCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// long値セルを <see cref="EditorGUI.LongField(Rect,long)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class LongCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// float値セルを <see cref="EditorGUI.FloatField(Rect,float)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class FloatCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// double値セルを <see cref="EditorGUI.DoubleField(Rect,double)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class DoubleCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Vector2値セルを <see cref="EditorGUI.Vector2Field(Rect,GUIContent,Vector2)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class Vector2CellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Vector3値セルを <see cref="EditorGUI.Vector3Field(Rect,GUIContent,Vector3)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class Vector3CellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Vector4値セルを <see cref="EditorGUI.Vector4Field(Rect,GUIContent,Vector4)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class Vector4CellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Vector2Int値セルを <see cref="EditorGUI.Vector2IntField(Rect,GUIContent,Vector2Int)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class Vector2IntCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Vector3Int値セルを <see cref="EditorGUI.Vector3IntField(Rect,GUIContent,Vector3Int)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class Vector3IntCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// 指定範囲のint値セルを <see cref="EditorGUI.IntSlider(Rect,int,int,int)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class IntSliderCellEditor : ISheetCellEditor
    {
        private readonly int _min;
        private readonly int _max;

        /// <summary>
        /// スライダーの最小値と最大値を指定して初期化します。
        /// </summary>
        /// <param name="min">最小値です。</param>
        /// <param name="max">最大値です。</param>
        public IntSliderCellEditor(int min, int max)
        {
            _min = min;
            _max = max;
        }

        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// 指定範囲のfloat値セルを <see cref="EditorGUI.Slider(Rect,float,float,float)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class FloatSliderCellEditor : ISheetCellEditor
    {
        private readonly float _min;
        private readonly float _max;

        /// <summary>
        /// スライダーの最小値と最大値を指定して初期化します。
        /// </summary>
        /// <param name="min">最小値です。</param>
        /// <param name="max">最大値です。</param>
        public FloatSliderCellEditor(float min, float max)
        {
            _min = min;
            _max = max;
        }

        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Rect値セルを <see cref="EditorGUI.RectField(Rect,Rect)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class RectCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// RectInt値セルを <see cref="EditorGUI.RectIntField(Rect,RectInt)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class RectIntCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Bounds値セルを <see cref="EditorGUI.BoundsField(Rect,Bounds)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class BoundsCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// BoundsInt値セルを <see cref="EditorGUI.BoundsIntField(Rect,BoundsInt)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class BoundsIntCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Color値セルを <see cref="EditorGUI.ColorField(Rect,Color)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class ColorCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// Gradient値セルを <see cref="EditorGUI.GradientField(Rect,Gradient)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class GradientCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// AnimationCurve値セルを <see cref="EditorGUI.CurveField(Rect,AnimationCurve)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class CurveCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// string値セルを <see cref="EditorGUI.TextField(Rect,string)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class TextCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// enum値セルを <see cref="EditorGUI.EnumPopup(Rect,Enum)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class EnumCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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

    /// <summary>
    /// enumフラグ値セルを <see cref="EditorGUI.EnumFlagsField(Rect,Enum)"/> で編集するセルエディタです。
    /// </summary>
    public sealed class EnumFlagsCellEditor : ISheetCellEditor
    {
        /// <summary>
        /// セル編集を試行し、変更があれば次の値を返却します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="current">現在のセル値です。</param>
        /// <param name="next">編集後のセル値です。</param>
        /// <returns>変更があった場合はtrueを返却します。</returns>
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
