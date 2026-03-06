using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;
using Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Shared;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetTreeView{TRowData}"/> の公開API契約を検証するテストです。
    /// </summary>
    public sealed class SheetTreeViewTests
    {
        private static readonly ILogger NoOpLogger = new Logger(new NoOpLogHandler())
        {
            logEnabled = true,
            filterLogType = LogType.Log
        };

        [Serializable]
        private sealed class RowData
        {
            public int Id;
            public string Name;

            public override string ToString()
            {
                return Name ?? string.Empty;
            }
        }

        private sealed class TestColumn : ISheetColumn
        {
            private readonly Func<object, object, int> _compare;

            public TestColumn(Func<object, object, int> compare)
            {
                _compare = compare;
            }

            public void DrawCell(Rect rect, object rowData)
            {
            }

            public int Compare(object a, object b)
            {
                return _compare(a, b);
            }
        }

        private sealed class TestColumnFactory : ISheetColumnFactory
        {
            private readonly ISheetColumn[] _columns;
            private readonly MultiColumnHeaderState.Column[] _headers;

            public TestColumnFactory(ISheetColumn[] columns)
            {
                _columns = columns;
                _headers = new MultiColumnHeaderState.Column[columns.Length];
                for (var i = 0; i < columns.Length; i++)
                {
                    _headers[i] = new MultiColumnHeaderState.Column
                    {
                        headerContent = new GUIContent($"Col{i}"),
                        canSort = true
                    };
                }
            }

            public ISheetColumn[] CreateTreeViewColumns<TRowData>()
            {
                return _columns;
            }

            public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>()
            {
                return _headers;
            }
        }

        private sealed class TestRowDataCloner : ISheetRowDataCloner<RowData>
        {
            public RowData Clone(RowData source)
            {
                return new RowData { Id = source.Id, Name = source.Name };
            }
        }

        private sealed class TestTreeViewState : ISheetTreeViewState
        {
            public TreeViewState<int> TreeViewState { get; }
            public MultiColumnHeaderState ColumnHeaderState { get; }

            public TestTreeViewState(TreeViewState<int> treeViewState, MultiColumnHeaderState columnHeaderState)
            {
                TreeViewState = treeViewState;
                ColumnHeaderState = columnHeaderState;
            }
        }

        private sealed class FakeUndoHandler : ISheetUndoHandler
        {
            public int RecordCount { get; private set; }
            public int SnapshotCount { get; private set; }
            public List<string> ActionNames { get; } = new();

            public void Record(string actionName)
            {
                RecordCount++;
                ActionNames.Add(actionName);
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

        private sealed class NoOpLogHandler : ILogHandler
        {
            public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
            {
            }

            public void LogException(Exception exception, UnityEngine.Object context)
            {
            }
        }

        [Test]
        public void AddRemoveClear_ModifiesRows()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();

            // Act: 実行します。
            tree.AddRowData(new RowData { Id = 1, Name = "one" });
            tree.AddRowData(new RowData { Id = 2, Name = "two" });
            tree.RemoveRowData(tree.GetRowData(0));
            tree.ClearRows();

            // Assert: 検証します。
            Assert.That(tree.RowCount, Is.EqualTo(0));
        }

        [Test]
        public void RemoveSelectedRows_RemovesSelection()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRangeRowData(new[]
            {
                new RowData { Id = 10, Name = "one" },
                new RowData { Id = 20, Name = "two" },
                new RowData { Id = 30, Name = "three" }
            });
            var rowIds = tree.GetRowIdArray();
            tree.SetSelectionArray(new[] { rowIds[1] });

            // Act: 実行します。
            var removed = tree.RemoveSelectedRows();

            // Assert: 検証します。
            Assert.That(removed, Is.EqualTo(1));
            Assert.That(tree.RowCount, Is.EqualTo(2));
            Assert.That(tree.GetRowData(0).Id, Is.EqualTo(10));
            Assert.That(tree.GetRowData(1).Id, Is.EqualTo(30));
            Assert.That(tree.GetSelectionArray(), Is.Empty);
        }

        [Test]
        public void SearchFilter_UsesCustomPredicate()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRangeRowData(new[]
            {
                new RowData { Id = 1, Name = "alpha" },
                new RowData { Id = 2, Name = "beta" }
            });
            tree.SetSearchFilter((row, text) => row.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase));
            tree.searchString = "a";

            // Act: 実行します。
            var root = BuildRoot(tree);

            // Assert: 検証します。
            Assert.That(root.children, Has.Count.EqualTo(1));
        }

        [Test]
        public void SearchTextProvider_UsesProvidedText()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRangeRowData(new[]
            {
                new RowData { Id = 1, Name = "alpha" },
                new RowData { Id = 2, Name = "beta" }
            });
            tree.SetSearchTextProvider(row => $"{row.Name}_x");
            tree.searchString = "x";

            // Act: 実行します。
            var root = BuildRoot(tree);

            // Assert: 検証します。
            Assert.That(root.children, Has.Count.EqualTo(2));
        }

        [Test]
        public void SetSortState_MarkDirty_ApplysSortOrder()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRangeRowData(new[]
            {
                new RowData { Id = 2, Name = "two" },
                new RowData { Id = 1, Name = "one" }
            });
            tree.SetSortState(0, ascending: true);
            tree.MarkViewStateDirty();

            // Act: 実行します。
            ApplyViewStateIfDirty(tree);

            // Assert: 検証します。
            Assert.That(tree.GetRowData(0).Id, Is.EqualTo(1));
            Assert.That(tree.GetRowData(1).Id, Is.EqualTo(2));
        }

        [Test]
        public void GetSelectionArray_RoundTripsBySetSelectionArray()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRangeRowData(new[]
            {
                new RowData { Id = 1, Name = "one" },
                new RowData { Id = 2, Name = "two" }
            });
            var rowIds = tree.GetRowIdArray();

            // Act: 実行します。
            tree.SetSelectionArray(new[] { rowIds[0], rowIds[1] });
            var selection = tree.GetSelectionArray();

            // Assert: 検証します。
            Assert.That(selection, Is.EqualTo(new[] { rowIds[0], rowIds[1] }));
        }

        [Test]
        public void SetRows_WithRowIds_PreservesIds()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            var rows = new List<RowData>
            {
                new RowData { Id = 10, Name = "ten" },
                new RowData { Id = 20, Name = "twenty" }
            };
            var rowIds = new List<int> { 100, 200 };

            // Act: 実行します。
            tree.SetRowDataList(rows, rowIds);
            var actual = tree.GetRowIdArray();

            // Assert: 検証します。
            Assert.That(actual, Is.EqualTo(new[] { 100, 200 }));
        }

        [Test]
        public void CopyPasteRows_PreservesCountAndUndoSnapshot()
        {
            // Arrange: 準備します。
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            var undoHandler = new FakeUndoHandler();
            try
            {
                var tree = CreateTreeView(undoHandler: undoHandler);
                tree.SetRowDataList(new List<RowData>
                {
                    new RowData { Id = 1, Name = "one" },
                    new RowData { Id = 2, Name = "two" }
                });
                var rowIds = tree.GetRowIdArray();
                tree.SetSelectionArray(new[] { rowIds[0] });

                // Act: 実行します。
                var copiedCount = tree.CopySelectedRowsToClipboard();
                var pastedCount = tree.PasteRowsFromClipboard();

                // Assert: 検証します。
                Assert.That(copiedCount, Is.EqualTo(1));
                Assert.That(pastedCount, Is.EqualTo(1));
                Assert.That(tree.RowCount, Is.EqualTo(3));
                Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
                Assert.That(undoHandler.ActionNames[0], Is.EqualTo("Paste"));
                Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        [Test]
        public void CanPasteRowsFromClipboard_ReturnsFalse_WhenClipboardIsInvalid()
        {
            // Arrange: 準備します。
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var tree = CreateTreeView();
                EditorGUIUtility.systemCopyBuffer = "invalid-json";

                // Act: 実行します。
                var canPaste = tree.CanPasteRowsFromClipboard();

                // Assert: 検証します。
                Assert.That(canPaste, Is.False);
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenTreeViewStateIsNull()
        {
            // Arrange: 準備します。
            var factory = CreateFactory();

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                treeViewState: null,
                factory,
                undoHandler: null,
                new TestRowDataCloner(),
                NoOpLogger));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("treeViewState"));
        }

        [Test]
        public void Constructor_ThrowsArgumentException_WhenTreeViewStateHasNullTreeViewState()
        {
            // Arrange: 準備します。
            var factory = CreateFactory();
            var state = new TestTreeViewState(
                treeViewState: null,
                new MultiColumnHeaderState(factory.CreateMultiColumnHeaderStateColumns<RowData>()));

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentException>(() => new SheetTreeView<RowData>(
                state,
                factory,
                undoHandler: null,
                new TestRowDataCloner(),
                NoOpLogger));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("treeViewState"));
        }

        [Test]
        public void Constructor_ThrowsArgumentException_WhenColumnHeaderStateIsNull()
        {
            // Arrange: 準備します。
            var factory = CreateFactory();
            var state = new TestTreeViewState(new TreeViewState<int>(), columnHeaderState: null);

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentException>(() => new SheetTreeView<RowData>(
                state,
                factory,
                undoHandler: null,
                new TestRowDataCloner(),
                NoOpLogger));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("treeViewState"));
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenColumnFactoryIsNull()
        {
            // Arrange: 準備します。
            var state = new TestTreeViewState(
                new TreeViewState<int>(),
                new MultiColumnHeaderState(CreateFactory().CreateMultiColumnHeaderStateColumns<RowData>()));

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                state,
                columnFactory: null,
                undoHandler: null,
                new TestRowDataCloner(),
                NoOpLogger));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("columnFactory"));
        }

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRowDataClonerIsNull()
        {
            // Arrange: 準備します。
            var factory = CreateFactory();
            var state = new TestTreeViewState(
                new TreeViewState<int>(),
                new MultiColumnHeaderState(factory.CreateMultiColumnHeaderStateColumns<RowData>()));

            // Act: 実行します。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                state,
                factory,
                undoHandler: null,
                rowDataCloner: null,
                NoOpLogger));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("rowDataCloner"));
        }

        [Test]
        public void VisibleColumnsChanged_RaisesEvent()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            var callCount = 0;
            tree.VisibleColumnsChanged += () => callCount++;
            var header = GetHeader(tree);

            // Act: 実行します。
            InvokeOnVisibleColumnsChanged(tree, header);

            // Assert: 検証します。
            Assert.That(callCount, Is.EqualTo(1));
        }

        [Test]
        public void BuildRoot_ReusesRowItem_WhenRowIdIsSame()
        {
            // Arrange: 準備します。
            var tree = CreateTreeView();
            tree.AddRowData(new RowData { Id = 1, Name = "before" });
            var rowId = tree.GetRowIdArray()[0];

            var firstRoot = BuildRoot(tree);
            var firstItem = firstRoot.children[0];

            tree.SetRowDataList(
                new List<RowData> { new RowData { Id = 1, Name = "after" } },
                new List<int> { rowId });

            // Act: 実行します。
            var secondRoot = BuildRoot(tree);
            var secondItem = secondRoot.children[0];

            // Assert: 検証します。
            Assert.That(secondItem, Is.SameAs(firstItem));
            Assert.That(secondItem.displayName, Is.EqualTo("after"));
        }

        private static SheetTreeView<RowData> CreateTreeView(ISheetUndoHandler undoHandler = null)
        {
            var factory = CreateFactory();
            var treeViewState = new TestTreeViewState(
                new TreeViewState<int>(),
                new MultiColumnHeaderState(factory.CreateMultiColumnHeaderStateColumns<RowData>()));

            return new SheetTreeView<RowData>(
                treeViewState,
                factory,
                undoHandler,
                new TestRowDataCloner(),
                NoOpLogger);
        }

        private static TestColumnFactory CreateFactory()
        {
            var columns = new ISheetColumn[]
            {
                new TestColumn((a, b) => ((RowData)a).Id.CompareTo(((RowData)b).Id))
            };
            return new TestColumnFactory(columns);
        }

        private static TreeViewItem<int> BuildRoot(SheetTreeView<RowData> tree)
        {
            return (TreeViewItem<int>)ReflectionTestHelper.InvokeMethod(tree, "BuildRoot");
        }

        private static MultiColumnHeader GetHeader(SheetTreeView<RowData> tree)
        {
            try
            {
                return ReflectionTestHelper.FindFieldValueByType<MultiColumnHeader>(tree);
            }
            catch (InvalidOperationException)
            {
                return ReflectionTestHelper.GetPropertyValue<MultiColumnHeader>(tree, "multiColumnHeader");
            }
        }

        private static void ApplyViewStateIfDirty(SheetTreeView<RowData> tree)
        {
            var controller = ReflectionTestHelper.GetFieldValue<object>(tree, "_sortStateController");
            ReflectionTestHelper.InvokeMethod(controller, "ApplyViewStateIfDirty");
        }

        private static void InvokeOnVisibleColumnsChanged(SheetTreeView<RowData> tree, MultiColumnHeader header)
        {
            ReflectionTestHelper.InvokeMethod(tree, "OnVisibleColumnsChanged", header);
        }
    }
}

