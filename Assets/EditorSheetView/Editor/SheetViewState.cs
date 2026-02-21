using System;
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
            _columnFactory = columnFactory ?? throw new ArgumentNullException(nameof(columnFactory));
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
                TreeViewState ??= new TreeViewState<int>();
                if (EditorPrefs.HasKey(key))
                {
                    var json = EditorPrefs.GetString(key);
                    // NOTE: 参照を維持するため既存インスタンスへ上書きします。
                    EditorJsonUtility.FromJsonOverwrite(json, TreeViewState);
                }
                else
                {
                    var json = JsonUtility.ToJson(new TreeViewState<int>());
                    EditorJsonUtility.FromJsonOverwrite(json, TreeViewState);
                }
            }
            {
                var columns = _columnFactory.CreateMultiColumnHeaderStateColumns<TRowData>();
                var current = new MultiColumnHeaderState(columns);
                ColumnHeaderState ??= new MultiColumnHeaderState(columns);
                if (MultiColumnHeaderState.CanOverwriteSerializedFields(current, ColumnHeaderState))
                {
                    MultiColumnHeaderState.OverwriteSerializedFields(current, ColumnHeaderState);
                }

                var key = GeneratePrefsKey(nameof(ColumnHeaderState));
                if (EditorPrefs.HasKey(key))
                {
                    var json = EditorPrefs.GetString(key);
                    var saved = JsonUtility.FromJson<MultiColumnHeaderState>(json);

                    if (MultiColumnHeaderState.CanOverwriteSerializedFields(saved, ColumnHeaderState))
                    {
                        MultiColumnHeaderState.OverwriteSerializedFields(saved, ColumnHeaderState);
                    }
                }
            }
        }

        private string GeneratePrefsKey(string key)
        {
            return $"{_uniqueKey}.{key}";
        }
    }
}
