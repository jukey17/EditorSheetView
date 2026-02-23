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
        /// rowDataFactory が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRowDataFactoryIsNull()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new ComposedSheetView<RowData>(null));
            Assert.That(exception.ParamName, Is.EqualTo("rowDataFactory"));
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
                DeleteStateKeys(uniqueKey);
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
                DeleteStateKeys(uniqueKey);
            }
        }

        /// <summary>
        /// Dispose後に再利用できないことを確認します。
        /// </summary>
        [Test]
        public void Dispose_AfterCall_PublicApisThrowObjectDisposedException()
        {
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";
            var factory = new TestRowDataFactory();
            var sheetView = new ComposedSheetView<RowData>(factory, uniqueKey: uniqueKey);

            sheetView.Dispose();

            try
            {
                Assert.Throws<ObjectDisposedException>(() => sheetView.SaveState());
                Assert.Throws<ObjectDisposedException>(() => sheetView.LoadState());
                Assert.Throws<ObjectDisposedException>(() => { _ = sheetView.RowCount; });
                Assert.Throws<ObjectDisposedException>(() => sheetView.ToArray());
                Assert.Throws<ObjectDisposedException>(() => sheetView.AddRangeRows(new[] { new RowData { Id = 1 } }));
                Assert.Throws<ObjectDisposedException>(() => sheetView.ClearRows());
                Assert.Throws<ObjectDisposedException>(() => sheetView.SetSearchFilter((_, _) => true));
                Assert.Throws<ObjectDisposedException>(() => sheetView.SetSearchTextProvider(_ => string.Empty));
                Assert.Throws<ObjectDisposedException>(() => sheetView.Enable());
                Assert.Throws<ObjectDisposedException>(() => sheetView.Disable());
                Assert.Throws<ObjectDisposedException>(() => sheetView.Draw());

                Assert.DoesNotThrow(() => sheetView.Dispose());
            }
            finally
            {
                DeleteStateKeys(uniqueKey);
            }
        }

        /// <summary>
        /// Disable中でも状態更新でき、Enable後に状態が維持されることを確認します。
        /// </summary>
        [Test]
        public void Disable_Enable_AllowsUpdatesWhileDisabled()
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

                sheetView.Disable();
                Assert.DoesNotThrow(() => sheetView.Disable());

                sheetView.ClearRows(reload: false);
                sheetView.AddRangeRows(new[]
                {
                    new RowData { Id = 10 },
                    new RowData { Id = 20 }
                }, reload: false);
                sheetView.SetSearchFilter((row, search) => row.Id.ToString().Contains(search));
                sheetView.SetSearchTextProvider(row => $"Row:{row.Id}");

                Assert.That(sheetView.RowCount, Is.EqualTo(2));
                var rows = sheetView.ToArray();
                Assert.That(rows[0].Id, Is.EqualTo(10));
                Assert.That(rows[1].Id, Is.EqualTo(20));

                sheetView.Enable();
                Assert.DoesNotThrow(() => sheetView.Enable());

                var treeView = GetTreeView(sheetView);
                Assert.That(treeView, Is.Not.Null);
                Assert.That(GetPrivateField<Func<RowData, string, bool>>(treeView, "_searchFilter"), Is.Not.Null);
                Assert.That(GetPrivateField<Func<RowData, string>>(treeView, "_searchTextProvider"), Is.Not.Null);
                Assert.That(sheetView.RowCount, Is.EqualTo(2));
            }
            finally
            {
                sheetView.Dispose();
                DeleteStateKeys(uniqueKey);
            }
        }

        private static void DeleteStateKeys(string uniqueKey)
        {
            EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
            EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
        }

        private static SheetTreeView<RowData> GetTreeView(ComposedSheetView<RowData> sheetView)
        {
            // NOTE: 非公開フィールドにアクセスするためリフレクションを使います。
            var field = typeof(ComposedSheetView<RowData>).GetField(
                "_treeView",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (SheetTreeView<RowData>)field.GetValue(sheetView);
        }

        private static TField GetPrivateField<TField>(object target, string fieldName)
        {
            // NOTE: テスト時のみ非公開フィールドへアクセスします。
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field == null ? default(TField) : (TField)field.GetValue(target);
        }

        private static void ApplyViewStateIfDirty(SheetTreeView<RowData> treeView)
        {
            // NOTE: ApplyViewStateIfDirtyはSheetSortStateControllerへ移動したためフィールド経由で呼び出します。
            var field = typeof(SheetTreeView<RowData>).GetField(
                "_sortStateController",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null)
            {
                throw new InvalidOperationException("SheetTreeView._sortStateControllerの取得に失敗しました。");
            }

            var controller = field.GetValue(treeView);
            if (controller == null)
            {
                throw new InvalidOperationException("SheetSortStateControllerが未初期化です。");
            }

            var method = controller.GetType().GetMethod(
                "ApplyViewStateIfDirty",
                BindingFlags.Instance | BindingFlags.Public);
            if (method == null)
            {
                throw new InvalidOperationException("SheetSortStateController.ApplyViewStateIfDirtyの取得に失敗しました。");
            }

            method.Invoke(controller, null);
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
