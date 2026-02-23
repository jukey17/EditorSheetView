using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// SheetCommandEventController のコマンド委譲とイベント消費を検証するテストです。
    /// </summary>
    public sealed class SheetCommandEventControllerTests
    {
        private sealed class TestActions : ISheetCommandEventActions
        {
            private readonly bool _hasFocus;
            private readonly IList<int> _selection;
            private readonly bool _canPaste;
            private readonly Action _copySelectedRows;
            private readonly Action _pasteRows;
            private readonly Action<IList<int>> _duplicateSelectedRows;
            private readonly Action _removeSelectedRows;

            public TestActions(
                bool hasFocus,
                IList<int> selection,
                bool canPaste,
                Action copySelectedRows,
                Action pasteRows,
                Action<IList<int>> duplicateSelectedRows,
                Action removeSelectedRows)
            {
                _hasFocus = hasFocus;
                _selection = selection;
                _canPaste = canPaste;
                _copySelectedRows = copySelectedRows;
                _pasteRows = pasteRows;
                _duplicateSelectedRows = duplicateSelectedRows;
                _removeSelectedRows = removeSelectedRows;
            }

            public bool HasFocus()
            {
                return _hasFocus;
            }

            public IList<int> GetSelection()
            {
                return _selection;
            }

            public bool CanPasteRowsFromClipboard()
            {
                return _canPaste;
            }

            public void CopySelectedRowsToClipboard()
            {
                _copySelectedRows();
            }

            public void PasteRowsFromClipboard()
            {
                _pasteRows();
            }

            public void DuplicateSelectedRows(IList<int> selection)
            {
                _duplicateSelectedRows(selection);
            }

            public void RemoveSelectedRows()
            {
                _removeSelectedRows();
            }
        }

        /// <summary>
        /// 実行可能な ValidateCommand が消費されることを確認します。
        /// </summary>
        [Test]
        public void ValidateCommand_UsesEvent_WhenCommandCanExecute()
        {
            // Arrange: 準備します。
            var controller = CreateController(
                hasFocus: true,
                selection: new List<int> { 10 });
            var currentEvent = new Event
            {
                type = EventType.ValidateCommand,
                commandName = "Copy"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(currentEvent.type, Is.EqualTo(EventType.Used));
        }

        /// <summary>
        /// 実行不可の ValidateCommand が未消費であることを確認します。
        /// </summary>
        [Test]
        public void ValidateCommand_DoesNotUseEvent_WhenCommandCannotExecute()
        {
            // Arrange: 準備します。
            var controller = CreateController(
                hasFocus: true,
                selection: new List<int>());
            var currentEvent = new Event
            {
                type = EventType.ValidateCommand,
                commandName = "Copy"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(currentEvent.type, Is.EqualTo(EventType.ValidateCommand));
        }

        /// <summary>
        /// ExecuteCommand の Copy が委譲されることを確認します。
        /// </summary>
        [Test]
        public void ExecuteCommand_InvokesCopyAction()
        {
            // Arrange: 準備します。
            var callCount = 0;
            var controller = CreateController(
                hasFocus: true,
                selection: new List<int> { 10 },
                copySelectedRows: () => callCount++);
            var currentEvent = new Event
            {
                type = EventType.ExecuteCommand,
                commandName = "Copy"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(callCount, Is.EqualTo(1));
            Assert.That(currentEvent.type, Is.EqualTo(EventType.Used));
        }

        /// <summary>
        /// ExecuteCommand の Paste が委譲されることを確認します。
        /// </summary>
        [Test]
        public void ExecuteCommand_InvokesPasteAction_WhenCanPaste()
        {
            // Arrange: 準備します。
            var callCount = 0;
            var controller = CreateController(
                hasFocus: true,
                selection: new List<int>(),
                canPaste: true,
                pasteRows: () => callCount++);
            var currentEvent = new Event
            {
                type = EventType.ExecuteCommand,
                commandName = "Paste"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(callCount, Is.EqualTo(1));
            Assert.That(currentEvent.type, Is.EqualTo(EventType.Used));
        }

        /// <summary>
        /// ExecuteCommand の Duplicate が現在選択を使って委譲されることを確認します。
        /// </summary>
        [Test]
        public void ExecuteCommand_InvokesDuplicateAction_WithCurrentSelection()
        {
            // Arrange: 準備します。
            IList<int> capturedSelection = null;
            var expectedSelection = new List<int> { 1, 3, 5 };
            var controller = CreateController(
                hasFocus: true,
                selection: expectedSelection,
                duplicateSelectedRows: selection => capturedSelection = selection);
            var currentEvent = new Event
            {
                type = EventType.ExecuteCommand,
                commandName = "Duplicate"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(capturedSelection, Is.Not.Null);
            Assert.That(capturedSelection.Count, Is.EqualTo(expectedSelection.Count));
            for (var i = 0; i < expectedSelection.Count; i++)
            {
                Assert.That(capturedSelection[i], Is.EqualTo(expectedSelection[i]));
            }

            Assert.That(currentEvent.type, Is.EqualTo(EventType.Used));
        }

        /// <summary>
        /// Delete系コマンドが削除処理に委譲されることを確認します。
        /// </summary>
        [TestCase("Delete")]
        [TestCase("SoftDelete")]
        public void ExecuteCommand_InvokesRemoveSelectedRows_ForDeleteCommands(string commandName)
        {
            // Arrange: 準備します。
            var callCount = 0;
            var controller = CreateController(
                hasFocus: true,
                selection: new List<int> { 2 },
                removeSelectedRows: () => callCount++);
            var currentEvent = new Event
            {
                type = EventType.ExecuteCommand,
                commandName = commandName
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(callCount, Is.EqualTo(1));
            Assert.That(currentEvent.type, Is.EqualTo(EventType.Used));
        }

        /// <summary>
        /// フォーカス外ではコマンドを実行しないことを確認します。
        /// </summary>
        [Test]
        public void Handle_DoesNotInvokeAction_WhenHasNoFocus()
        {
            // Arrange: 準備します。
            var callCount = 0;
            var controller = CreateController(
                hasFocus: false,
                selection: new List<int> { 1 },
                copySelectedRows: () => callCount++);
            var currentEvent = new Event
            {
                type = EventType.ExecuteCommand,
                commandName = "Copy"
            };

            // Act: 実行します。
            InvokeHandle(controller, currentEvent);

            // Assert: 検証します。
            Assert.That(callCount, Is.EqualTo(0));
            Assert.That(currentEvent.type, Is.EqualTo(EventType.ExecuteCommand));
        }

        /// <summary>
        /// 操作用adapterが未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenActionsIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetCommandEventController(null));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("actions"));
        }

        private static SheetCommandEventController CreateController(
            bool hasFocus,
            IList<int> selection,
            bool canPaste = false,
            Action copySelectedRows = null,
            Action pasteRows = null,
            Action<IList<int>> duplicateSelectedRows = null,
            Action removeSelectedRows = null)
        {
            var actions = new TestActions(
                hasFocus,
                selection,
                canPaste,
                copySelectedRows ?? (() => { }),
                pasteRows ?? (() => { }),
                duplicateSelectedRows ?? (_ => { }),
                removeSelectedRows ?? (() => { }));
            return new SheetCommandEventController(actions);
        }

        private static void InvokeHandle(SheetCommandEventController controller, Event currentEvent)
        {
            controller.Handle(currentEvent);
        }
    }
}
