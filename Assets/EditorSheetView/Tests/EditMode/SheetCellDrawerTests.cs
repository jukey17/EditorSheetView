using System;
using NUnit.Framework;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;
using Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Shared;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetCellDrawer"/> の例外ガード動作を検証するテストです。
    /// </summary>
    public sealed class SheetCellDrawerTests
    {
        private sealed class ToggleThrowingColumn : ISheetColumn
        {
            public bool ShouldThrow { get; set; } = true;

            public void DrawCell(Rect rect, object rowData)
            {
                if (ShouldThrow)
                {
                    throw new InvalidOperationException("fail");
                }
            }

            public int Compare(object a, object b)
            {
                return 0;
            }
        }

        private sealed class TestLogHandler : ILogHandler
        {
            public int ErrorCount { get; private set; }

            public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
            {
                if (logType == LogType.Error)
                {
                    ErrorCount++;
                }
            }

            public void LogException(Exception exception, UnityEngine.Object context)
            {
            }
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenColumnNameProviderIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetCellDrawer(null));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("columnNameProvider"));
        }

        [Test]
        public void DrawCellWithGuard_LogsOnlyOncePerCell_AndClearsAfterSuccess()
        {
            // Arrange: 準備します。
            var logHandler = new TestLogHandler();
            var logger = new Logger(logHandler) { logEnabled = true };
            var drawer = new SheetCellDrawer(_ => "Id", logger);
            var column = new ToggleThrowingColumn();

            // Act: 実行します。
            drawer.DrawCellWithGuard(new Rect(0, 0, 16, 16), rowId: 1, columnIndex: 0, column, rowData: new object());
            drawer.DrawCellWithGuard(new Rect(0, 0, 16, 16), rowId: 1, columnIndex: 0, column, rowData: new object());

            column.ShouldThrow = false;
            drawer.DrawCellWithGuard(new Rect(0, 0, 16, 16), rowId: 1, columnIndex: 0, column, rowData: new object());

            column.ShouldThrow = true;
            drawer.DrawCellWithGuard(new Rect(0, 0, 16, 16), rowId: 1, columnIndex: 0, column, rowData: new object());

            // Assert: 検証します。
            Assert.That(logHandler.ErrorCount, Is.EqualTo(2));
            Assert.That(GetLoggedCellErrorCount(drawer), Is.EqualTo(1));
        }

        private static int GetLoggedCellErrorCount(SheetCellDrawer drawer)
        {
            var loggedCellErrors = ReflectionTestHelper.GetFieldValue<object>(drawer, "_loggedCellErrors");
            return ReflectionTestHelper.GetPropertyValue<int>(loggedCellErrors, "Count");
        }
    }
}
