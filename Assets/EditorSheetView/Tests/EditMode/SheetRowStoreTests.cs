using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetRowStore{TRowData}"/> の内部状態管理を検証するテストです。
    /// </summary>
    public sealed class SheetRowStoreTests
    {
        private sealed class RowData
        {
            public int Id;
        }

        private sealed class TestLogHandler : ILogHandler
        {
            public int WarningCount { get; private set; }
            public int ErrorCount { get; private set; }

            public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
            {
                if (logType == LogType.Warning)
                {
                    WarningCount++;
                }

                if (logType == LogType.Error)
                {
                    ErrorCount++;
                }
            }

            public void LogException(System.Exception exception, UnityEngine.Object context)
            {
            }
        }

        [Test]
        public void SetRows_WithMatchingRowIds_UsesProvidedIds()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            var rows = new List<RowData> { new RowData { Id = 1 }, new RowData { Id = 2 } };
            var rowIds = new List<int> { 10, 20 };

            // Act: 実行します。
            store.SetRowDataList(rows, rowIds);
            var actual = store.GetRowIdArray();

            // Assert: 検証します。
            Assert.That(actual, Is.EqualTo(new[] { 10, 20 }));
        }

        [Test]
        public void SetRows_WithMismatchedRowIds_GeneratesIdsAndLogsWarning()
        {
            // Arrange: 準備します。
            var logHandler = new TestLogHandler();
            var logger = new Logger(logHandler) { logEnabled = true };
            var store = new SheetRowStore<RowData>(logger);
            var rows = new List<RowData> { new RowData { Id = 1 }, new RowData { Id = 2 } };

            // Act: 実行します。
            store.SetRowDataList(rows, new List<int> { 999 });

            // Assert: 検証します。
            Assert.That(store.GetRowIdArray(), Has.Length.EqualTo(2));
            Assert.That(logHandler.WarningCount, Is.EqualTo(1));
        }

        [Test]
        public void BuildIdLookup_WithDuplicateIds_LogsError()
        {
            // Arrange: 準備します。
            var logHandler = new TestLogHandler();
            var logger = new Logger(logHandler) { logEnabled = true };
            var store = new SheetRowStore<RowData>(logger);
            var rows = new List<RowData> { new RowData { Id = 1 }, new RowData { Id = 2 } };
            store.SetRowDataList(rows, new List<int> { 5, 5 });

            // Act: 実行します。
            store.BuildIdLookup();

            // Assert: 検証します。
            Assert.That(logHandler.ErrorCount, Is.EqualTo(1));
        }

        [Test]
        public void CollectIndicesByRowIds_ReturnsExistingOnly()
        {
            // Arrange: 準備します。
            var store = new SheetRowStore<RowData>();
            store.AddRangeRowData(new[] { new RowData { Id = 1 }, new RowData { Id = 2 }, new RowData { Id = 3 } });
            var ids = store.GetRowIdArray();

            // Act: 実行します。
            var indices = store.CollectIndicesByRowIds(new[] { ids[2], 999, ids[0] });

            // Assert: 検証します。
            Assert.That(indices, Is.EqualTo(new[] { 2, 0 }));
        }
    }
}

