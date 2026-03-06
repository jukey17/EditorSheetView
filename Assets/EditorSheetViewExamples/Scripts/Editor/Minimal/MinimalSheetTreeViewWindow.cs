using System;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using UnityEditor;
using UnityEngine;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="SheetTreeView{TRowData}"/> を直接利用する最小構成のサンプルウィンドウです。
    /// </summary>
    /// <remarks>
    /// 行追加・削除・クリアだけを残し、<see cref="SheetTreeView{TRowData}"/> の初期化に必要な要素を確認しやすくします。
    /// </remarks>
    public sealed class MinimalSheetTreeViewWindow : EditorWindow, ISheetRemoveRowHandler, ISheetRowDataFactory<MinimalData>
    {
        private const float ButtonWidth = 120.0f;

        private SheetTreeView<MinimalData> _treeView;

        [MenuItem("Window/EditorSheetViewExamples/Minimal SheetTreeView Window")]
        private static void Open()
        {
            GetWindow<MinimalSheetTreeViewWindow>("Minimal SheetTreeView Window");
        }

        /// <summary>
        /// 既定の行データを生成します。
        /// </summary>
        /// <returns>生成した行データを返却します。</returns>
        public MinimalData CreateDefault()
        {
            return new MinimalData(_treeView?.RowCount ?? 0, string.Empty, false);
        }

        private void OnEnable()
        {
            var columnFactory = new SheetColumnFactory(new SheetCellEditorFactory(), this);
            var sheetViewState = new SheetViewState<MinimalData>(columnFactory);

            _treeView = new SheetTreeView<MinimalData>(
                sheetViewState,
                columnFactory,
                null,
                new JsonSheetRowDataCloner<MinimalData>(),
                Debug.unityLogger);
            _treeView.AddRowData(new MinimalData(0, "sample", true));
            _treeView.MarkViewStateDirty();
        }

        private void OnDisable()
        {
            _treeView = null;
        }

        private void OnDestroy()
        {
            _treeView = null;
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.VerticalScope("box"))
            {
                if (_treeView == null)
                {
                    EditorGUILayout.HelpBox("SheetTreeView is not initialized.", MessageType.Info);
                    return;
                }

                _treeView.DrawExpand();
                DrawRowButtons();
            }
        }

        void ISheetRemoveRowHandler.OnRemove(object rowData)
        {
            if (rowData is MinimalData rowDataValue)
            {
                _treeView?.RemoveRowData(rowDataValue);
            }
        }

        private void DrawRowButtons()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var selectionCount = _treeView.GetSelectionArray().Length;
                var removeLabel = $"Remove Selected ({selectionCount})";

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                {
                    _treeView.AddRowData(CreateDefault());
                }

                using (new EditorGUI.DisabledScope(selectionCount == 0))
                {
                    if (GUILayout.Button(removeLabel, GUILayout.MinWidth(ButtonWidth)))
                    {
                        _treeView.RemoveSelectedRows();
                    }
                }

                if (GUILayout.Button("Clear", GUILayout.Width(ButtonWidth)))
                {
                    _treeView.ClearRows();
                }
            }
        }
    }
}
