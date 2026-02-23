using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetTreeView{TRowData}"/> の行操作・検索・ソートを検証するテストです。
    /// </summary>
    public sealed class SheetTreeViewTests
    {
        private static readonly ILogger NoOpLogger = CreateNoOpLogger();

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

        private sealed class TestRowDataCloner : ISheetRowDataCloner<RowData>
        {
            public int CalledCount { get; private set; }

            public RowData Clone(RowData source)
            {
                CalledCount++;
                return new RowData
                {
                    Id = source.Id,
                    Name = source.Name
                };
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
            public int SnapshotCount { get; private set; }
            public int RecordCount => ActionNames.Count;
            public List<string> ActionNames { get; } = new();

            public void Record(string actionName)
            {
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

        /// <summary>
        /// 行の追加・削除・全削除が反映されることを確認します。
        /// </summary>
        [Test]
        public void AddRemoveClear_ModifiesRows()
        {
            var tree = CreateTreeView();

            tree.AddRow(new RowData { Id = 1, Name = "one" });
            tree.AddRow(new RowData { Id = 2, Name = "two" });

            Assert.That(tree.RowCount, Is.EqualTo(2));

            tree.RemoveRow(tree.GetRow(0));
            Assert.That(tree.RowCount, Is.EqualTo(1));

            tree.ClearRows();
            Assert.That(tree.RowCount, Is.EqualTo(0));
        }

        /// <summary>
        /// 選択中の行が削除対象になることを確認します。
        /// </summary>
        [Test]
        public void RemoveSelectedRows_RemovesSelection()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 10, Name = "one" });
            tree.AddRow(new RowData { Id = 20, Name = "two" });
            tree.AddRow(new RowData { Id = 30, Name = "three" });

            var root = BuildRoot(tree);
            var selectedId = root.children[1].id;
            tree.SetSelection(new List<int> { selectedId });
            var removed = tree.RemoveSelectedRows();

            Assert.That(removed, Is.EqualTo(1));
            Assert.That(tree.RowCount, Is.EqualTo(2));
            Assert.That(tree.GetRow(0).Id, Is.EqualTo(10));
            Assert.That(tree.GetRow(1).Id, Is.EqualTo(30));
        }

        /// <summary>
        /// 複数選択の行が削除され、残った順序が維持されることを確認します。
        /// </summary>
        [Test]
        public void RemoveSelectedRows_RemovesMultipleSelectionInOrder()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 1, Name = "one" });
            tree.AddRow(new RowData { Id = 2, Name = "two" });
            tree.AddRow(new RowData { Id = 3, Name = "three" });

            var root = BuildRoot(tree);
            tree.SetSelection(new List<int> { root.children[0].id, root.children[2].id });
            var removed = tree.RemoveSelectedRows();

            Assert.That(removed, Is.EqualTo(2));
            Assert.That(tree.RowCount, Is.EqualTo(1));
            Assert.That(tree.GetRow(0).Id, Is.EqualTo(2));
            Assert.That(tree.GetSelectionArray(), Is.Empty);
        }

        /// <summary>
        /// カスタム検索フィルタが優先されることを確認します。
        /// </summary>
        [Test]
        public void SearchFilter_UsesCustomPredicate()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 1, Name = "alpha" });
            tree.AddRow(new RowData { Id = 2, Name = "beta" });

            tree.SetSearchFilter((row, text) => row.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase));
            tree.searchString = "a";

            var root = BuildRoot(tree);
            Assert.That(root.children, Has.Count.EqualTo(1));
        }

        /// <summary>
        /// 検索対象文字列の生成処理が反映されることを確認します。
        /// </summary>
        [Test]
        public void SearchTextProvider_UsesProvidedText()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 1, Name = "alpha" });
            tree.AddRow(new RowData { Id = 2, Name = "beta" });

            tree.SetSearchTextProvider(row => $"{row.Name}_x");
            tree.searchString = "x";

            var root = BuildRoot(tree);
            Assert.That(root.children, Has.Count.EqualTo(2));
        }

        /// <summary>
        /// 列の比較規則に従って並び替えが行われることを確認します。
        /// </summary>
        [Test]
        public void Sorting_OrdersRowsUsingColumnCompare()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 2, Name = "two" });
            tree.AddRow(new RowData { Id = 1, Name = "one" });

            var header = GetHeader(tree);
            header.SetSorting(0, true);
            InvokeSortingChanged(tree, header);

            Assert.That(tree.GetRow(0).Id, Is.EqualTo(1));
            Assert.That(tree.GetRow(1).Id, Is.EqualTo(2));
        }

        /// <summary>
        /// 表示状態の反映時にソート状態が行順へ適用されることを確認します。
        /// </summary>
        [Test]
        public void ApplyViewStateIfDirty_UsesSortStateToOrderRows()
        {
            var tree = CreateTreeView();
            tree.AddRow(new RowData { Id = 2, Name = "two" });
            tree.AddRow(new RowData { Id = 1, Name = "one" });

            tree.SetSortState(0, true);
            tree.MarkViewStateDirty();
            InvokeApplyViewStateIfDirty(tree);

            Assert.That(tree.GetRow(0).Id, Is.EqualTo(1));
            Assert.That(tree.GetRow(1).Id, Is.EqualTo(2));
        }

        /// <summary>
        /// 複製処理が注入されたものが利用されることを確認します。
        /// </summary>
        [Test]
        public void DuplicateRow_UsesRowDataCloner()
        {
            var cloner = new TestRowDataCloner();
            var tree = CreateTreeView(cloner);
            tree.AddRow(new RowData { Id = 1, Name = "one" });

            var rowId = tree.GetRowIdArray()[0];
            InvokeContextActionDuplicateRow(tree, rowId);

            Assert.That(cloner.CalledCount, Is.EqualTo(1));
            Assert.That(tree.RowCount, Is.EqualTo(2));
            Assert.That(tree.GetRow(1).Id, Is.EqualTo(1));
            Assert.That(tree.GetRow(1), Is.Not.SameAs(tree.GetRow(0)));
        }

        /// <summary>
        /// rowDataCloner が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenRowDataClonerIsNull()
        {
            var columns = new ISheetColumn[]
            {
                new TestColumn((a, b) => ((RowData)a).Id.CompareTo(((RowData)b).Id))
            };
            var factory = new TestColumnFactory(columns);
            var headerState = new MultiColumnHeaderState(factory.CreateMultiColumnHeaderStateColumns<RowData>());
            var treeViewState = new TestTreeViewState(new TreeViewState<int>(), headerState);

            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                treeViewState,
                factory,
                null,
                null,
                NoOpLogger));

            Assert.That(exception.ParamName, Is.EqualTo("rowDataCloner"));
        }

        /// <summary>
        /// treeViewState が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenTreeViewStateIsNull()
        {
            var columns = new ISheetColumn[]
            {
                new TestColumn((a, b) => ((RowData)a).Id.CompareTo(((RowData)b).Id))
            };
            var factory = new TestColumnFactory(columns);

            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                null,
                factory,
                null,
                new TestRowDataCloner(),
                NoOpLogger));

            Assert.That(exception.ParamName, Is.EqualTo("treeViewState"));
        }

        /// <summary>
        /// treeViewState.ColumnHeaderState が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentException_WhenColumnHeaderStateIsNull()
        {
            var columns = new ISheetColumn[]
            {
                new TestColumn((a, b) => ((RowData)a).Id.CompareTo(((RowData)b).Id))
            };
            var factory = new TestColumnFactory(columns);
            var treeViewState = new TestTreeViewState(new TreeViewState<int>(), null);

            var exception = Assert.Throws<ArgumentException>(() => new SheetTreeView<RowData>(
                treeViewState,
                factory,
                null,
                new TestRowDataCloner(),
                NoOpLogger));

            Assert.That(exception.ParamName, Is.EqualTo("treeViewState"));
        }

        /// <summary>
        /// columnFactory が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenColumnFactoryIsNull()
        {
            var headerState = new MultiColumnHeaderState(new[]
            {
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Col0"),
                    canSort = true
                }
            });
            var treeViewState = new TestTreeViewState(new TreeViewState<int>(), headerState);

            var exception = Assert.Throws<ArgumentNullException>(() => new SheetTreeView<RowData>(
                treeViewState,
                null,
                null,
                new TestRowDataCloner(),
                NoOpLogger));

            Assert.That(exception.ParamName, Is.EqualTo("columnFactory"));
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

        /// <summary>
        /// 複数選択の複製で各行が順序を保って挿入されることを確認します。
        /// </summary>
        [Test]
        public void DuplicateSelectedRows_DuplicatesSelectionInOrder()
        {
            var cloner = new TestRowDataCloner();
            var tree = CreateTreeView(cloner);
            tree.AddRow(new RowData { Id = 1, Name = "one" });
            tree.AddRow(new RowData { Id = 2, Name = "two" });
            tree.AddRow(new RowData { Id = 3, Name = "three" });

            var root = BuildRoot(tree);
            var selection = new List<int> { root.children[0].id, root.children[2].id };
            InvokeContextActionDuplicateSelectedRows(tree, selection);

            Assert.That(cloner.CalledCount, Is.EqualTo(2));
            Assert.That(tree.RowCount, Is.EqualTo(5));
            Assert.That(tree.GetRow(0).Id, Is.EqualTo(1));
            Assert.That(tree.GetRow(1).Id, Is.EqualTo(1));
            Assert.That(tree.GetRow(2).Id, Is.EqualTo(2));
            Assert.That(tree.GetRow(3).Id, Is.EqualTo(3));
            Assert.That(tree.GetRow(4).Id, Is.EqualTo(3));
        }

        /// <summary>
        /// Copy→Pasteで件数・順序・値が一致することを確認します。
        /// </summary>
        [Test]
        public void CopyPasteRows_PreservesCountOrderAndValues()
        {
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var tree = CreateTreeView();
                tree.AddRow(new RowData { Id = 1, Name = "one" });
                tree.AddRow(new RowData { Id = 2, Name = "two" });
                tree.AddRow(new RowData { Id = 3, Name = "three" });

                var rowIds = tree.GetRowIdArray();
                tree.SetSelectionArray(new[] { rowIds[0], rowIds[2] });
                var copiedCount = tree.CopySelectedRowsToClipboard();

                tree.SetSelectionArray(new[] { rowIds[1] });
                var pastedCount = tree.PasteRowsFromClipboard();

                Assert.That(copiedCount, Is.EqualTo(2));
                Assert.That(pastedCount, Is.EqualTo(2));
                Assert.That(tree.RowCount, Is.EqualTo(5));
                Assert.That(tree.GetRow(0).Id, Is.EqualTo(1));
                Assert.That(tree.GetRow(1).Id, Is.EqualTo(2));
                Assert.That(tree.GetRow(2).Id, Is.EqualTo(1));
                Assert.That(tree.GetRow(3).Id, Is.EqualTo(3));
                Assert.That(tree.GetRow(4).Id, Is.EqualTo(3));
                Assert.That(tree.GetRow(2), Is.Not.SameAs(tree.GetRow(0)));
                Assert.That(tree.GetRow(3), Is.Not.SameAs(tree.GetRow(4)));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        /// <summary>
        /// 選択なしのCopyが安全に無視されることを確認します。
        /// </summary>
        [Test]
        public void CopySelectedRowsToClipboard_ReturnsZero_WhenSelectionIsEmpty()
        {
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var tree = CreateTreeView();
                tree.AddRow(new RowData { Id = 1, Name = "one" });
                EditorGUIUtility.systemCopyBuffer = "sentinel";

                tree.SetSelectionArray(Array.Empty<int>());
                var copiedCount = tree.CopySelectedRowsToClipboard();

                Assert.That(copiedCount, Is.EqualTo(0));
                Assert.That(EditorGUIUtility.systemCopyBuffer, Is.EqualTo("sentinel"));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        /// <summary>
        /// 無効なクリップボードデータが貼り付けで無視されることを確認します。
        /// </summary>
        [Test]
        public void PasteRowsFromClipboard_ReturnsZero_WhenClipboardIsInvalid()
        {
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var undoHandler = new FakeUndoHandler();
                var tree = CreateTreeView(undoHandler: undoHandler);
                tree.SetRows(new List<RowData>
                {
                    new RowData { Id = 1, Name = "one" }
                });
                EditorGUIUtility.systemCopyBuffer = "invalid-json";

                var pastedCount = tree.PasteRowsFromClipboard();

                Assert.That(pastedCount, Is.EqualTo(0));
                Assert.That(tree.RowCount, Is.EqualTo(1));
                Assert.That(undoHandler.RecordCount, Is.EqualTo(0));
                Assert.That(undoHandler.SnapshotCount, Is.EqualTo(0));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        /// <summary>
        /// 貼り付け成功時にUndoスナップショットが記録されることを確認します。
        /// </summary>
        [Test]
        public void PasteRowsFromClipboard_RecordsUndoSnapshot_WhenSucceeded()
        {
            var previousClipboard = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var undoHandler = new FakeUndoHandler();
                var tree = CreateTreeView(undoHandler: undoHandler);

                tree.SetRows(new List<RowData>
                {
                    new RowData { Id = 1, Name = "one" },
                    new RowData { Id = 2, Name = "two" }
                });
                var rowIds = tree.GetRowIdArray();

                tree.SetSelectionArray(new[] { rowIds[0] });
                var copiedCount = tree.CopySelectedRowsToClipboard();
                var pastedCount = tree.PasteRowsFromClipboard();

                Assert.That(copiedCount, Is.EqualTo(1));
                Assert.That(pastedCount, Is.EqualTo(1));
                Assert.That(undoHandler.RecordCount, Is.EqualTo(1));
                Assert.That(undoHandler.ActionNames[0], Is.EqualTo("Paste"));
                Assert.That(undoHandler.SnapshotCount, Is.EqualTo(1));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        /// <summary>
        /// セル描画例外が抑止され、成功時にログ抑制が解除されることを確認します。
        /// </summary>
        [Test]
        public void DrawCellException_IsLoggedOncePerCellAndClearedOnSuccess()
        {
            var column = new ToggleThrowingColumn();
            var tree = CreateTreeViewWithColumns(new ISheetColumn[] { column });
            tree.AddRow(new RowData { Id = 1, Name = "one" });

            var rowId = tree.GetRowIdArray()[0];
            var row = tree.GetRow(0);

            InvokeDrawCellWithGuard(tree, new Rect(0, 0, 16, 16), rowId, 0, column, row);
            Assert.That(GetLoggedCellErrorCount(tree), Is.EqualTo(1));
            InvokeDrawCellWithGuard(tree, new Rect(0, 0, 16, 16), rowId, 0, column, row);
            Assert.That(GetLoggedCellErrorCount(tree), Is.EqualTo(1));

            column.ShouldThrow = false;
            InvokeDrawCellWithGuard(tree, new Rect(0, 0, 16, 16), rowId, 0, column, row);
            Assert.That(GetLoggedCellErrorCount(tree), Is.EqualTo(0));

            column.ShouldThrow = true;
            InvokeDrawCellWithGuard(tree, new Rect(0, 0, 16, 16), rowId, 0, column, row);
            Assert.That(GetLoggedCellErrorCount(tree), Is.EqualTo(1));
        }

        private static SheetTreeView<RowData> CreateTreeView(
            ISheetRowDataCloner<RowData> rowDataCloner = null,
            ISheetUndoHandler undoHandler = null)
        {
            var columns = new ISheetColumn[]
            {
                new TestColumn((a, b) => ((RowData)a).Id.CompareTo(((RowData)b).Id))
            };
            return CreateTreeViewWithColumns(columns, rowDataCloner, undoHandler, NoOpLogger);
        }

        private static SheetTreeView<RowData> CreateTreeViewWithColumns(
            ISheetColumn[] columns,
            ISheetRowDataCloner<RowData> rowDataCloner = null,
            ISheetUndoHandler undoHandler = null,
            ILogger logger = null)
        {
            var factory = new TestColumnFactory(columns);
            var headerState = new MultiColumnHeaderState(factory.CreateMultiColumnHeaderStateColumns<RowData>());
            var treeViewState = new TestTreeViewState(new TreeViewState<int>(), headerState);

            return new SheetTreeView<RowData>(
                treeViewState,
                factory,
                undoHandler,
                rowDataCloner ?? new TestRowDataCloner(),
                logger ?? NoOpLogger);
        }

        private static ILogger CreateNoOpLogger()
        {
            return CreateLogger(new NoOpLogHandler());
        }

        private static ILogger CreateLogger(ILogHandler logHandler)
        {
            return new Logger(logHandler)
            {
                logEnabled = true,
                filterLogType = LogType.Log
            };
        }

        private static TreeViewItem<int> BuildRoot(SheetTreeView<RowData> tree)
        {
            // NOTE: 非公開メソッドを検証対象にするためリフレクションを使います。
            var method = typeof(SheetTreeView<RowData>).GetMethod(
                "BuildRoot",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (TreeViewItem<int>)method.Invoke(tree, null);
        }

        private static MultiColumnHeader GetHeader(SheetTreeView<RowData> tree)
        {
            // NOTE: Unity側の実装差分に備えてMultiColumnHeader型を探索します。
            var type = tree.GetType();
            while (type != null)
            {
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                foreach (var field in fields)
                {
                    if (field.FieldType == typeof(MultiColumnHeader))
                    {
                        return (MultiColumnHeader)field.GetValue(tree);
                    }
                }

                var property = type.GetProperty(
                    "multiColumnHeader",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (property != null && property.PropertyType == typeof(MultiColumnHeader))
                {
                    return (MultiColumnHeader)property.GetValue(tree);
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException("MultiColumnHeaderの取得に失敗しました。");
        }

        private static void InvokeSortingChanged(SheetTreeView<RowData> tree, MultiColumnHeader header)
        {
            // NOTE: 非公開メソッドを呼び出すためリフレクションを使います。
            var method = typeof(SheetTreeView<RowData>).GetMethod(
                "OnSortingChanged",
                BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(tree, new object[] { header });
        }

        private static void InvokeApplyViewStateIfDirty(SheetTreeView<RowData> tree)
        {
            // NOTE: ApplyViewStateIfDirtyはSheetSortStateControllerへ移動したためフィールド経由で呼び出します。
            var field = typeof(SheetTreeView<RowData>).GetField(
                "_sortStateController",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null)
            {
                throw new InvalidOperationException("SheetTreeView._sortStateControllerの取得に失敗しました。");
            }

            var controller = field.GetValue(tree);
            if (controller == null)
            {
                throw new InvalidOperationException("SheetSortStateControllerが未初期化です。");
            }

            var method = controller.GetType().GetMethod(
                "ApplyViewStateIfDirty",
                BindingFlags.Instance | BindingFlags.Public);
            if (method == null)
            {
                throw new InvalidOperationException("SheetSortStateController.ApplyViewStateIfDirtyの取得に失敗しました。");
            }

            method.Invoke(controller, null);
        }

        private static void InvokeContextActionDuplicateRow(SheetTreeView<RowData> tree, int id)
        {
            // NOTE: Internalクラスを直接参照できないためリフレクションを使います。
            var action = GetRowContextMenuAction(tree);
            var method = action.GetType().GetMethod("DuplicateRow", BindingFlags.Instance | BindingFlags.Public);
            method.Invoke(action, new object[] { id });
        }

        private static void InvokeContextActionDuplicateSelectedRows(
            SheetTreeView<RowData> tree,
            IList<int> selection)
        {
            // NOTE: Internalクラスを直接参照できないためリフレクションを使います。
            var action = GetRowContextMenuAction(tree);
            var method = action.GetType().GetMethod("DuplicateSelectedRows", BindingFlags.Instance | BindingFlags.Public);
            method.Invoke(action, new object[] { selection });
        }

        private static void InvokeDrawCellWithGuard(
            SheetTreeView<RowData> tree,
            Rect rect,
            int rowId,
            int columnIndex,
            ISheetColumn column,
            object rowData)
        {
            // NOTE: 非公開フィールドにアクセスするためリフレクションを使います。
            var field = typeof(SheetTreeView<RowData>).GetField(
                "_cellDrawer",
                BindingFlags.Instance | BindingFlags.NonPublic);
            var drawer = field.GetValue(tree);

            // NOTE: 非公開メソッドを呼び出すためリフレクションを使います。
            var method = drawer.GetType().GetMethod(
                "DrawCellWithGuard",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            method.Invoke(drawer, new object[] { rect, rowId, columnIndex, column, rowData });
        }

        private static int GetLoggedCellErrorCount(SheetTreeView<RowData> tree)
        {
            var drawer = GetCellDrawer(tree);
            var field = drawer.GetType().GetField(
                "_loggedCellErrors",
                BindingFlags.Instance | BindingFlags.NonPublic);
            var collection = field.GetValue(drawer);
            var countProperty = collection.GetType().GetProperty("Count");
            return (int)countProperty.GetValue(collection);
        }

        private static object GetCellDrawer(SheetTreeView<RowData> tree)
        {
            var field = typeof(SheetTreeView<RowData>).GetField(
                "_cellDrawer",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field.GetValue(tree);
        }

        private static object GetRowContextMenuAction(SheetTreeView<RowData> tree)
        {
            var field = typeof(SheetTreeView<RowData>).GetField(
                "_rowContextMenuActions",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field.GetValue(tree);
        }
    }
}
