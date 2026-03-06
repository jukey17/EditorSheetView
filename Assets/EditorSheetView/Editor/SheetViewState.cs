using System;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// シート表示状態を保存・復元するための状態管理クラスです。
    /// </summary>
    public sealed class SheetViewState<TRowData> : ISheetTreeViewState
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
        private readonly ISheetViewStateStorage _storage;
        private readonly string _uniqueKey;

        /// <summary>
        /// 表示状態管理を初期化します。
        /// </summary>
        /// <param name="columnFactory">列生成ファクトリです。</param>
        /// <param name="storage">保存先です。未指定の場合は <see cref="EditorPrefsSheetViewStateStorage"/> を利用します。</param>
        /// <param name="uniqueKey">保存キーの接頭辞です。</param>
        public SheetViewState(
            ISheetColumnFactory columnFactory,
            ISheetViewStateStorage storage = null,
            string uniqueKey = null)
        {
            _columnFactory = columnFactory ?? throw new ArgumentNullException(nameof(columnFactory));
            _storage = storage ?? new EditorPrefsSheetViewStateStorage();
            _uniqueKey = uniqueKey ?? GetType().FullName;

            Load();
        }

        /// <summary>
        /// 現在の表示状態を保存します。
        /// </summary>
        public void Save()
        {
            {
                var key = GenerateStateKey(nameof(TreeViewState));
                var json = JsonUtility.ToJson(TreeViewState);
                _storage.SetString(key, json);
            }
            {
                var key = GenerateStateKey(nameof(ColumnHeaderState));
                var json = JsonUtility.ToJson(ColumnHeaderState);
                _storage.SetString(key, json);
            }
        }

        /// <summary>
        /// 保存済みの表示状態を読み込みます。
        /// </summary>
        public void Load()
        {
            {
                var key = GenerateStateKey(nameof(TreeViewState));
                TreeViewState ??= new TreeViewState<int>();
                if (_storage.TryGetString(key, out var json))
                {
                    // NOTE: 参照を維持するため既存インスタンスへ上書きします。
                    EditorJsonUtility.FromJsonOverwrite(json, TreeViewState);
                }
                else
                {
                    var defaultJson = JsonUtility.ToJson(new TreeViewState<int>());
                    EditorJsonUtility.FromJsonOverwrite(defaultJson, TreeViewState);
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

                var key = GenerateStateKey(nameof(ColumnHeaderState));
                if (_storage.TryGetString(key, out var json))
                {
                    var saved = JsonUtility.FromJson<MultiColumnHeaderState>(json);

                    if (saved != null && MultiColumnHeaderState.CanOverwriteSerializedFields(saved, ColumnHeaderState))
                    {
                        MultiColumnHeaderState.OverwriteSerializedFields(saved, ColumnHeaderState);
                    }
                }
            }
        }

        private string GenerateStateKey(string key)
        {
            return $"{_uniqueKey}.{key}";
        }
    }
}
