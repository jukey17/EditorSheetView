using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetRowContextMenuActions{TRowData}"/> の行操作を検証するテストです。
    /// </summary>
    public sealed class SheetRowContextMenuActionsTests
    {
        [Serializable]
        private sealed class RowData
        {
            public int Id;
            public string Name;
        }

        private sealed class TestActions : ISheetRowContextMenuActions
        {
            public int ReloadCount { get; private set; }
            public IList<int> Selection { get; private set; }

            public void SetSelection(IList<int> selection)
            {
                Selection = selection;
            }

            public void Reload()
            {
                ReloadCount++;
            }
        }

        private sealed class TestCloner : ISheetRowDataCloner<RowData>
        {
            public int CalledCount { get; private set; }

            public RowData Clone(RowData source)
            {
                CalledCount++;
                return new RowData
                {
                    Id = source.Id,
                    Name = source.Name
                };
            }
        }

        private sealed class FakeUndoHandler : ISheetUndoHandler
        {
            public int RecordCount { get; private set; }
            public int SnapshotCount { get; private set; }

            public void Record(string actionName)
            {
                RecordCount++;
            }

            public void CaptureSnapshot()
            {
                SnapshotCount++;
            }

            public void ApplySnapshot()
            {
            }

            public void Dispose()
            {
            }
        }

        [Test]
        public void CopyRows_ReturnsZero_WhenSelectionIsEmpty()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            var actions = CreateActions(store);

            // Act: 実行します。
            var copied = actions.CopyRows(Array.Empty<int>());

            // Assert: 検証します。
            Assert.That(copied, Is.Zero);
        }

        [Test]
        public void DuplicateSelectedRows_DuplicatesInDisplayOrder()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            store.AddRangeRowData(new[]
            {
                new RowData { Id = 1, Name = "one" },
                new RowData { Id = 2, Name = "two" },
                new RowData { Id = 3, Name = "three" }
            });
            var ids = store.GetRowIdArray();
            var testActions = new TestActions();
            var cloner = new TestCloner();
            var undoHandler = new FakeUndoHandler();
            var actions = new SheetRowContextMenuActions<RowData>(testActions, store, cloner, undoHandler);

            // Act: 実行します。
            actions.DuplicateSelectedRows(new[] { ids[0], ids[2] });

            // Assert: 検証します。
            Assert.That(store.RowCount, Is.EqualTo(5));
            Assert.That(store.GetRowData(0).Id, Is.EqualTo(1));
            Assert.That(store.GetRowData(1).Id, Is.EqualTo(1));
            Assert.That(store.GetRowData(2).Id, Is.EqualTo(2));
            Assert.That(store.GetRowData(3).Id, Is.EqualTo(3));
            Assert.That(store.GetRowData(4).Id, Is.EqualTo(3));
            Assert.That(cloner.CalledCount, Is.EqualTo(2));
            Assert.That(testActions.ReloadCount, Is.EqualTo(1));
            Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
            Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
        }

        [Test]
        public void CopyRows_ThenPasteRowsAtEnd_AppendsRowsAndSelectsPastedRows()
        {
            // Arrange: 準備します。
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var store = new SheetRowStore<RowData>();
                store.AddRangeRowData(new[]
                {
                    new RowData { Id = 1, Name = "one" },
                    new RowData { Id = 2, Name = "two" }
                });
                var ids = store.GetRowIdArray();
                var testActions = new TestActions();
                var cloner = new TestCloner();
                var undoHandler = new FakeUndoHandler();
                var actions = new SheetRowContextMenuActions<RowData>(testActions, store, cloner, undoHandler);
                var copied = actions.CopyRows(new[] { ids[0] });

                // Act: 実行します。
                var pasted = actions.PasteRowsAtEnd();

                // Assert: 検証します。
                Assert.That(copied, Is.EqualTo(1));
                Assert.That(pasted, Is.EqualTo(1));
                Assert.That(store.RowCount, Is.EqualTo(3));
                Assert.That(store.GetRowData(2).Id, Is.EqualTo(1));
                Assert.That(testActions.ReloadCount, Is.EqualTo(1));
                Assert.That(testActions.Selection, Is.Not.Null);
                Assert.That(testActions.Selection.Count, Is.EqualTo(1));
                Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
                Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        private static SheetRowContextMenuActions<RowData> CreateActions(SheetRowStore<RowData> store)
        {
            return new SheetRowContextMenuActions<RowData>(
                new TestActions(),
                store,
                new TestCloner(),
                new FakeUndoHandler());
        }
    }
}

