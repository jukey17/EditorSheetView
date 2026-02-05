using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetColumnFactory : ISheetColumnFactory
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

        private static readonly Dictionary<Type, MemberInfo[]> MemberCache = new();

        private readonly ISheetCellEditorFactory _cellEditorFactory;
        private readonly ISheetRemoveRowHandler _removeRowHandler;
        private ISheetUndoHandler _undoHandler;

        public DefaultSheetColumnFactory(ISheetCellEditorFactory cellEditorFactory,
            ISheetRemoveRowHandler removeRowHandler,
            ISheetUndoHandler undoHandler = null)
        {
            _cellEditorFactory = cellEditorFactory;
            _removeRowHandler = removeRowHandler;
            _undoHandler = undoHandler;
        }

        public void SetUndoHandler(ISheetUndoHandler undoHandler)
        {
            _undoHandler = undoHandler;
        }

        public ISheetColumn[] CreateTreeViewColumns<TRowData>()
        {
            var type = typeof(TRowData);
            var fields = GetFields(type)
                .Select(field => new SheetFieldColumn(field, _cellEditorFactory.Create(field), _undoHandler))
                .Cast<ISheetColumn>()
                .ToArray();
            if (fields.Length > 0)
            {
                var result = new ISheetColumn[fields.Length + 1];
                Array.Copy(fields, result, fields.Length);
                result[fields.Length] = new SheetRemoveButtonColumn(_removeRowHandler);
                return result;
            }

            var properties = GetProperties(type)
                .Select(property =>
                    new SheetPropertyColumn(property, _cellEditorFactory.Create(property), _undoHandler))
                .Cast<ISheetColumn>()
                .ToArray();
            if (properties.Length > 0)
            {
                var result = new ISheetColumn[properties.Length + 1];
                Array.Copy(properties, result, properties.Length);
                result[properties.Length] = new SheetRemoveButtonColumn(_removeRowHandler);
                return result;
            }


            var columns = new List<ISheetColumn>();
            foreach (var member in GetMembers(type))
            {
                if (member is FieldInfo field)
                {
                    columns.Add(new SheetFieldColumn(field, _cellEditorFactory.Create(field), _undoHandler));
                }

                if (member is PropertyInfo property)
                {
                    columns.Add(new SheetPropertyColumn(property,
                        _cellEditorFactory.Create(property),
                        _undoHandler));
                }
            }

            columns.Add(new SheetRemoveButtonColumn(_removeRowHandler));
            return columns.ToArray();
        }

        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>()
        {
            return GetCachedMembers<TRowData>()
                .Select(member => new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent(member.Name),
                    canSort = true
                })
                .Append(RemoveButtonColumn)
                .ToArray();
        }

        private static MemberInfo[] GetCachedMembers<TRowData>()
        {
            var type = typeof(TRowData);
            if (MemberCache.TryGetValue(type, out var cached))
            {
                return cached;
            }

            var members = ComputeMembers(type);
            MemberCache[type] = members.ToArray();
            return MemberCache[type];
        }

        private static IEnumerable<MemberInfo> ComputeMembers(Type type)
        {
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
            var attr = type.GetCustomAttribute<SheetUseFieldsAttribute>();
            return attr != null ? type.GetFields(attr.BindingFlags) : Array.Empty<FieldInfo>();
        }

        private static PropertyInfo[] GetProperties(Type type)
        {
            var attr = type.GetCustomAttribute<SheetUsePropertiesAttribute>();
            return attr != null ? type.GetProperties(attr.BindingFlags) : Array.Empty<PropertyInfo>();
        }

        private static IEnumerable<MemberInfo> GetMembers(Type type)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            return type.GetMembers(flags)
                .Where(member => member.GetCustomAttribute<SheetUseMemberAttribute>() != null);
        }

        public static void ClearCache()
        {
            MemberCache.Clear();
        }
    }
}
