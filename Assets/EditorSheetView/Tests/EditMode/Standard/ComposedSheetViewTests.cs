using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Standard
{
    /// <summary>
    /// <see cref="ComposedSheetView{TRowData}"/> の状態復元を検証するテストです。
    /// </summary>
    public sealed class ComposedSheetViewTests
    {
        [Serializable]
        [SheetColumnTarget]
        private sealed class RowData
        {
            public int Id;
        }

        private sealed class TestRowDataFactory : ISheetRowDataFactory<RowData>
        {
            private int _nextId;

            public RowData CreateDefault()
            {
                return new RowData { Id = ++_nextId };
            }
        }

        /// <summary>
        /// LoadStateで既存のビューに状態が適用されることを確認します。
        /// </summary>
        [Test]
        public void LoadState_UpdatesExistingTreeView()
        {
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";
            var factory = new TestRowDataFactory();
            var sheetView = new ComposedSheetView<RowData>(factory, uniqueKey: uniqueKey);

            try
            {
                sheetView.LoadState();
                sheetView.AddRangeRows(new[]
                {
                    new RowData { Id = 1 },
                    new RowData { Id = 2 }
                });

                var treeView = GetTreeView(sheetView);
                var rowIds = treeView.GetRowIdArray();
                treeView.SetSelectionArray(new[] { rowIds[0] });

                sheetView.SaveState();

                treeView.SetSelectionArray(new[] { rowIds[1] });
                sheetView.LoadState();
                ApplyViewStateIfDirty(treeView);

                var selection = treeView.GetSelectionArray();
                Assert.That(selection, Is.EqualTo(new[] { rowIds[0] }));
            }
            finally
            {
                sheetView.Dispose();
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

        /// <summary>
        /// LoadStateでソート状態が行順へ反映されることを確認します。
        /// </summary>
        [Test]
        public void LoadState_RestoresSortOrder()
        {
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";
            var factory = new TestRowDataFactory();
            var sheetView = new ComposedSheetView<RowData>(factory, uniqueKey: uniqueKey);

            try
            {
                sheetView.LoadState();
                sheetView.AddRangeRows(new[]
                {
                    new RowData { Id = 2 },
                    new RowData { Id = 1 }
                });

                var treeView = GetTreeView(sheetView);
                var header = GetHeader(treeView);
                header.SetSorting(0, true);
                InvokeSortingChanged(treeView, header);

                sheetView.SaveState();

                treeView.SetRows(new List<RowData>
                {
                    new RowData { Id = 2 },
                    new RowData { Id = 1 }
                });

                sheetView.LoadState();
                ApplyViewStateIfDirty(treeView);

                Assert.That(treeView.GetRow(0).Id, Is.EqualTo(1));
                Assert.That(treeView.GetRow(1).Id, Is.EqualTo(2));
            }
            finally
            {
                sheetView.Dispose();
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

        private static SheetTreeView<RowData> GetTreeView(ComposedSheetView<RowData> sheetView)
        {
            // NOTE: 非公開フィールドにアクセスするためリフレクションを使います。
            var field = typeof(ComposedSheetView<RowData>).GetField(
                "_treeView",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (SheetTreeView<RowData>)field.GetValue(sheetView);
        }

        private static void ApplyViewStateIfDirty(SheetTreeView<RowData> treeView)
        {
            // NOTE: 非公開メソッドを呼び出すためリフレクションを使います。
            var method = typeof(SheetTreeView<RowData>).GetMethod(
                "ApplyViewStateIfDirty",
                BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(treeView, null);
        }

        private static MultiColumnHeader GetHeader(SheetTreeView<RowData> treeView)
        {
            // NOTE: Unity側の実装差分に備えてMultiColumnHeader型を探索します。
            var type = treeView.GetType();
            while (type != null)
            {
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                foreach (var field in fields)
                {
                    if (field.FieldType == typeof(MultiColumnHeader))
                    {
                        return (MultiColumnHeader)field.GetValue(treeView);
                    }
                }

                var property = type.GetProperty(
                    "multiColumnHeader",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (property != null && property.PropertyType == typeof(MultiColumnHeader))
                {
                    return (MultiColumnHeader)property.GetValue(treeView);
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException("MultiColumnHeaderの取得に失敗しました。");
        }

        private static void InvokeSortingChanged(SheetTreeView<RowData> treeView, MultiColumnHeader header)
        {
            // NOTE: 非公開メソッドを呼び出すためリフレクションを使います。
            var method = typeof(SheetTreeView<RowData>).GetMethod(
                "OnSortingChanged",
                BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(treeView, new object[] { header });
        }
    }
}
