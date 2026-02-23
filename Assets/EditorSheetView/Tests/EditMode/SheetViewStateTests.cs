using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="SheetViewState{TRowData}"/> の保存・復元を検証するテストです。
    /// </summary>
    public sealed class SheetViewStateTests
    {
        private const string SessionExistsSuffix = ".__EditorSheetView.Exists";

        private sealed class RowData
        {
            public int Id;
        }

        private sealed class InMemorySheetViewStateStorage : ISheetViewStateStorage
        {
            private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

            public IReadOnlyDictionary<string, string> Values => _values;

            public void SetString(string key, string value)
            {
                _values[key] = value ?? string.Empty;
            }

            public bool TryGetString(string key, out string value)
            {
                return _values.TryGetValue(key, out value);
            }
        }

        private sealed class TestColumn : ISheetColumn
        {
            public void DrawCell(Rect rect, object rowData)
            {
            }

            public int Compare(object a, object b)
            {
                return 0;
            }
        }

        private sealed class TestColumnFactory : ISheetColumnFactory
        {
            private readonly ISheetColumn[] _columns;
            private readonly MultiColumnHeaderState.Column[] _headers;

            public TestColumnFactory()
            {
                _columns = new ISheetColumn[] { new TestColumn(), new TestColumn() };
                _headers = new[]
                {
                    new MultiColumnHeaderState.Column
                    {
                        headerContent = new GUIContent("Id"),
                        canSort = true,
                        width = 120f
                    },
                    new MultiColumnHeaderState.Column
                    {
                        headerContent = new GUIContent("Name"),
                        canSort = true,
                        width = 180f
                    }
                };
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

        /// <summary>
        /// columnFactory が未指定の場合に引数例外が送出されることを確認します。
        /// </summary>
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenColumnFactoryIsNull()
        {
            // Arrange/Act: 準備と実行を行います。
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetViewState<RowData>(null));

            // Assert: 検証します。
            Assert.That(exception.ParamName, Is.EqualTo("columnFactory"));
        }

        /// <summary>
        /// 保存時にキーが書き込まれることを確認します。
        /// </summary>
        [Test]
        public void Save_WritesEditorPrefsKeys()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";
            var state = new SheetViewState<RowData>(factory, uniqueKey: uniqueKey);

            try
            {
                // Act: 実行します。
                state.Save();

                // Assert: 検証します。
                Assert.That(EditorPrefs.HasKey($"{uniqueKey}.TreeViewState"), Is.True);
                Assert.That(EditorPrefs.HasKey($"{uniqueKey}.ColumnHeaderState"), Is.True);
            }
            finally
            {
                // NOTE: EditorPrefsへの副作用を残さないように削除します。
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

        /// <summary>
        /// 保存済みの状態が読み戻されることを確認します。
        /// </summary>
        [Test]
        public void Load_RestoresTreeViewState()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";

            try
            {
                var state = new SheetViewState<RowData>(factory, uniqueKey: uniqueKey);
                state.TreeViewState.selectedIDs = new List<int> { 42 };
                state.ColumnHeaderState.columns[0].width = 200f;
                state.Save();

                // Act: 実行します。
                var loaded = new SheetViewState<RowData>(factory, uniqueKey: uniqueKey);

                // Assert: 検証します。
                Assert.That(loaded.TreeViewState.selectedIDs, Is.EquivalentTo(new[] { 42 }));
                Assert.That(loaded.ColumnHeaderState.columns[0].width, Is.EqualTo(200f));
            }
            finally
            {
                // NOTE: EditorPrefsへの副作用を残さないように削除します。
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

        /// <summary>
        /// 列の表示状態が保存・復元されることを確認します。
        /// </summary>
        [Test]
        public void Load_RestoresVisibleColumns()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";

            try
            {
                var state = new SheetViewState<RowData>(factory, uniqueKey: uniqueKey);
                state.ColumnHeaderState.visibleColumns = new[] { 1 };
                state.Save();

                // Act: 実行します。
                var loaded = new SheetViewState<RowData>(factory, uniqueKey: uniqueKey);

                // Assert: 検証します。
                Assert.That(loaded.ColumnHeaderState.visibleColumns, Is.EqualTo(new[] { 1 }));
            }
            finally
            {
                // NOTE: EditorPrefsへの副作用を残さないように削除します。
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

        /// <summary>
        /// SessionState保存層でも状態が保存・復元されることを確認します。
        /// </summary>
        [Test]
        public void Load_RestoresState_WhenUsingSessionStateStorage()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.Session.{Guid.NewGuid()}";
            var storage = new SessionStateSheetViewStateStorage();

            try
            {
                var state = new SheetViewState<RowData>(factory, storage, uniqueKey);
                state.TreeViewState.selectedIDs = new List<int> { 3, 9 };
                state.ColumnHeaderState.columns[1].width = 260f;
                state.ColumnHeaderState.visibleColumns = new[] { 0, 1 };
                state.Save();

                // Act: 実行します。
                var loaded = new SheetViewState<RowData>(factory, storage, uniqueKey);

                // Assert: 検証します。
                Assert.That(loaded.TreeViewState.selectedIDs, Is.EquivalentTo(new[] { 3, 9 }));
                Assert.That(loaded.ColumnHeaderState.columns[1].width, Is.EqualTo(260f));
                Assert.That(loaded.ColumnHeaderState.visibleColumns, Is.EqualTo(new[] { 0, 1 }));
            }
            finally
            {
                ClearSessionStateKeys(uniqueKey);
            }
        }

        /// <summary>
        /// モック保存層へ保存した状態が復元されることを確認します。
        /// </summary>
        [Test]
        public void SaveLoad_UsesInjectedStorage()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.Memory.{Guid.NewGuid()}";
            var storage = new InMemorySheetViewStateStorage();

            var state = new SheetViewState<RowData>(factory, storage, uniqueKey);
            state.TreeViewState.selectedIDs = new List<int> { 11 };
            state.ColumnHeaderState.columns[0].width = 320f;
            state.Save();

            // Assert: 検証します。
            Assert.That(storage.Values.ContainsKey($"{uniqueKey}.TreeViewState"), Is.True);
            Assert.That(storage.Values.ContainsKey($"{uniqueKey}.ColumnHeaderState"), Is.True);

            // Act: 実行します。
            var loaded = new SheetViewState<RowData>(factory, storage, uniqueKey);

            // Assert: 検証します。
            Assert.That(loaded.TreeViewState.selectedIDs, Is.EquivalentTo(new[] { 11 }));
            Assert.That(loaded.ColumnHeaderState.columns[0].width, Is.EqualTo(320f));
        }

        /// <summary>
        /// 保存データが無い場合にデフォルト状態が生成されることを確認します。
        /// </summary>
        [Test]
        public void Load_WithoutSavedData_UsesDefaultState()
        {
            // Arrange: 準備します。
            var factory = new TestColumnFactory();
            var storage = new InMemorySheetViewStateStorage();
            var uniqueKey = $"EditorSheetView.Tests.Default.{Guid.NewGuid()}";

            // Act: 実行します。
            var state = new SheetViewState<RowData>(factory, storage, uniqueKey);

            // Assert: 検証します。
            Assert.That(state.TreeViewState, Is.Not.Null);
            Assert.That(state.ColumnHeaderState, Is.Not.Null);
            Assert.That(state.ColumnHeaderState.columns.Length, Is.EqualTo(2));
        }

        private static void ClearSessionStateKeys(string uniqueKey)
        {
            SessionState.EraseString($"{uniqueKey}.TreeViewState");
            SessionState.EraseString($"{uniqueKey}.ColumnHeaderState");
            SessionState.EraseBool($"{uniqueKey}.TreeViewState{SessionExistsSuffix}");
            SessionState.EraseBool($"{uniqueKey}.ColumnHeaderState{SessionExistsSuffix}");
        }
    }
}
