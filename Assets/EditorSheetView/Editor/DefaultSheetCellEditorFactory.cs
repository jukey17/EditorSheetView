using System;
using System.Reflection;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;
using UnityEngine.Assertions;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetCellEditorFactory : ISheetCellEditorFactory
    {
        public ISheetCellEditor Create(Type type)
        {
            Assert.IsNotNull(type);

            if (type == typeof(bool))
            {
                return new ToggleCellEditor();
            }

            if (type == typeof(int))
            {
                var attr = type.GetCustomAttribute<SheetIntSliderParamsAttribute>();
                if (attr != null)
                {
                    return new IntSliderCellEditor(attr.MinValue, attr.MaxValue);
                }

                return new IntCellEditor();
            }

            if (type == typeof(long))
            {
                return new LongCellEditor();
            }

            if (type == typeof(float))
            {
                var attr = type.GetCustomAttribute<SheetFloatSliderParamsAttribute>();
                if (attr != null)
                {
                    return new FloatSliderCellEditor(attr.MinValue, attr.MaxValue);
                }

                return new FloatCellEditor();
            }

            if (type == typeof(double))
            {
                return new DoubleCellEditor();
            }

            if (type == typeof(Vector2))
            {
                return new Vector2CellEditor();
            }

            if (type == typeof(Vector3))
            {
                return new Vector3CellEditor();
            }

            if (type == typeof(Vector4))
            {
                return new Vector4CellEditor();
            }

            if (type == typeof(Vector2Int))
            {
                return new Vector2IntCellEditor();
            }

            if (type == typeof(Vector3Int))
            {
                return new Vector3IntCellEditor();
            }

            if (type == typeof(Rect))
            {
                return new RectCellEditor();
            }

            if (type == typeof(RectInt))
            {
                return new RectIntCellEditor();
            }

            if (type == typeof(Bounds))
            {
                return new BoundsCellEditor();
            }

            if (type == typeof(BoundsInt))
            {
                return new BoundsIntCellEditor();
            }

            if (type == typeof(Color))
            {
                return new ColorCellEditor();
            }

            if (type == typeof(Gradient))
            {
                return new GradientCellEditor();
            }

            if (type == typeof(AnimationCurve))
            {
                return new CurveCellEditor();
            }

            if (type == typeof(string))
            {
                return new TextCellEditor();
            }

            if (type.IsEnum)
            {
                if (type.GetCustomAttribute<FlagsAttribute>() != null)
                {
                    return new EnumFlagsCellEditor();
                }

                return new EnumCellEditor();
            }

            throw new NotSupportedException($"Type:{type} is not supported.");
        }
    }
}
