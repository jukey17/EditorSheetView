using System;
using System.Collections.Generic;
using NUnit.Framework;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetContextMenuController{TRowData}"/> の基本動作を検証するテストです。
    /// </summary>
    public sealed class SheetContextMenuControllerTests
    {
        private sealed class RowData
        {
            public int Id;
        }

        private sealed class TestActions : ISheetContextMenuActions
        {
            public IList<int> Selection { get; set; } = new List<int>();
            public int RemoveSelectedRowsCount { get; private set; }

            public IList<int> GetSelection()
            {
                return Selection;
            }

            public void RemoveSelectedRows()
            {
                RemoveSelectedRowsCount++;
            }
        }

        private sealed class TestRowContextActions : ISheetRowContextMenuActions
        {
            public IList<int> Selection { get; private set; }
            public int ReloadCount { get; private set; }

            public void SetSelection(IList<int> selection)
            {
                Selection = selection;
            }

            public void Reload()
            {
                ReloadCount++;
            }
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenActionsIsNull()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            var rowContextActions = new SheetRowContextMenuActions<RowData>(
                new TestRowContextActions(),
                store,
                new JsonSheetRowDataCloner<RowData>());

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentNullException>(() =>
                new SheetContextMenuController<RowData>(null, store, rowContextActions));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("actions"));
        }

        [Test]
        public void ShowForRow_DoesNothing_WhenRowIdIsNotFound()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            store.AddRowData(new RowData { Id = 1 });
            var actions = new TestActions();
            var rowContextActions = new SheetRowContextMenuActions<RowData>(
                new TestRowContextActions(),
                store,
                new JsonSheetRowDataCloner<RowData>());
            var controller = new SheetContextMenuController<RowData>(actions, store, rowContextActions);

            // Act/Assert: 実行結果を検証します。
            Assert.DoesNotThrow(() => controller.ShowForRow(id: 999));
            Assert.That(actions.RemoveSelectedRowsCount, Is.EqualTo(0));
        }
    }
}

