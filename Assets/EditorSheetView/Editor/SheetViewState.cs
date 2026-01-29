using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class SheetViewState<TRowData>
    {
        public TreeViewState<int> TreeViewState { get; private set; }
        public MultiColumnHeaderState ColumnHeaderState { get; private set; }

        private readonly ISheetColumnFactory _columnFactory;
        private readonly string _uniqueKey;

        public SheetViewState(ISheetColumnFactory columnFactory, string uniqueKey = null)
        {
            _columnFactory = columnFactory;
            _uniqueKey = uniqueKey ?? GetType().FullName;
            Load();
        }

        public void Save()
        {
            {
                var key = GeneratePrefsKey(nameof(TreeViewState));
                var json = JsonUtility.ToJson(TreeViewState);
                EditorPrefs.SetString(key, json);
            }
            {
                var key = GeneratePrefsKey(nameof(ColumnHeaderState));
                var json = JsonUtility.ToJson(ColumnHeaderState);
                EditorPrefs.SetString(key, json);
            }
        }

        public void Load()
        {
            {
                var key = GeneratePrefsKey(nameof(TreeViewState));
                if (EditorPrefs.HasKey(key))
                {
                    var json = EditorPrefs.GetString(key);
                    TreeViewState = JsonUtility.FromJson<TreeViewState<int>>(json);
                }
                else
                {
                    TreeViewState = new TreeViewState<int>();
                }
            }
            {
                var columns = _columnFactory.CreateMultiColumnHeaderStateColumns<TRowData>();
                var current = new MultiColumnHeaderState(columns);
                var key = GeneratePrefsKey(nameof(ColumnHeaderState));
                if (EditorPrefs.HasKey(key))
                {
                    var json = EditorPrefs.GetString(key);
                    var saved = JsonUtility.FromJson<MultiColumnHeaderState>(json);

                    if (MultiColumnHeaderState.CanOverwriteSerializedFields(saved, current))
                    {
                        MultiColumnHeaderState.OverwriteSerializedFields(saved, current);
                    }
                }

                ColumnHeaderState = current;
            }
        }

        private string GeneratePrefsKey(string key)
        {
            return $"{_uniqueKey}.{key}";
        }
    }
}
