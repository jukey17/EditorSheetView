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
    /// <summary>
    /// 既定の列定義を生成するファクトリです。
    /// </summary>
    public sealed class DefaultSheetColumnFactory : ISheetColumnFactory
    {
        private static readonly MultiColumnHeaderState.Column RemoveButtonColumn = new()
        {
            width = 100.0f,
            canSort = false,
            minWidth = 100.0f,
            maxWidth = 100.0f,
            autoResize = false,
            allowToggleVisibility = false,
            headerContent = GUIContent.none,
        };

        private static readonly Dictionary<Type, MemberInfo[]> MemberCache = new();

        private readonly ISheetCellEditorFactory _cellEditorFactory;
        private readonly ISheetRemoveRowHandler _removeRowHandler;
        private ISheetUndoHandler _undoHandler;

        /// <summary>
        /// 既定の列ファクトリを初期化します。
        /// </summary>
        /// <param name="cellEditorFactory">セルエディタ生成ファクトリです。</param>
        /// <param name="removeRowHandler">行削除ハンドラです。</param>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        public DefaultSheetColumnFactory(ISheetCellEditorFactory cellEditorFactory,
            ISheetRemoveRowHandler removeRowHandler,
            ISheetUndoHandler undoHandler = null)
        {
            _cellEditorFactory = cellEditorFactory;
            _removeRowHandler = removeRowHandler;
            _undoHandler = undoHandler;
        }

        /// <summary>
        /// Undo処理のハンドラを設定します。
        /// </summary>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        public void SetUndoHandler(ISheetUndoHandler undoHandler)
        {
            _undoHandler = undoHandler;
        }

        /// <summary>
        /// ツリービュー表示用の列実装を生成します。
        /// </summary>
        /// <typeparam name="TRowData">行データ型です。</typeparam>
        /// <returns>生成した列配列を返却します。</returns>
        public ISheetColumn[] CreateTreeViewColumns<TRowData>()
        {
            var members = GetCachedMembers<TRowData>();
            var columns = new List<ISheetColumn>(members.Length + 1);
            foreach (var member in members)
            {
                switch (member)
                {
                    case FieldInfo field:
                        columns.Add(new SheetFieldColumn(field, _cellEditorFactory.Create(field), _undoHandler));
                        continue;
                    case PropertyInfo property:
                        columns.Add(new SheetPropertyColumn(property, _cellEditorFactory.Create(property), _undoHandler));
                        break;
                }
            }

            // NOTE: 末尾に削除ボタン列を追加します。
            columns.Add(new SheetRemoveButtonColumn(_removeRowHandler));
            return columns.ToArray();
        }

        /// <summary>
        /// ヘッダー表示用の列定義を生成します。
        /// </summary>
        /// <typeparam name="TRowData">行データ型です。</typeparam>
        /// <returns>生成したヘッダー列定義配列を返却します。</returns>
        public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>()
        {
            var members = GetCachedMembers<TRowData>();
            var columns = new MultiColumnHeaderState.Column[members.Length + 1];
            for (var i = 0; i < members.Length; i++)
            {
                var member = members[i];
                var column = new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent(member.Name),
                    canSort = true,
                    allowToggleVisibility = true
                };
                ApplyWidthAttribute(member, column);
                columns[i] = column;
            }

            columns[members.Length] = RemoveButtonColumn;
            return columns;
        }

        private static MemberInfo[] GetCachedMembers<TRowData>()
        {
            var type = typeof(TRowData);
            if (MemberCache.TryGetValue(type, out var cached))
            {
                return cached;
            }

            var members = ComputeMembers(type)
                .Select((member, index) => (member, index))
                .OrderBy(entry => entry.member.GetCustomAttribute<SheetColumnOrderAttribute>()?.Order ?? int.MaxValue)
                .ThenBy(entry => entry.index)
                .Select(entry => entry.member)
                .ToArray();
            MemberCache[type] = members;
            return MemberCache[type];
        }

        private static IEnumerable<MemberInfo> ComputeMembers(Type type)
        {
            // NOTE: 型自体にフィールドを利用対象とする属性が付いている場合はそれを優先します。
            var fields = GetFields(type);
            if (fields.Length > 0)
            {
                return fields;
            }

            // NOTE: 型自体にプロパティを利用対象とする属性が付いている場合はそれを優先します。
            var properties = GetProperties(type);
            if (properties.Length > 0)
            {
                return properties;
            }

            // NOTE: 型自体に属性が付いていない場合はメンバー変数単位で利用対象を探して取得します。２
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

        private static void ApplyWidthAttribute(MemberInfo member, MultiColumnHeaderState.Column column)
        {
            var widthAttribute = member.GetCustomAttribute<SheetColumnWidthAttribute>();
            if (widthAttribute == null)
            {
                return;
            }

            column.width = widthAttribute.Width;
            if (widthAttribute.AutoResize)
            {
                column.autoResize = true;
                return;
            }

            column.minWidth = widthAttribute.Width;
            column.maxWidth = widthAttribute.Width;
            column.autoResize = false;
        }

        /// <summary>
        /// メンバーキャッシュをクリアします。
        /// </summary>
        public static void ClearCache()
        {
            MemberCache.Clear();
        }
    }
}
