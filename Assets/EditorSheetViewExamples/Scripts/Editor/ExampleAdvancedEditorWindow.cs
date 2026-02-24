using System;
using System.IO;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="SheetTreeView{TRowData}"/> を直接構成する拡張導線のサンプルウィンドウです。
    /// </summary>
    /// <remarks>
    /// <see cref="ISheetColumnFactory"/> の差し替えや検索条件の独自制御など、
    /// <see cref="ComposedSheetView{TRowData}"/> が隠蔽する拡張点を扱う例です。
    /// </remarks>
    public sealed class ExampleAdvancedEditorWindow : EditorWindow, ISheetRemoveRowHandler, ISheetRowDataFactory<ExampleData>
    {
        private const float ButtonWidth = 120.0f;
        private const string PathPrefsKey = nameof(ExampleAdvancedEditorWindow) + nameof(PathPrefsKey);
        private const string StateKey = nameof(ExampleAdvancedEditorWindow) + ".SheetTreeView";

        private SheetTreeView<ExampleData> _treeView;
        private SheetViewState<ExampleData> _sheetViewState;
        private string _path;
        private string _searchString = string.Empty;

        [MenuItem("Window/EditorSheetViewExamples/Example Advanced Editor Window")]
        private static void Open()
        {
            GetWindow<ExampleAdvancedEditorWindow>("Example Advanced Editor Window");
        }

        /// <summary>
        /// 既定の行データを生成します。
        /// </summary>
        /// <returns>生成した行データを返却します。</returns>
        public ExampleData CreateDefault()
        {
            var curve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 1))
            {
                preWrapMode = WrapMode.Default,
                postWrapMode = WrapMode.Default
            };
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0.0f),
                    new GradientColorKey(Color.red, 1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(1.0f, 1.0f)
                });
            return new ExampleData(
                _treeView?.RowCount ?? 0,
                string.Empty,
                false,
                default,
                ExampleEnumFlags.None,
                0,
                5,
                0L,
                0.0f,
                0.5f,
                0.0,
                Vector2.zero,
                Vector3.zero,
                new Vector4(0, 0, 0, 1),
                Vector2Int.zero,
                Vector3Int.zero,
                new Rect(0.0f, 0.0f, 1.0f, 1.0f),
                new RectInt(0, 0, 1, 1),
                new Bounds(Vector3.zero, Vector3.one),
                new BoundsInt(Vector3Int.zero, Vector3Int.one),
                Color.white,
                gradient,
                curve);
        }

        private void OnEnable()
        {
            _path = EditorPrefs.GetString(
                PathPrefsKey,
                "Assets/StreamingAssets/EditorSheetViewExamples/ExampleDataList.json");

            var innerFactory = new SheetColumnFactory(new SheetCellEditorFactory(), this);
            var columnFactory = new PrefixedHeaderColumnFactory(innerFactory, "EXT");
            _sheetViewState = new SheetViewState<ExampleData>(
                columnFactory,
                new SessionStateSheetViewStateStorage(),
                StateKey);

            _treeView = new SheetTreeView<ExampleData>(
                _sheetViewState,
                columnFactory,
                null,
                new ExampleDataRowDataCloner(),
                Debug.unityLogger);
            _treeView.VisibleColumnsChanged += OnVisibleColumnsChanged;
            _treeView.SetSearchFilter(FilterRows);
            _treeView.SetSearchTextProvider(BuildSearchText);

            Load();
            _sheetViewState.Load();
            _treeView.MarkViewStateDirty();
        }

        private void OnDisable()
        {
            if (_treeView == null)
            {
                return;
            }

            Save();
            _sheetViewState?.Save();
            _treeView.VisibleColumnsChanged -= OnVisibleColumnsChanged;
            _treeView = null;
        }

        private void OnDestroy()
        {
            _treeView = null;
            _sheetViewState = null;
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.VerticalScope("box"))
            {
                DrawPathToolbar();
                DrawSearchField();

                if (_treeView == null)
                {
                    EditorGUILayout.HelpBox("SheetTreeView is not initialized.", MessageType.Info);
                    return;
                }

                EditorGUILayout.HelpBox(
                    "行選択時に Ctrl/Cmd+C でCopy、Ctrl/Cmd+V でPaste できます。",
                    MessageType.None);
                _treeView.DrawExpand();
                DrawRowButtons();
            }
        }

        void ISheetRemoveRowHandler.OnRemove(object rowData)
        {
            if (rowData is ExampleData rowDataValue)
            {
                _treeView?.RemoveRowData(rowDataValue);
            }
        }

        private void DrawPathToolbar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _path = EditorGUILayout.TextField("Path", _path);

                if (GUILayout.Button("Save", GUILayout.Width(ButtonWidth)))
                {
                    Save();
                }

                if (GUILayout.Button("Load", GUILayout.Width(ButtonWidth)))
                {
                    Load();
                }
            }
        }

        private void DrawSearchField()
        {
            using (var changeCheckScope = new EditorGUI.ChangeCheckScope())
            {
                var newSearch = EditorGUILayout.TextField("Search", _searchString);
                if (changeCheckScope.changed)
                {
                    _searchString = newSearch;
                    if (_treeView != null)
                    {
                        _treeView.searchString = _searchString;
                        _treeView.Reload();
                    }
                }
            }
        }

        private void DrawRowButtons()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var selectionCount = _treeView.GetSelectionArray().Length;
                var canPaste = _treeView.CanPasteRowsFromClipboard();
                var removeLabel = $"Remove Selected ({selectionCount})";
                var copyLabel = $"Copy Selected ({selectionCount})";

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                {
                    _treeView.AddRowData(CreateDefault());
                }

                using (new EditorGUI.DisabledScope(selectionCount == 0))
                {
                    // NOTE: Copyは行選択を必須にして誤操作を防ぎます。
                    if (GUILayout.Button(copyLabel, GUILayout.MinWidth(ButtonWidth)))
                    {
                        _treeView.CopySelectedRowsToClipboard();
                    }

                    if (GUILayout.Button(removeLabel, GUILayout.MinWidth(ButtonWidth)))
                    {
                        _treeView.RemoveSelectedRows();
                    }
                }

                using (new EditorGUI.DisabledScope(!canPaste))
                {
                    if (GUILayout.Button("Paste", GUILayout.Width(ButtonWidth)))
                    {
                        _treeView.PasteRowsFromClipboard();
                    }
                }

                if (GUILayout.Button("Clear", GUILayout.Width(ButtonWidth)))
                {
                    _treeView.ClearRows();
                }
            }
        }

        private void Save()
        {
            if (_treeView == null || string.IsNullOrEmpty(_path))
            {
                return;
            }

            EditorPrefs.SetString(PathPrefsKey, _path);

            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var dataList = new ExampleDataList(_treeView.ToArray());
            File.WriteAllText(_path, dataList.ToJson());
            AssetDatabase.Refresh();
        }

        private void Load()
        {
            if (_treeView == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(_path) || !File.Exists(_path))
            {
                _treeView.ClearRows();
                return;
            }

            var json = File.ReadAllText(_path);
            var dataList = ExampleDataList.FromJson(json);

            _treeView.ClearRows(false);
            _treeView.AddRangeRowData(dataList?.Rows ?? Array.Empty<ExampleData>());
            _treeView.searchString = _searchString;
        }

        private void OnVisibleColumnsChanged()
        {
            _sheetViewState?.Save();
        }

        private static string BuildSearchText(ExampleData rowData)
        {
            return rowData == null
                ? string.Empty
                : $"{rowData.ID} {rowData.Key ?? string.Empty} {rowData.IntValue} {rowData.EnumValue}";
        }

        private static bool FilterRows(ExampleData rowData, string search)
        {
            if (rowData == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }

            // NOTE: 例では Key と ID のみを検索対象にして拡張可能性を示します。
            return (rowData.Key?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                   || rowData.ID.ToString().Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        private sealed class PrefixedHeaderColumnFactory : ISheetColumnFactory
        {
            private readonly ISheetColumnFactory _innerFactory;
            private readonly string _prefix;

            public PrefixedHeaderColumnFactory(ISheetColumnFactory innerFactory, string prefix)
            {
                _innerFactory = innerFactory ?? throw new ArgumentNullException(nameof(innerFactory));
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : prefix.Trim();
            }

            public ISheetColumn[] CreateTreeViewColumns<TRowData>()
            {
                return _innerFactory.CreateTreeViewColumns<TRowData>();
            }

            public MultiColumnHeaderState.Column[] CreateMultiColumnHeaderStateColumns<TRowData>()
            {
                var columns = _innerFactory.CreateMultiColumnHeaderStateColumns<TRowData>();
                if (string.IsNullOrEmpty(_prefix))
                {
                    return columns;
                }

                for (var i = 0; i < columns.Length; i++)
                {
                    var column = columns[i];
                    var text = column?.headerContent?.text;
                    if (string.IsNullOrEmpty(text))
                    {
                        continue;
                    }

                    column.headerContent = new GUIContent($"{_prefix}:{text}");
                }

                return columns;
            }
        }
    }
}

