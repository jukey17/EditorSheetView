using System;
using NUnit.Framework;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetSortStateController{TRowData}"/> のソート状態制御を検証するテストです。
    /// </summary>
    public sealed class SheetSortStateControllerTests
    {
        private sealed class RowData
        {
            public int Id;
        }

        private sealed class TestColumn : ISheetColumn
        {
            public void DrawCell(Rect rect, object rowData)
            {
            }

            public int Compare(object a, object b)
            {
                return ((RowData)a).Id.CompareTo(((RowData)b).Id);
            }
        }

        private sealed class TestActions : ISheetSortStateActions
        {
            public int ReloadCount { get; private set; }
            public int UpdateSelectionCount { get; private set; }

            public void Reload()
            {
                ReloadCount++;
            }

            public void UpdateSelection()
            {
                UpdateSelectionCount++;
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
        public void Constructor_ThrowsArgumentNullException_WhenActionsIsNull()
        {
            // Arrange: 準備します。
            var header = CreateHeader();
            var rowStore = new SheetRowStore<RowData>();

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetSortStateController<RowData>(
                null,
                header,
                new ISheetColumn[] { new TestColumn() },
                rowStore));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("actions"));
        }

        [Test]
        public void OnSortingChanged_SortsRowsAndRecordsUndo()
        {
            // Arrange: 準備します。
            var actions = new TestActions();
            var header = CreateHeader();
            var rowStore = new SheetRowStore<RowData>();
            rowStore.AddRangeRowData(new[] { new RowData { Id = 2 }, new RowData { Id = 1 } });
            var undoHandler = new FakeUndoHandler();
            var controller = new SheetSortStateController<RowData>(
                actions,
                header,
                new ISheetColumn[] { new TestColumn() },
                rowStore,
                undoHandler);
            header.SetSorting(0, sortAscending: true);

            // Act: 実行します。
            controller.OnSortingChanged(header);

            // Assert: 検証します。
            Assert.That(rowStore.GetRowData(0).Id, Is.EqualTo(1));
            Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
            Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
            Assert.That(actions.ReloadCount, Is.EqualTo(1));
        }

        [Test]
        public void MarkViewStateDirty_ApplyViewStateIfDirty_SortsRowsWithoutUndo()
        {
            // Arrange: 準備します。
            var actions = new TestActions();
            var header = CreateHeader();
            var rowStore = new SheetRowStore<RowData>();
            rowStore.AddRangeRowData(new[] { new RowData { Id = 3 }, new RowData { Id = 1 } });
            var undoHandler = new FakeUndoHandler();
            var controller = new SheetSortStateController<RowData>(
                actions,
                header,
                new ISheetColumn[] { new TestColumn() },
                rowStore,
                undoHandler);
            controller.SetSortState(0, ascending: true);
            controller.MarkViewStateDirty();

            // Act: 実行します。
            controller.ApplyViewStateIfDirty();

            // Assert: 検証します。
            Assert.That(rowStore.GetRowData(0).Id, Is.EqualTo(1));
            Assert.That(actions.ReloadCount, Is.EqualTo(1));
            Assert.That(actions.UpdateSelectionCount, Is.EqualTo(1));
            Assert.That(undoHandler.RecordCount, Is.EqualTo(0));
            Assert.That(undoHandler.SnapshotCount, Is.EqualTo(0));
        }

        [Test]
        public void SetSortState_WithInvalidIndex_ResetsSortState()
        {
            // Arrange: 準備します。
            var actions = new TestActions();
            var header = CreateHeader();
            var rowStore = new SheetRowStore<RowData>();
            var controller = new SheetSortStateController<RowData>(
                actions,
                header,
                new ISheetColumn[] { new TestColumn() },
                rowStore);

            // Act: 実行します。
            controller.SetSortState(-1, ascending: true);
            var sortState = controller.GetSortState();

            // Assert: 検証します。
            Assert.That(sortState.columnIndex, Is.EqualTo(-1));
            Assert.That(sortState.ascending, Is.True);
        }

        private static MultiColumnHeader CreateHeader()
        {
            var state = new MultiColumnHeaderState(new[]
            {
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Id"),
                    canSort = true
                }
            });
            return new MultiColumnHeader(state);
        }
    }
}

