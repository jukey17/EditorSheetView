using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="DefaultSheetColumnFactory"/> の列生成を検証するテストです。
    /// </summary>
    public sealed class DefaultSheetColumnFactoryTests
    {
        [SheetUseFields]
        private sealed class OrderedRowData
        {
            [SheetColumnOrder(1), SheetColumnWidth(200.0f)]
            public int Second;

            [SheetColumnOrder(0), SheetColumnWidth(120.0f, false)]
            public int First;

            public int Last;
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
        /// 列順序が属性の値に従って並び替わることを確認します。
        /// </summary>
        [Test]
        public void CreateMultiColumnHeaderStateColumns_OrdersByAttribute()
        {
            DefaultSheetColumnFactory.ClearCache();
            var factory = new DefaultSheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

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
            DefaultSheetColumnFactory.ClearCache();
            var factory = new DefaultSheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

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
    }
}
