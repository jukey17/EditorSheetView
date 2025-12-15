using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetViewColumnFactory : ISheetViewColumnFactory
    {
        private static readonly MultiColumnHeaderState.Column RemoveButtonColumn = new()
        {
            width = 100.0f,
            canSort = false,
            minWidth = 100.0f,
            maxWidth = 100.0f,
            autoResize = false,
            headerContent = GUIContent.none,
        };

        private readonly IColumnDrawerFactory _columnDrawerFactory;
        private readonly ISheetViewRemoveHandler _removeHandler;

        public DefaultSheetViewColumnFactory(IColumnDrawerFactory columnDrawerFactory,
            ISheetViewRemoveHandler removeHandler)
        {
            _columnDrawerFactory = columnDrawerFactory;
            _removeHandler = removeHandler;
        }

        public ISheetViewColumn[] CreateTreeViewColumns<TRowData>()
        {
            var type = typeof(TRowData);
            var fields = GetFields(type)
                .Select(field => new SheetViewFieldColumn(field, _columnDrawerFactory.Create(field.FieldType)))
                .Cast<ISheetViewColumn>()
                .ToArray();
            if (fields.Length > 0)
            {
                var result = new ISheetViewColumn[fields.Length + 1];
                Array.Copy(fields, result, fields.Length);
                result[fields.Length] = new SheetViewRemoveButtonColumn(_removeHandler);
                return result;
            }

            var properties = GetProperties(type)
                .Select(property =>
                    new SheetViewPropertyColumn(property, _columnDrawerFactory.Create(property.PropertyType)))
                .Cast<ISheetViewColumn>()
                .ToArray();
            if (properties.Length > 0)
            {
                var result = new ISheetViewColumn[properties.Length + 1];
                Array.Copy(properties, result, properties.Length);
                result[properties.Length] = new SheetViewRemoveButtonColumn(_removeHandler);
                return result;
            }


            var columns = new List<ISheetViewColumn>();
            foreach (var member in GetMembers(type))
            {
                if (member is FieldInfo field)
                {
                    columns.Add(new SheetViewFieldColumn(field, _columnDrawerFactory.Create(field.FieldType)));
                }

                if (member is PropertyInfo property)
                {
                    columns.Add(new SheetViewPropertyColumn(property,
                        _columnDrawerFactory.Create(property.PropertyType)));
                }
            }

            columns.Add(new SheetViewRemoveButtonColumn(_removeHandler));
            return columns.ToArray();
        }

        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>()
        {
            return GetMembers<TRowData>()
                .Select(member => new MultiColumnHeaderState.Column { headerContent = new GUIContent(member.Name) })
                .Append(RemoveButtonColumn)
                .ToArray();
        }

        private static IEnumerable<MemberInfo> GetMembers<TRowData>()
        {
            var type = typeof(TRowData);
            var fields = GetFields(type);
            if (fields.Length > 0)
            {
                return fields;
            }

            var properties = GetProperties(type);
            if (properties.Length > 0)
            {
                return properties;
            }

            return GetMembers(type);
        }

        private static FieldInfo[] GetFields(Type type)
        {
            var attr = type.GetCustomAttribute<SheetViewUseFieldsAttribute>();
            return attr != null ? type.GetFields(attr.BindingFlags) : Array.Empty<FieldInfo>();
        }

        private static PropertyInfo[] GetProperties(Type type)
        {
            var attr = type.GetCustomAttribute<SheetViewUsePropertiesAttribute>();
            return attr != null ? type.GetProperties(attr.BindingFlags) : Array.Empty<PropertyInfo>();
        }

        private static IEnumerable<MemberInfo> GetMembers(Type type)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            return type.GetMembers(flags)
                .Where(member => member.GetCustomAttribute<SheetViewUseMemberAttribute>() != null);
        }
    }
}
