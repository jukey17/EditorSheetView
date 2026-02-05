using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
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
                _columns = new ISheetColumn[] { new TestColumn() };
                _headers = new[]
                {
                    new MultiColumnHeaderState.Column
                    {
                        headerContent = new GUIContent("Id"),
                        canSort = true,
                        width = 120f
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
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }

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
                EditorPrefs.DeleteKey($"{uniqueKey}.TreeViewState");
                EditorPrefs.DeleteKey($"{uniqueKey}.ColumnHeaderState");
            }
        }
    }
}
