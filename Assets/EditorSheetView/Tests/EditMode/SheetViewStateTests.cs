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
        private sealed class RowData
        {
            public int Id;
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
            var exception = Assert.Throws<ArgumentNullException>(() => new SheetViewState<RowData>(null));
            Assert.That(exception.ParamName, Is.EqualTo("columnFactory"));
        }

        /// <summary>
        /// 保存時にキーが書き込まれることを確認します。
        /// </summary>
        [Test]
        public void Save_WritesEditorPrefsKeys()
        {
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";
            var state = new SheetViewState<RowData>(factory, uniqueKey);

            try
            {
                state.Save();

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
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";

            try
            {
                var state = new SheetViewState<RowData>(factory, uniqueKey);
                state.TreeViewState.selectedIDs = new List<int> { 42 };
                state.ColumnHeaderState.columns[0].width = 200f;
                state.Save();

                var loaded = new SheetViewState<RowData>(factory, uniqueKey);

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
            var factory = new TestColumnFactory();
            var uniqueKey = $"EditorSheetView.Tests.{Guid.NewGuid()}";

            try
            {
                var state = new SheetViewState<RowData>(factory, uniqueKey);
                state.ColumnHeaderState.visibleColumns = new[] { 1 };
                state.Save();

                var loaded = new SheetViewState<RowData>(factory, uniqueKey);

                Assert.That(loaded.ColumnHeaderState.visibleColumns, Is.EqualTo(new[] { 1 }));
            }
            finally
            {
                // NOTE: EditorPrefsへの副作用を残さないように削除します。
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }
    }
}
