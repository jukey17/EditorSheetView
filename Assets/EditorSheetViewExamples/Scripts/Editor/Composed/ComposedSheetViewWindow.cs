using System.IO;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using Jukey17Games.Utilities.EditorSheetView.Editor.Standard;
using UnityEditor;
using UnityEngine;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="ComposedData"/> を編集するサンプル用ウィンドウです。
    /// </summary>
    public sealed class ComposedSheetViewWindow : EditorWindow, ISheetRowDataFactory<ComposedData>
    {
        private const string PathPrefsKey = nameof(ComposedSheetViewWindow) + nameof(PathPrefsKey);

        private string _path;
        private ComposedSheetView<ComposedData> _sheetView;

        [MenuItem("Window/EditorSheetViewExamples/Composed SheetView Window")]
        private static void Open()
        {
            GetWindow<ComposedSheetViewWindow>("Composed SheetView Window");
        }

        /// <summary>
        /// 既定の行データを生成します。
        /// </summary>
        /// <returns>生成した行データを返却します。</returns>
        public ComposedData CreateDefault()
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
            return new ComposedData(
                _sheetView.RowCount,
                "",
                false,
                default,
                ComposedDataEnumFlags.None,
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

        private string SearchTextProvider(ComposedData rowData)
        {
            return $"{rowData.ID} {rowData.Key ?? string.Empty} {rowData.EnumValue} {rowData.EnumFlagsValue} " +
                   $"{rowData.IntValue} {rowData.FloatValue} {rowData.DoubleValue}";
        }

        private void Save()
        {
            EditorPrefs.SetString(PathPrefsKey, _path);

            var dataList = new ComposedDataList(_sheetView.ToArray());
            var json = dataList.ToJson();
            File.WriteAllText(_path, json);
            AssetDatabase.Refresh();
        }

        private void Load()
        {
            _path = EditorPrefs.GetString(
                PathPrefsKey,
                "Assets/StreamingAssets/EditorSheetViewExamples/Composed/ComposedDataList.json");

            var json = File.ReadAllText(_path);
            var dataList = ComposedDataList.FromJson(json);
            _sheetView.ClearRows(false);
            _sheetView.AddRangeRowData(dataList.Rows);
            AssetDatabase.Refresh();
        }

        private void OnEnable()
        {
            _sheetView ??= new ComposedSheetView<ComposedData>(
                this,
                new ComposedDataRowDataCloner(),
                new ComposedDataUndoSerializer(),
                logger: Debug.unityLogger);
            _sheetView.Enable();
            _sheetView.SetSearchTextProvider(SearchTextProvider);
            _sheetView.LoadState();
            Load();
        }

        private void OnDisable()
        {
            if (_sheetView == null)
            {
                return;
            }

            Save();
            _sheetView.SaveState();
            _sheetView.Disable();
        }

        private void OnDestroy()
        {
            _sheetView?.Dispose();
            _sheetView = null;
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.VerticalScope("box"))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    _path = EditorGUILayout.TextField("Path", _path);
                    if (GUILayout.Button("Save", GUILayout.Width(120)))
                    {
                        Save();
                    }

                    if (GUILayout.Button("Load", GUILayout.Width(120)))
                    {
                        Load();
                    }
                }

                _sheetView?.Draw();
            }
        }
    }
}


