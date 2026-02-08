using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    public sealed class SheetUndoHandlerTests
    {
        [Serializable]
        private sealed class RowData
        {
            public int id;
            public string name;
        }

        [Test]
        public void CaptureSnapshot_AddsHistory()
        {
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };

            var handler = CreateHandler(buffer, serializer, () => rows);

            try
            {
                handler.CaptureSnapshot();

                Assert.That(buffer.Snapshots, Has.Count.EqualTo(1));
                Assert.That(buffer.Head, Is.EqualTo(0));
                Assert.That(buffer.Count, Is.EqualTo(1));
                Assert.That(buffer.CurrentIndex, Is.EqualTo(0));
            }
            finally
            {
                Undo.undoRedoPerformed -= handler.ApplySnapshot;
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        [Test]
        public void CaptureSnapshot_RespectsMaxHistory()
        {
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };

            var handler = CreateHandler(buffer, serializer, () => rows, maxHistory: 2);

            try
            {
                handler.CaptureSnapshot();
                rows = new List<RowData> { new RowData { id = 2, name = "two" } };
                handler.CaptureSnapshot();
                rows = new List<RowData> { new RowData { id = 3, name = "three" } };
                handler.CaptureSnapshot();

                Assert.That(buffer.Snapshots, Has.Count.EqualTo(2));
                Assert.That(buffer.Count, Is.EqualTo(2));
                Assert.That(buffer.Head, Is.EqualTo(0));
                Assert.That(buffer.CurrentIndex, Is.EqualTo(0));

                var restored = serializer.Deserialize(buffer.Snapshots[buffer.Head].rowsSnapshot);
                Assert.That(restored, Has.Count.EqualTo(1));
                Assert.That(restored[0].id, Is.EqualTo(3));
            }
            finally
            {
                Undo.undoRedoPerformed -= handler.ApplySnapshot;
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        [Test]
        public void ApplySnapshot_RestoresState()
        {
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };
            var search = "find";
            var sort = (col: 2, asc: false);
            var selection = new[] { 4, 5 };

            List<RowData> restoredRows = null;
            List<int> restoredRowIds = null;
            string restoredSearch = null;
            (int col, bool asc) restoredSort = default;
            int[] restoredSelection = null;
            var reloadCalled = false;

            var handler = new SheetUndoHandler<RowData>(
                buffer,
                serializer,
                () => rows,
                () => GetRowIds(rows),
                (list, rowIds) =>
                {
                    restoredRows = list;
                    restoredRowIds = rowIds;
                },
                () => search,
                value => restoredSearch = value,
                () => sort,
                (col, asc) => restoredSort = (col, asc),
                () => selection,
                value => restoredSelection = value,
                () => reloadCalled = true,
                maxHistory: 8);

            try
            {
                handler.CaptureSnapshot();

                rows = new List<RowData> { new RowData { id = 99, name = "changed" } };
                search = "changed";
                sort = (col: 0, asc: true);
                selection = new[] { 9 };

                handler.ApplySnapshot();

                Assert.That(restoredRows, Is.Not.Null);
                Assert.That(restoredRows, Has.Count.EqualTo(1));
                Assert.That(restoredRows[0].id, Is.EqualTo(1));
                Assert.That(restoredRowIds, Is.EquivalentTo(new[] { 1 }));
                Assert.That(restoredSearch, Is.EqualTo("find"));
                Assert.That(restoredSort, Is.EqualTo((2, false)));
                Assert.That(restoredSelection, Is.EqualTo(new[] { 4, 5 }));
                Assert.That(reloadCalled, Is.True);
            }
            finally
            {
                Undo.undoRedoPerformed -= handler.ApplySnapshot;
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        private static SheetUndoHandler<RowData> CreateHandler(
            SheetUndoBuffer buffer,
            JsonSheetUndoSerializer<RowData> serializer,
            Func<IReadOnlyList<RowData>> getRows,
            int maxHistory = 8)
        {
            return new SheetUndoHandler<RowData>(
                buffer,
                serializer,
                getRows,
                () => GetRowIds(getRows()),
                (_, _) => { },
                () => string.Empty,
                _ => { },
                () => (-1, true),
                (_, _) => { },
                () => Array.Empty<int>(),
                _ => { },
                () => { },
                maxHistory);
        }

        private static int[] GetRowIds(IReadOnlyList<RowData> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                return Array.Empty<int>();
            }

            var result = new int[rows.Count];
            for (var i = 0; i < rows.Count; i++)
            {
                result[i] = rows[i].id;
            }

            return result;
        }
    }
}
