using System;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultColumnDrawerFactory : IColumnDrawerFactory
    {
        public IColumnDrawer Create(Type type)
        {
            if (type == typeof(bool))
            {
                return new ToggleColumnDrawer();
            }

            if (type == typeof(int))
            {
                return new IntColumnDrawer();
            }

            if (type == typeof(long))
            {
                return new LongColumnDrawer();
            }

            if (type == typeof(float))
            {
                return new FloatColumnDrawer();
            }

            if (type == typeof(double))
            {
                return new DoubleColumnDrawer();
            }

            if (type == typeof(Vector2))
            {
                return new Vector2ColumnDrawer();
            }

            if (type == typeof(Vector3))
            {
                return new Vector3ColumnDrawer();
            }

            if (type == typeof(Vector4))
            {
                return new Vector4ColumnDrawer();
            }

            if (type == typeof(string))
            {
                return new TextColumnDrawer();
            }

            if (type.IsEnum)
            {
                return new EnumColumnDrawer(type);
            }

            throw new NotSupportedException($"Type:{type} is not supported.");
        }
    }
}
