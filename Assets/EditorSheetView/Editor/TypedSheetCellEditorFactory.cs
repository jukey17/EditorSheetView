using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Assertions;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class TypedSheetCellEditorFactory : ISheetCellEditorFactory
    {
        private sealed class FuncSheetCellEditorCreator : ISheetCellEditorCreator
        {
            private readonly Func<MemberInfo, ISheetCellEditor> _creator;

            public FuncSheetCellEditorCreator(Func<MemberInfo, ISheetCellEditor> creator)
            {
                _creator = creator;
            }

            public ISheetCellEditor Create(MemberInfo member)
            {
                return _creator(member);
            }
        }

        private readonly Dictionary<Type, ISheetCellEditorCreator> _editorCreators = new();

        public void RegisterEditor<T>(Func<ISheetCellEditor> creator)
        {
            RegisterEditor(typeof(T), _ => creator());
        }

        public void RegisterEditor<T>(Func<MemberInfo, ISheetCellEditor> creator)
        {
            RegisterEditor(typeof(T), creator);
        }

        public void RegisterEditor<T>(ISheetCellEditorCreator creator)
        {
            RegisterEditor(typeof(T), creator);
        }

        public void RegisterEditor(Type type, Func<MemberInfo, ISheetCellEditor> creator)
        {
            RegisterEditor(type, new FuncSheetCellEditorCreator(creator));
        }

        public void RegisterEditor(Type type, ISheetCellEditorCreator creator)
        {
            Assert.IsNotNull(type);
            Assert.IsNotNull(creator);
            _editorCreators[type] = creator;
        }

        public bool UnregisterEditor<T>()
        {
            return _editorCreators.Remove(typeof(T));
        }

        public bool UnregisterEditor(Type type)
        {
            return _editorCreators.Remove(type);
        }

        public bool TryGetCreator(Type type, out ISheetCellEditorCreator creator)
        {
            return _editorCreators.TryGetValue(type, out creator);
        }

        public ISheetCellEditor Create(MemberInfo member)
        {
            Assert.IsNotNull(member);

            var type = GetValueType(member);
            if (_editorCreators.TryGetValue(type, out var creator))
            {
                return creator.Create(member);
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
    }
}
