using System;
using System.Collections.Generic;
using System.Reflection;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;
using UnityEngine.Assertions;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetCellEditorFactory : ISheetCellEditorFactory
    {
        private readonly Dictionary<MemberInfo, Func<ISheetCellEditor>> _memberEditorCreators = new();
        private readonly TypedSheetCellEditorFactory _typedFactory = new();

        public TypedSheetCellEditorFactory TypedFactory => _typedFactory;

        public DefaultSheetCellEditorFactory()
        {
            RegisterDefaults(_typedFactory);
        }

        public ISheetCellEditor Create(MemberInfo member)
        {
            Assert.IsNotNull(member);

            if (_memberEditorCreators.TryGetValue(member, out var cachedCreator))
            {
                return cachedCreator();
            }

            var creator = CreateCreator(member);
            _memberEditorCreators[member] = creator;
            return creator();
        }

        private Func<ISheetCellEditor> CreateCreator(MemberInfo member)
        {
            var type = GetValueType(member);
  
            if (_typedFactory.TryGetCreator(type, out var creator))
            {
                return () => creator.Create(member);
            }

            if (type.IsEnum)
            {
                if (type.GetCustomAttribute<FlagsAttribute>() != null)
                {
                    return () => new EnumFlagsCellEditor();
                }

                return () => new EnumCellEditor();
            }

            throw new NotSupportedException($"Type:{type} is not supported.");
        }

        private static Type GetValueType(MemberInfo member)
        {
            return member switch
            {
                FieldInfo field => field.FieldType,
                PropertyInfo property => property.PropertyType,
                _ => throw new NotSupportedException($"Member:{member.MemberType} is not supported.")
            };
        }

        private static void RegisterDefaults(TypedSheetCellEditorFactory factory)
        {
            factory.RegisterEditor<bool>(() => new ToggleCellEditor());
            factory.RegisterEditor<int>(member =>
            {
                var attr = member.GetCustomAttribute<SheetIntSliderParamsAttribute>();
                if (attr != null)
                {
                    return new IntSliderCellEditor(attr.MinValue, attr.MaxValue);
                }

                return new IntCellEditor();
            });
            factory.RegisterEditor<long>(() => new LongCellEditor());
            factory.RegisterEditor<float>(member =>
            {
                var attr = member.GetCustomAttribute<SheetFloatSliderParamsAttribute>();
                if (attr != null)
                {
                    return new FloatSliderCellEditor(attr.MinValue, attr.MaxValue);
                }

                return new FloatCellEditor();
            });
            factory.RegisterEditor<double>(() => new DoubleCellEditor());
            factory.RegisterEditor<string>(() => new TextCellEditor());
            factory.RegisterEditor<Vector2>(() => new Vector2CellEditor());
            factory.RegisterEditor<Vector3>(() => new Vector3CellEditor());
            factory.RegisterEditor<Vector4>(() => new Vector4CellEditor());
            factory.RegisterEditor<Vector2Int>(() => new Vector2IntCellEditor());
            factory.RegisterEditor<Vector3Int>(() => new Vector3IntCellEditor());
            factory.RegisterEditor<Rect>(() => new RectCellEditor());
            factory.RegisterEditor<RectInt>(() => new RectIntCellEditor());
            factory.RegisterEditor<Bounds>(() => new BoundsCellEditor());
            factory.RegisterEditor<BoundsInt>(() => new BoundsIntCellEditor());
            factory.RegisterEditor<Color>(() => new ColorCellEditor());
            factory.RegisterEditor<Gradient>(() => new GradientCellEditor());
            factory.RegisterEditor<AnimationCurve>(() => new CurveCellEditor());
        }
    }
}
