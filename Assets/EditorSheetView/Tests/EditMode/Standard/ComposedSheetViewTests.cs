using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Shared;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Standard
{
    /// <summary>
    /// <see cref="ComposedSheetView{TRowData}"/> の標準構成統合を検証するテストです。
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
                _nextId++;
                return new RowData { Id = _nextId };
            }
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRowDataFactoryIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(() => new ComposedSheetView<RowData>(null));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("rowDataFactory"));
        }

        [Test]
        public void AddRangeRows_ToArray_RowCountReflectsCurrentRows()
        {
            // Arrange: 準備します。
            var uniqueKey = $"EditorSheetView.Tests.Standard.{Guid.NewGuid()}";
            var view = new ComposedSheetView<RowData>(new TestRowDataFactory(), uniqueKey: uniqueKey);

            try
            {
                // Act: 実行します。
                view.LoadState();
                view.AddRangeRowData(new[]
                {
                    new RowData { Id = 10 },
                    new RowData { Id = 20 }
                });
                var rows = view.ToArray();

                // Assert: 検証します。
                Assert.That(view.RowCount, Is.EqualTo(2));
                Assert.That(rows[0].Id, Is.EqualTo(10));
                Assert.That(rows[1].Id, Is.EqualTo(20));
            }
            finally
            {
                view.Dispose();
                DeleteStateKeys(uniqueKey);
            }
        }

        [Test]
        public void LoadState_RestoresSortOrder()
        {
            // Arrange: 準備します。
            var uniqueKey = $"EditorSheetView.Tests.Standard.{Guid.NewGuid()}";
            var view = new ComposedSheetView<RowData>(new TestRowDataFactory(), uniqueKey: uniqueKey);

            try
            {
                view.LoadState();
                view.AddRangeRowData(new[]
                {
                    new RowData { Id = 2 },
                    new RowData { Id = 1 }
                });
                var treeView = GetTreeView(view);
                var header = GetHeader(treeView);
                header.SetSorting(0, true);
                ReflectionTestHelper.InvokeMethod(treeView, "OnSortingChanged", header);
                view.SaveState();

                treeView.SetRowDataList(new List<RowData>
                {
                    new RowData { Id = 2 },
                    new RowData { Id = 1 }
                });

                // Act: 実行します。
                view.LoadState();
                ApplyViewStateIfDirty(treeView);

                // Assert: 検証します。
                Assert.That(treeView.GetRowData(0).Id, Is.EqualTo(1));
                Assert.That(treeView.GetRowData(1).Id, Is.EqualTo(2));
            }
            finally
            {
                view.Dispose();
                DeleteStateKeys(uniqueKey);
            }
        }

        [Test]
        public void SetSearchApis_BeforeTreeCreation_AreAppliedAfterLoadState()
        {
            // Arrange: 準備します。
            var uniqueKey = $"EditorSheetView.Tests.Standard.{Guid.NewGuid()}";
            var view = new ComposedSheetView<RowData>(new TestRowDataFactory(), uniqueKey: uniqueKey);

            try
            {
                view.SetSearchFilter((row, search) => row.Id.ToString().Contains(search));
                view.SetSearchTextProvider(row => $"Row:{row.Id}");

                // Act: 実行します。
                view.LoadState();
                var treeView = GetTreeView(view);
                var filter = ReflectionTestHelper.GetFieldValue<Func<RowData, string, bool>>(treeView, "_searchFilter");
                var provider = ReflectionTestHelper.GetFieldValue<Func<RowData, string>>(treeView, "_searchTextProvider");

                // Assert: 検証します。
                Assert.That(filter, Is.Not.Null);
                Assert.That(provider, Is.Not.Null);
            }
            finally
            {
                view.Dispose();
                DeleteStateKeys(uniqueKey);
            }
        }

        [Test]
        public void Dispose_AfterCall_PublicApisThrowObjectDisposedException()
        {
            // Arrange: 準備します。
            var uniqueKey = $"EditorSheetView.Tests.Standard.{Guid.NewGuid()}";
            var view = new ComposedSheetView<RowData>(new TestRowDataFactory(), uniqueKey: uniqueKey);
            view.Dispose();

            try
            {
                // Act/Assert: 実行結果を検証します。
                Assert.Throws<ObjectDisposedException>(() => view.SaveState());
                Assert.Throws<ObjectDisposedException>(() => view.LoadState());
                Assert.Throws<ObjectDisposedException>(() => { _ = view.RowCount; });
                Assert.Throws<ObjectDisposedException>(() => view.ToArray());
                Assert.Throws<ObjectDisposedException>(() => view.AddRangeRowData(new[] { new RowData { Id = 1 } }));
                Assert.Throws<ObjectDisposedException>(() => view.ClearRows());
                Assert.Throws<ObjectDisposedException>(() => view.SetSearchFilter((_, _) => true));
                Assert.Throws<ObjectDisposedException>(() => view.SetSearchTextProvider(_ => string.Empty));
                Assert.Throws<ObjectDisposedException>(() => view.Enable());
                Assert.Throws<ObjectDisposedException>(() => view.Disable());
                Assert.Throws<ObjectDisposedException>(() => view.Draw());
                Assert.DoesNotThrow(() => view.Dispose());
            }
            finally
            {
                DeleteStateKeys(uniqueKey);
            }
        }

        private static SheetTreeView<RowData> GetTreeView(ComposedSheetView<RowData> view)
        {
            return ReflectionTestHelper.GetFieldValue<SheetTreeView<RowData>>(view, "_treeView");
        }

        private static void ApplyViewStateIfDirty(SheetTreeView<RowData> treeView)
        {
            var controller = ReflectionTestHelper.GetFieldValue<object>(treeView, "_sortStateController");
            ReflectionTestHelper.InvokeMethod(controller, "ApplyViewStateIfDirty");
        }

        private static MultiColumnHeader GetHeader(SheetTreeView<RowData> treeView)
        {
            try
            {
                return ReflectionTestHelper.FindFieldValueByType<MultiColumnHeader>(treeView);
            }
            catch (InvalidOperationException)
            {
                return ReflectionTestHelper.GetPropertyValue<MultiColumnHeader>(treeView, "multiColumnHeader");
            }
        }

        private static void DeleteStateKeys(string uniqueKey)
        {
            EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
            EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
        }
    }
}

