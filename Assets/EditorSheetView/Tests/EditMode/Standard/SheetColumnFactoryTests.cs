using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Standard
{
    /// <summary>
    /// <see cref="SheetColumnFactory"/> の列生成仕様を検証するテストです。
    /// </summary>
    public sealed class SheetColumnFactoryTests
    {
        [SheetColumnTarget]
        private sealed class OrderedRowData
        {
            [SheetColumnOrder(1), SheetColumnWidth(200.0f)]
            public int Second;

            [SheetColumnOrder(0), SheetColumnWidth(120.0f, false)]
            public int First;

            public int Last;
        }

        [SheetColumnTarget(SheetColumnTargetType.Properties)]
        private sealed class PropertyRowData
        {
            public int IgnoredField;
            public int First { get; set; }
            public int Second { get; set; }
        }

        private sealed class MemberTargetRowData
        {
            [SheetColumnTarget, SheetColumnOrder(1)]
            public int Second;

            [SheetColumnTarget, SheetColumnOrder(0)]
            public int First;

            public int Ignored;
        }

        private sealed class FakeCellEditorFactory : ISheetCellEditorFactory
        {
            private readonly Func<MemberInfo, ISheetCellEditor> _creator;

            public FakeCellEditorFactory(Func<MemberInfo, ISheetCellEditor> creator = null)
            {
                _creator = creator ?? (_ => new FakeCellEditor(changed: false, next: null));
            }

            public ISheetCellEditor Create(MemberInfo member)
            {
                return _creator(member);
            }
        }

        private sealed class FakeCellEditor : ISheetCellEditor
        {
            private readonly bool _changed;
            private readonly object _next;

            public FakeCellEditor(bool changed, object next)
            {
                _changed = changed;
                _next = next;
            }

            public bool TryEdit(Rect rect, object current, out object next)
            {
                next = _next;
                return _changed;
            }
        }

        private sealed class FakeRemoveRowHandler : ISheetRemoveRowHandler
        {
            public int CallCount { get; private set; }

            public void OnRemove(object rowData)
            {
                CallCount++;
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
        public void Constructor_ThrowsArgumentNullException_WhenCellEditorFactoryIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(
                () => new SheetColumnFactory(null, new FakeRemoveRowHandler()));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("cellEditorFactory"));
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRemoveRowHandlerIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(
                () => new SheetColumnFactory(new FakeCellEditorFactory(), null));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("removeRowHandler"));
        }

        [Test]
        public void CreateTreeViewColumns_OrdersMembersAndAppendsRemoveColumn()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            // Act: 実行します。
            var columns = factory.CreateTreeViewColumns<OrderedRowData>();

            // Assert: 検証します。
            Assert.That(columns.Length, Is.EqualTo(4));
            Assert.That(columns[0], Is.TypeOf<SheetFieldColumn>());
            Assert.That(columns[1], Is.TypeOf<SheetFieldColumn>());
            Assert.That(columns[2], Is.TypeOf<SheetFieldColumn>());
            Assert.That(columns[3], Is.TypeOf<SheetRemoveButtonColumn>());
        }

        [Test]
        public void CreateTreeViewColumns_UsesPropertyColumn_WhenClassTargetsProperties()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            // Act: 実行します。
            var columns = factory.CreateTreeViewColumns<PropertyRowData>();

            // Assert: 検証します。
            Assert.That(columns[0], Is.TypeOf<SheetPropertyColumn>());
            Assert.That(columns[1], Is.TypeOf<SheetPropertyColumn>());
            Assert.That(columns[2], Is.TypeOf<SheetRemoveButtonColumn>());
        }

        [Test]
        public void CreateMultiColumnHeaderStateColumns_UsesMemberTargets()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            // Act: 実行します。
            var columns = factory.CreateMultiColumnHeaderStateColumns<MemberTargetRowData>();

            // Assert: 検証します。
            Assert.That(columns[0].headerContent.text, Is.EqualTo(nameof(MemberTargetRowData.First)));
            Assert.That(columns[1].headerContent.text, Is.EqualTo(nameof(MemberTargetRowData.Second)));
            Assert.That(columns.Length, Is.EqualTo(3));
        }

        [Test]
        public void CreateMultiColumnHeaderStateColumns_AppliesWidthAttribute()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            // Act: 実行します。
            var columns = factory.CreateMultiColumnHeaderStateColumns<OrderedRowData>();
            var fixedColumn = columns[0];
            var resizeColumn = columns[1];

            // Assert: 検証します。
            Assert.That(fixedColumn.width, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.minWidth, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.maxWidth, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.autoResize, Is.False);
            Assert.That(resizeColumn.width, Is.EqualTo(200.0f));
            Assert.That(resizeColumn.autoResize, Is.True);
        }

        [Test]
        public void SetUndoHandler_PropagatesToGeneratedColumns()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var removeHandler = new FakeRemoveRowHandler();
            var undoHandler = new FakeUndoHandler();
            var factory = new SheetColumnFactory(
                new FakeCellEditorFactory(_ => new FakeCellEditor(changed: true, next: 99)),
                removeHandler);
            factory.SetUndoHandler(undoHandler);
            var rowData = new OrderedRowData { First = 1 };

            // Act: 実行します。
            var columns = factory.CreateTreeViewColumns<OrderedRowData>();
            columns[0].DrawCell(new Rect(), rowData);

            // Assert: 検証します。
            Assert.That(rowData.First, Is.EqualTo(99));
            Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
            Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
        }
    }
}
