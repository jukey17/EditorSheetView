using System.IO;
using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using UnityEditor;
using UnityEngine;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="ExampleData"/> を編集するサンプル用ウィンドウです。
    /// </summary>
    public sealed class ExampleEditorWindow : EditorWindow, ISheetRowDataFactory<ExampleData>
    {
        private const string PathPrefsKey = nameof(ExampleEditorWindow) + nameof(PathPrefsKey);

        private string _path;
        private DefaultSheetView<ExampleData> _sheetView;

        [MenuItem("Window/EditorSheetViewExamples/Example Editor Window")]
        private static void Open()
        {
            GetWindow<ExampleEditorWindow>("Example Editor Window");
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
            return new ExampleData(
                _sheetView.TreeView.RowCount,
                "",
                false,
                default,
                0.0f,
                new Vector4(0, 0, 0, 1),
                new Gradient(),
                curve);
        }

        private void Save()
        {
            var dataList = new ExampleDataList(_sheetView.TreeView.ToArray());
            var json = dataList.ToJson();
            File.WriteAllText(_path, json);
            AssetDatabase.Refresh();
        }

        private void Load()
        {
            var json = File.ReadAllText(_path);
            var dataList = ExampleDataList.FromJson(json);
            _sheetView.TreeView.ClearRows(false);
            _sheetView.TreeView.AddRangeRows(dataList.Rows);
            AssetDatabase.Refresh();
        }

        private void OnEnable()
        {
            _sheetView ??= new DefaultSheetView<ExampleData>(this);
            _sheetView.SetUndoSerializer(new ExampleDataUndoSerializer());
            _sheetView.SetSearchTextProvider(row =>
                $"{row.ID} {row.Key ?? string.Empty} {row.EnumValue} {row.FloatValue}");
            _sheetView.LoadState();
            _path = EditorPrefs.GetString(PathPrefsKey, "Assets/UseFieldsExampleData.json");
            Load();
        }

        private void OnDisable()
        {
            Save();
            EditorPrefs.SetString(PathPrefsKey, _path);
            _sheetView?.SaveState();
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
