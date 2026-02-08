using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// シート表示状態を <see cref="EditorPrefs"/> に保存・復元するための状態管理クラスです。
    /// </summary>
    public sealed class SheetViewState<TRowData>
    {
        /// <summary>
        /// ツリービュー状態を取得します。
        /// </summary>
        public TreeViewState<int> TreeViewState { get; private set; }
        /// <summary>
        /// マルチカラムヘッダー状態を取得します。
        /// </summary>
        public MultiColumnHeaderState ColumnHeaderState { get; private set; }

        private readonly ISheetColumnFactory _columnFactory;
        private readonly string _uniqueKey;

        /// <summary>
        /// 表示状態管理を初期化します。
        /// </summary>
        /// <param name="columnFactory">列生成ファクトリです。</param>
        /// <param name="uniqueKey">保存キーの接頭辞です。</param>
        public SheetViewState(ISheetColumnFactory columnFactory, string uniqueKey = null)
        {
            _columnFactory = columnFactory;
            _uniqueKey = uniqueKey ?? GetType().FullName;
            Load();
        }

        /// <summary>
        /// 現在の表示状態を保存します。
        /// </summary>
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

        /// <summary>
        /// 保存済みの表示状態を読み込みます。
        /// </summary>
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
