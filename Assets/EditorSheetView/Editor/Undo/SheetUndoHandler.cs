using System;
using System.Collections.Generic;
using UnityEditor;
using UnityUndo = UnityEditor.Undo;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    /// <summary>
    /// Undoスナップショットの記録と適用を管理するハンドラです。
    /// </summary>
    public sealed class SheetUndoHandler<TRowData> : ISheetUndoHandler
    {
        private readonly SheetUndoBuffer _buffer;
        private readonly ISheetUndoSerializer<TRowData> _serializer;
        private readonly ISheetUndoContext<TRowData> _context;
        private readonly int _maxHistory;
        private bool _isApplyingUndo;
        private bool _isDisposed;

        /// <summary>
        /// Undo適用中かどうかを取得します。
        /// </summary>
        public bool IsApplyingUndo => _isApplyingUndo;

        /// <summary>
        /// Undoハンドラを初期化します。
        /// </summary>
        /// <param name="buffer">スナップショットバッファです。</param>
        /// <param name="serializer">Undoシリアライザです。</param>
        /// <param name="context">Undoコンテキストです。</param>
        /// <param name="maxHistory">保持する履歴数です。</param>
        public SheetUndoHandler(
            SheetUndoBuffer buffer,
            ISheetUndoSerializer<TRowData> serializer,
            ISheetUndoContext<TRowData> context,
            int maxHistory)
        {
            _buffer = buffer;
            _serializer = serializer;
            _context = context;
            _maxHistory = Math.Max(1, maxHistory);

            UnityUndo.undoRedoPerformed += ApplySnapshot;
        }

        /// <summary>
        /// Undo記録を開始します。
        /// </summary>
        /// <param name="actionName">記録名です。</param>
        public void Record(string actionName)
        {
            if (_isDisposed || _isApplyingUndo || _buffer == null)
            {
                return;
            }

            UnityUndo.RecordObject(_buffer, actionName);
        }

        /// <summary>
        /// 現在の状態をUndoスナップショットとして記録します。
        /// </summary>
        public void CaptureSnapshot()
        {
            if (_isDisposed || _isApplyingUndo || _buffer == null || _serializer == null || _context == null)
            {
                return;
            }

            var snapshot = CreateSnapshot();
            if (snapshot == null)
            {
                return;
            }

            // NOTE: Undo適用中の再記録を避けます。
            PushSnapshot(snapshot);
            _buffer.Revision++;
            EditorUtility.SetDirty(_buffer);
        }

        /// <summary>
        /// 現在のUndoスナップショットを適用します。
        /// </summary>
        public void ApplySnapshot()
        {
            if (_isDisposed || _buffer == null || _serializer == null || _context == null)
            {
                return;
            }

            var snapshots = _buffer.Snapshots;
            if (snapshots == null || snapshots.Count == 0)
            {
                return;
            }

            var index = _buffer.CurrentIndex;
            if (index < 0 || index >= snapshots.Count)
            {
                return;
            }

            _isApplyingUndo = true;
            try
            {
                var snapshot = snapshots[index];
                var rowDataList = _serializer.Deserialize(snapshot.rowDataSnapshot) ?? new List<TRowData>();
                var state = new SheetUndoState<TRowData>(
                    rowDataList,
                    snapshot.rowIds ?? Array.Empty<int>(),
                    snapshot.searchString ?? string.Empty,
                    snapshot.sortedColumnIndex,
                    snapshot.sortAscending,
                    snapshot.selection ?? Array.Empty<int>());
                _context.ApplyState(state);
            }
            finally
            {
                _isApplyingUndo = false;
            }
        }

        private SheetUndoSnapshot CreateSnapshot()
        {
            var state = _context.CaptureState();
            if (state == null)
            {
                return null;
            }

            var rowDataSnapshot = _serializer.Serialize(state.RowDataList ?? new List<TRowData>());
            var rowIds = CopyIds(state.RowIds);
            var search = state.SearchString ?? string.Empty;
            var selection = CopyIds(state.Selection);

            return new SheetUndoSnapshot
            {
                rowDataSnapshot = rowDataSnapshot,
                rowIds = rowIds,
                searchString = search,
                sortedColumnIndex = state.SortedColumnIndex,
                sortAscending = state.SortAscending,
                selection = selection
            };
        }

        private static int[] CopyIds(int[] identifiers)
        {
            if (identifiers == null || identifiers.Length == 0)
            {
                return Array.Empty<int>();
            }

            var result = new int[identifiers.Length];
            Array.Copy(identifiers, result, identifiers.Length);
            return result;
        }

        private void PushSnapshot(SheetUndoSnapshot snapshot)
        {
            var snapshots = _buffer.Snapshots;
            if (snapshots.Count < _maxHistory)
            {
                snapshots.Add(snapshot);
                _buffer.Head = snapshots.Count - 1;
                _buffer.Count = snapshots.Count;
                _buffer.CurrentIndex = _buffer.Head;
                return;
            }

            if (_buffer.Head < 0 || _buffer.Head >= _maxHistory)
            {
                _buffer.Head = _maxHistory - 1;
            }

            // NOTE: リングバッファとして上書きし、履歴上限を維持します。
            var nextHead = (_buffer.Head + 1) % _maxHistory;
            snapshots[nextHead] = snapshot;
            _buffer.Head = nextHead;
            _buffer.Count = _maxHistory;
            _buffer.CurrentIndex = _buffer.Head;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            UnityUndo.undoRedoPerformed -= ApplySnapshot;
            _isDisposed = true;
        }
    }
}
