using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetFieldColumn"/> と <see cref="SheetPropertyColumn"/> の挙動を検証するテストです。
    /// </summary>
    public sealed class SheetColumnsTests
    {
        private sealed class RowData
        {
            public int Number;
            public string Name;
            public int Prop { get; set; }
        }

        private sealed class ReadOnlyRowData
        {
            [SheetReadOnly]
            public int Number;
        }

        private sealed class ReadOnlyPropertyRowData
        {
            public int Number { get; }

            public ReadOnlyPropertyRowData(int number)
            {
                Number = number;
            }
        }

        private sealed class FakeCellEditor : ISheetCellEditor
        {
            private readonly object _next;
            private readonly bool _changed;

            public FakeCellEditor(object next, bool changed = true)
            {
                _next = next;
                _changed = changed;
            }

            public bool TryEdit(Rect rect, object current, out object next)
            {
                next = _next;
                return _changed;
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

        /// <summary>
        /// フィールド列が値更新とUndo記録を行うことを確認します。
        /// </summary>
        [Test]
        public void SheetFieldColumn_DrawCell_UpdatesValueAndUndo()
        {
            // Arrange: 準備します。
            var rowData = new RowData { Number = 1 };
            var field = typeof(RowData).GetField(nameof(RowData.Number), BindingFlags.Instance | BindingFlags.Public);
            var undo = new FakeUndoHandler();
            var column = new SheetFieldColumn(field, new FakeCellEditor(5), undo);

            // Act: 実行します。
            column.DrawCell(new Rect(), rowData);

            // Assert: 検証します。
            Assert.That(rowData.Number, Is.EqualTo(5));
            Assert.That(undo.RecordCount, Is.EqualTo(1));
            Assert.That(undo.SnapshotCount, Is.EqualTo(1));
        }

        /// <summary>
        /// プロパティ列が値更新とUndo記録を行うことを確認します。
        /// </summary>
        [Test]
        public void SheetPropertyColumn_DrawCell_UpdatesValueAndUndo()
        {
            // Arrange: 準備します。
            var rowData = new RowData { Prop = 3 };
            var property = typeof(RowData).GetProperty(nameof(RowData.Prop), BindingFlags.Instance | BindingFlags.Public);
            var undo = new FakeUndoHandler();
            var column = new SheetPropertyColumn(property, new FakeCellEditor(9), undo);

            // Act: 実行します。
            column.DrawCell(new Rect(), rowData);

            // Assert: 検証します。
            Assert.That(rowData.Prop, Is.EqualTo(9));
            Assert.That(undo.RecordCount, Is.EqualTo(1));
            Assert.That(undo.SnapshotCount, Is.EqualTo(1));
        }

        /// <summary>
        /// 比較対象に<c>null</c>が含まれる場合でも例外にならないことを確認します。
        /// </summary>
        [Test]
        public void SheetFieldColumn_Compare_HandlesNull()
        {
            // Arrange: 準備します。
            var rowA = new RowData { Name = null };
            var rowB = new RowData { Name = "b" };
            var field = typeof(RowData).GetField(nameof(RowData.Name), BindingFlags.Instance | BindingFlags.Public);
            var column = new SheetFieldColumn(field, new FakeCellEditor(null, changed: false));

            // Act: 実行します。
            var result = column.Compare(rowA, rowB);

            // Assert: 検証します。
            Assert.That(result, Is.LessThan(0));
        }

        /// <summary>
        /// 読み取り専用フィールドが値更新されないことを確認します。
        /// </summary>
        [Test]
        public void SheetFieldColumn_DrawCell_ReadOnly_DoesNotUpdateValue()
        {
            // Arrange: 準備します。
            var rowData = new ReadOnlyRowData { Number = 1 };
            var field = typeof(ReadOnlyRowData).GetField(nameof(ReadOnlyRowData.Number),
                BindingFlags.Instance | BindingFlags.Public);
            var undo = new FakeUndoHandler();
            var column = new SheetFieldColumn(field, new FakeCellEditor(5), undo);

            // Act: 実行します。
            column.DrawCell(new Rect(), rowData);

            // Assert: 検証します。
            Assert.That(rowData.Number, Is.EqualTo(1));
            Assert.That(undo.RecordCount, Is.EqualTo(0));
            Assert.That(undo.SnapshotCount, Is.EqualTo(0));
        }

        /// <summary>
        /// 書き込み不可プロパティが値更新されないことを確認します。
        /// </summary>
        [Test]
        public void SheetPropertyColumn_DrawCell_NoSetter_DoesNotUpdateValue()
        {
            // Arrange: 準備します。
            var rowData = new ReadOnlyPropertyRowData(2);
            var property = typeof(ReadOnlyPropertyRowData).GetProperty(nameof(ReadOnlyPropertyRowData.Number),
                BindingFlags.Instance | BindingFlags.Public);
            var undo = new FakeUndoHandler();
            var column = new SheetPropertyColumn(property, new FakeCellEditor(7), undo);

            // Act: 実行します。
            column.DrawCell(new Rect(), rowData);

            // Assert: 検証します。
            Assert.That(rowData.Number, Is.EqualTo(2));
            Assert.That(undo.RecordCount, Is.EqualTo(0));
            Assert.That(undo.SnapshotCount, Is.EqualTo(0));
        }

        /// <summary>
        /// 削除ボタン列の比較結果が常に同順位になることを確認します。
        /// </summary>
        [Test]
        public void SheetRemoveButtonColumn_Compare_AlwaysReturnsZero()
        {
            // Arrange: 準備します。
            var column = new SheetRemoveButtonColumn(new FakeRemoveRowHandler());

            // Act: 実行します。
            var result = column.Compare(new object(), new object());

            // Assert: 検証します。
            Assert.That(result, Is.Zero);
        }

        /// <summary>
        /// 比較不能な型は文字列表現で比較されることを確認します。
        /// </summary>
        [Test]
        public void SheetColumnsUtility_CompareValues_UsesStringFallback()
        {
            // Arrange: 準備します。
            var left = new NonComparableValue("a");
            var right = new NonComparableValue("b");

            // Act: 実行します。
            var result = SheetColumnsUtility.CompareValues(left, right);

            // Assert: 検証します。
            Assert.That(result, Is.LessThan(0));
        }

        private sealed class FakeRemoveRowHandler : ISheetRemoveRowHandler
        {
            public void OnRemove(object rowData)
            {
            }
        }

        private sealed class NonComparableValue
        {
            private readonly string _value;

            public NonComparableValue(string value)
            {
                _value = value;
            }

            public override string ToString()
            {
                return _value;
            }
        }
    }
}
