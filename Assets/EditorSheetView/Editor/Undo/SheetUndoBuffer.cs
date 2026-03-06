using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undoスナップショットの内容を保持するデータです。
    /// </summary>
    [Serializable]
    public sealed class SheetUndoSnapshot
    {
        /// <summary>
        /// 行データのJSONスナップショットです。
        /// </summary>
        public string rowDataSnapshot;
        /// <summary>
        /// 行ID配列です。
        /// </summary>
        public int[] rowIds = Array.Empty<int>();
        /// <summary>
        /// 検索文字列です。
        /// </summary>
        public string searchString;
        /// <summary>
        /// ソート対象列インデックスです。
        /// </summary>
        public int sortedColumnIndex = -1;
        /// <summary>
        /// 昇順ソートかどうかです。
        /// </summary>
        public bool sortAscending = true;
        /// <summary>
        /// 選択中の行ID配列です。
        /// </summary>
        public int[] selection = Array.Empty<int>();
    }

    /// <summary>
    /// Undoスナップショットを保持するバッファです。
    /// </summary>
    public sealed class SheetUndoBuffer : ScriptableObject
    {
        [SerializeField] private List<SheetUndoSnapshot> snapshots = new();
        [SerializeField] private int head = -1;
        [SerializeField] private int count;
        [SerializeField] private int currentIndex = -1;
        [SerializeField] private int revision;

        /// <summary>
        /// スナップショット一覧を取得します。
        /// </summary>
        public List<SheetUndoSnapshot> Snapshots => snapshots;

        /// <summary>
        /// 現在の先頭インデックスを取得または設定します。
        /// </summary>
        public int Head
        {
            get => head;
            set => head = value;
        }

        /// <summary>
        /// 有効なスナップショット数を取得または設定します。
        /// </summary>
        public int Count
        {
            get => count;
            set => count = value;
        }

        /// <summary>
        /// 現在適用中のインデックスを取得または設定します。
        /// </summary>
        public int CurrentIndex
        {
            get => currentIndex;
            set => currentIndex = value;
        }

        /// <summary>
        /// バッファ更新リビジョンを取得または設定します。
        /// </summary>
        public int Revision
        {
            get => revision;
            set => revision = value;
        }
    }
}
