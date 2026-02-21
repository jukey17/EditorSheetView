using System;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Standard
{
    /// <summary>
    /// <see cref="SheetColumnFactory"/> の列生成を検証するテストです。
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

            [SheetColumnOrder(1)]
            public int Second { get; }

            [SheetColumnOrder(0)]
            public int First { get; }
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
            public ISheetCellEditor Create(System.Reflection.MemberInfo member)
            {
                return new FakeCellEditor();
            }
        }

        private sealed class FakeCellEditor : ISheetCellEditor
        {
            public bool TryEdit(Rect rect, object current, out object next)
            {
                next = current;
                return false;
            }
        }

        private sealed class FakeRemoveRowHandler : ISheetRemoveRowHandler
        {
            public void OnRemove(object rowData)
            {
            }
        }

        /// <summary>
        /// cellEditorFactory が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenCellEditorFactoryIsNull()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => new SheetColumnFactory(null, new FakeRemoveRowHandler()));

            Assert.That(exception.ParamName, Is.EqualTo("cellEditorFactory"));
        }

        /// <summary>
        /// removeRowHandler が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRemoveRowHandlerIsNull()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => new SheetColumnFactory(new FakeCellEditorFactory(), null));

            Assert.That(exception.ParamName, Is.EqualTo("removeRowHandler"));
        }

        /// <summary>
        /// 列順序が属性の値に従って並び替わることを確認します。
        /// </summary>
        [Test]
        public void CreateMultiColumnHeaderStateColumns_OrdersByAttribute()
        {
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            var columns = factory.CreateMultiColumnHeaderStateColumns<OrderedRowData>();

            Assert.That(columns[0].headerContent.text, Is.EqualTo(nameof(OrderedRowData.First)));
            Assert.That(columns[1].headerContent.text, Is.EqualTo(nameof(OrderedRowData.Second)));
            Assert.That(columns[2].headerContent.text, Is.EqualTo(nameof(OrderedRowData.Last)));
        }

        /// <summary>
        /// 列幅属性の設定がヘッダー定義に反映されることを確認します。
        /// </summary>
        [Test]
        public void CreateMultiColumnHeaderStateColumns_AppliesWidthAttribute()
        {
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            var columns = factory.CreateMultiColumnHeaderStateColumns<OrderedRowData>();
            var fixedColumn = columns[0];
            var initialColumn = columns[1];

            Assert.That(fixedColumn.width, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.minWidth, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.maxWidth, Is.EqualTo(120.0f));
            Assert.That(fixedColumn.autoResize, Is.False);

            Assert.That(initialColumn.width, Is.EqualTo(200.0f));
            Assert.That(initialColumn.autoResize, Is.True);
        }

        /// <summary>
        /// クラス指定時にプロパティが対象になることを確認します。
        /// </summary>
        [Test]
        public void CreateMultiColumnHeaderStateColumns_UsesClassTargetTypeProperties()
        {
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            var columns = factory.CreateMultiColumnHeaderStateColumns<PropertyRowData>();

            Assert.That(columns[0].headerContent.text, Is.EqualTo(nameof(PropertyRowData.First)));
            Assert.That(columns[1].headerContent.text, Is.EqualTo(nameof(PropertyRowData.Second)));
            Assert.That(columns.Length, Is.EqualTo(3));
        }

        /// <summary>
        /// メンバー指定時に対象メンバーのみが列になることを確認します。
        /// </summary>
        [Test]
        public void CreateMultiColumnHeaderStateColumns_UsesMemberTargets()
        {
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            var columns = factory.CreateMultiColumnHeaderStateColumns<MemberTargetRowData>();

            Assert.That(columns[0].headerContent.text, Is.EqualTo(nameof(MemberTargetRowData.First)));
            Assert.That(columns[1].headerContent.text, Is.EqualTo(nameof(MemberTargetRowData.Second)));
            Assert.That(columns.Length, Is.EqualTo(3));
        }
    }
}
