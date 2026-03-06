using System;
using System.Collections.Generic;
using NUnit.Framework;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="JsonSheetUndoSerializer{TRowData}"/> の挙動を確認するテストです。
    /// </summary>
    public sealed class JsonSheetUndoSerializerTests
    {
        [Serializable]
        private sealed class RowData
        {
            public int id;
            public string name;
        }

        /// <summary>
        /// <c>null</c> 行一覧が空リストとして復元されることを確認します。
        /// </summary>
        [Test]
        public void Serialize_NullRows_DeserializesToEmptyList()
        {
            // Arrange: 準備します。
            var serializer = new JsonSheetUndoSerializer<RowData>();

            // Act: 実行します。
            var json = serializer.Serialize((IReadOnlyList<RowData>)null);
            var rows = serializer.Deserialize(json);

            // Assert: 検証します。
            Assert.That(rows, Is.Not.Null);
            Assert.That(rows, Is.Empty);
        }

        /// <summary>
        /// 空スナップショットの復元結果が空リストであることを確認します。
        /// </summary>
        [TestCase(null)]
        [TestCase("")]
        public void Deserialize_EmptySnapshot_ReturnsEmptyList(string snapshot)
        {
            // Arrange: 準備します。
            var serializer = new JsonSheetUndoSerializer<RowData>();

            // Act: 実行します。
            var rows = serializer.Deserialize(snapshot);

            // Assert: 検証します。
            Assert.That(rows, Is.Not.Null);
            Assert.That(rows, Is.Empty);
        }

        /// <summary>
        /// シリアライズとデシリアライズで内容が維持されることを確認します。
        /// </summary>
        [Test]
        public void Serialize_Deserialize_RoundTripsData()
        {
            // Arrange: 準備します。
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var original = new List<RowData>
            {
                new RowData { id = 1, name = "one" },
                new RowData { id = 2, name = "two" }
            };

            // Act: 実行します。
            var json = serializer.Serialize(original);
            var restored = serializer.Deserialize(json);

            // Assert: 検証します。
            Assert.That(restored, Has.Count.EqualTo(2));
            Assert.That(restored[0].id, Is.EqualTo(1));
            Assert.That(restored[0].name, Is.EqualTo("one"));
            Assert.That(restored[1].id, Is.EqualTo(2));
            Assert.That(restored[1].name, Is.EqualTo("two"));
        }
    }
}
