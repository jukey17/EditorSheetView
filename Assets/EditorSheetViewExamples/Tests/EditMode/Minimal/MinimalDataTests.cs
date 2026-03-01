using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using NUnit.Framework;
using UnityEngine;

namespace EditorSheetViewExamples.Editor.Tests
{
    /// <summary>
    /// <see cref="MinimalData"/> の最小サンプル向け構成を検証するテストです。
    /// </summary>
    public sealed class MinimalDataTests
    {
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

        [Test]
        public void CreateMultiColumnHeaderStateColumns_ReturnsExpectedColumns()
        {
            // Arrange: 準備します。
            SheetColumnFactory.ClearCache();
            var factory = new SheetColumnFactory(new FakeCellEditorFactory(), new FakeRemoveRowHandler());

            // Act: 実行します。
            var columns = factory.CreateMultiColumnHeaderStateColumns<MinimalData>();

            // Assert: 検証します。
            Assert.That(columns.Length, Is.EqualTo(4));
            Assert.That(columns[0].headerContent.text, Is.EqualTo("id"));
            Assert.That(columns[1].headerContent.text, Is.EqualTo("value"));
            Assert.That(columns[2].headerContent.text, Is.EqualTo("check"));
            Assert.That(columns[3].headerContent.text, Is.Null.Or.Empty);
        }

        [Test]
        public void JsonSheetRowDataCloner_ClonesMinimalData()
        {
            // Arrange: 準備します。
            var source = new MinimalData(7, "sample", true);
            var cloner = new JsonSheetRowDataCloner<MinimalData>();

            // Act: 実行します。
            var clone = cloner.Clone(source);

            // Assert: 検証します。
            Assert.That(clone, Is.Not.Null);
            Assert.That(clone, Is.Not.SameAs(source));
            Assert.That(clone.Id, Is.EqualTo(source.Id));
            Assert.That(clone.Value, Is.EqualTo(source.Value));
            Assert.That(clone.Check, Is.EqualTo(source.Check));
        }
    }
}
