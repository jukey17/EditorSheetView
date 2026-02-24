using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetUndoHandler{TRowData}"/> の履歴管理を検証するテストです。
    /// </summary>
    public sealed class SheetUndoHandlerTests
    {
        [Serializable]
        private sealed class RowData
        {
            public int id;
            public string name;
        }

        private sealed class TestUndoContext : ISheetUndoContext<RowData>
        {
            private readonly Func<SheetUndoState<RowData>> _captureState;
            private readonly Action<SheetUndoState<RowData>> _applyState;

            public TestUndoContext(
                Func<SheetUndoState<RowData>> captureState,
                Action<SheetUndoState<RowData>> applyState)
            {
                _captureState = captureState;
                _applyState = applyState;
            }

            public SheetUndoState<RowData> CaptureState()
            {
                return _captureState();
            }

            public void ApplyState(SheetUndoState<RowData> state)
            {
                _applyState(state);
            }
        }

        /// <summary>
        /// スナップショットが履歴として追加されることを確認します。
        /// </summary>
        [Test]
        public void CaptureSnapshot_AddsHistory()
        {
            // Arrange: 準備します。
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };

            var handler = CreateHandler(buffer, serializer, () => rows);

            try
            {
                // Act: 実行します。
                handler.CaptureSnapshot();

                // Assert: 検証します。
                Assert.That(buffer.Snapshots, Has.Count.EqualTo(1));
                Assert.That(buffer.Head, Is.EqualTo(0));
                Assert.That(buffer.Count, Is.EqualTo(1));
                Assert.That(buffer.CurrentIndex, Is.EqualTo(0));
            }
            finally
            {
                // NOTE: Undoイベントとバッファを解放して副作用を残さないようにします。
                handler.Dispose();
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        /// <summary>
        /// 履歴上限を超えた場合にリングバッファとして保持されることを確認します。
        /// </summary>
        [Test]
        public void CaptureSnapshot_RespectsMaxHistory()
        {
            // Arrange: 準備します。
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };

            var handler = CreateHandler(buffer, serializer, () => rows, maxHistory: 2);

            try
            {
                // Act: 実行します。
                handler.CaptureSnapshot();
                rows = new List<RowData> { new RowData { id = 2, name = "two" } };
                handler.CaptureSnapshot();
                rows = new List<RowData> { new RowData { id = 3, name = "three" } };
                handler.CaptureSnapshot();

                // Assert: 検証します。
                Assert.That(buffer.Snapshots, Has.Count.EqualTo(2));
                Assert.That(buffer.Count, Is.EqualTo(2));
                Assert.That(buffer.Head, Is.EqualTo(0));
                Assert.That(buffer.CurrentIndex, Is.EqualTo(0));

                var restored = serializer.Deserialize(buffer.Snapshots[buffer.Head].rowDataSnapshot);
                Assert.That(restored, Has.Count.EqualTo(1));
                Assert.That(restored[0].id, Is.EqualTo(3));
            }
            finally
            {
                // NOTE: Undoイベントとバッファを解放して副作用を残さないようにします。
                handler.Dispose();
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        /// <summary>
        /// 保存された状態がUndo適用時に復元されることを確認します。
        /// </summary>
        [Test]
        public void ApplySnapshot_RestoresState()
        {
            // Arrange: 準備します。
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var rows = new List<RowData> { new RowData { id = 1, name = "one" } };
            var search = "find";
            var sort = (col: 2, asc: false);
            var selection = new[] { 4, 5 };

            List<RowData> restoredRows = null;
            int[] restoredRowIds = null;
            string restoredSearch = null;
            (int col, bool asc) restoredSort = default;
            int[] restoredSelection = null;
            var reloadCalled = false;

            var context = new TestUndoContext(
                () =>
                {
                    var rowList = new List<RowData>(rows);
                    return new SheetUndoState<RowData>(
                        rowList,
                        GetRowIds(rows),
                        search,
                        sort.col,
                        sort.asc,
                        selection);
                },
                state =>
                {
                    restoredRows = state.RowDataList;
                    restoredRowIds = state.RowIds;
                    restoredSearch = state.SearchString;
                    restoredSort = (state.SortedColumnIndex, state.SortAscending);
                    restoredSelection = state.Selection;
                    reloadCalled = true;
                });

            var handler = new SheetUndoHandler<RowData>(
                buffer,
                serializer,
                context,
                maxHistory: 8);

            try
            {
                handler.CaptureSnapshot();

                rows = new List<RowData> { new RowData { id = 99, name = "changed" } };
                search = "changed";
                sort = (col: 0, asc: true);
                selection = new[] { 9 };

                // Act: 実行します。
                handler.ApplySnapshot();

                // Assert: 検証します。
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
                // NOTE: Undoイベントとバッファを解放して副作用を残さないようにします。
                handler.Dispose();
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        /// <summary>
        /// Disposeが複数回呼び出されても例外にならないことを確認します。
        /// </summary>
        [Test]
        public void Dispose_CanBeCalledMultipleTimes()
        {
            // Arrange: 準備します。
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var serializer = new JsonSheetUndoSerializer<RowData>();
            var handler = CreateHandler(buffer, serializer, () => Array.Empty<RowData>());

            try
            {
                // Act: 実行します。
                handler.Dispose();
                handler.Dispose();
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        /// <summary>
        /// 依存が不足している場合にスナップショット処理が安全に無視されることを確認します。
        /// </summary>
        [Test]
        public void CaptureSnapshot_DoesNothing_WhenDependenciesAreNull()
        {
            // Arrange: 準備します。
            var buffer = ScriptableObject.CreateInstance<SheetUndoBuffer>();
            var handler = new SheetUndoHandler<RowData>(
                buffer,
                serializer: null,
                context: null,
                maxHistory: 8);

            try
            {
                // Act: 実行します。
                handler.CaptureSnapshot();
                handler.ApplySnapshot();

                // Assert: 検証します。
                Assert.That(buffer.Snapshots, Is.Empty);
                Assert.That(buffer.Count, Is.EqualTo(0));
            }
            finally
            {
                handler.Dispose();
                UnityEngine.Object.DestroyImmediate(buffer);
            }
        }

        private static SheetUndoHandler<RowData> CreateHandler(
            SheetUndoBuffer buffer,
            JsonSheetUndoSerializer<RowData> serializer,
            Func<IReadOnlyList<RowData>> getRows,
            int maxHistory = 8)
        {
            var context = new TestUndoContext(
                () =>
                {
                    var rows = getRows() ?? Array.Empty<RowData>();
                    var rowList = new List<RowData>(rows);
                    return new SheetUndoState<RowData>(
                        rowList,
                        GetRowIds(rows),
                        string.Empty,
                        -1,
                        true,
                        Array.Empty<int>());
                },
                _ => { });

            return new SheetUndoHandler<RowData>(
                buffer,
                serializer,
                context,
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
