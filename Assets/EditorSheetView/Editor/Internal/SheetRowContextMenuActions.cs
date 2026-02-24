using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal interface ISheetRowContextMenuActions
    {
        void SetSelection(IList<int> selection);
        void Reload();
    }

    internal sealed class SheetRowContextMenuActions<TRowData>
    {
        private const string ClipboardFormat = "EditorSheetView.RowClipboard";
        private const int ClipboardFormatVersion = 1;

        private readonly SheetRowStore<TRowData> _rowStore;
        private readonly ISheetRowDataCloner<TRowData> _rowDataCloner;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly ISheetRowContextMenuActions _actions;

        public SheetRowContextMenuActions(
            ISheetRowContextMenuActions actions,
            SheetRowStore<TRowData> rowStore,
            ISheetRowDataCloner<TRowData> rowDataCloner,
            ISheetUndoHandler undoHandler = null)
        {
            _actions = actions ?? throw new ArgumentNullException(nameof(actions));
            _rowStore = rowStore ?? throw new ArgumentNullException(nameof(rowStore));
            _rowDataCloner = rowDataCloner ?? throw new ArgumentNullException(nameof(rowDataCloner));
            _undoHandler = undoHandler;
        }

        public int CopyRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out var index))
            {
                return 0;
            }

            return WriteRowsToClipboard(new[] { _rowStore.GetRowData(index) });
        }

        public int CopyRows(IList<int> selection)
        {
            if (selection == null || selection.Count == 0)
            {
                return 0;
            }

            var indicesToCopy = _rowStore.CollectIndicesByRowIds(selection);
            if (indicesToCopy.Count == 0)
            {
                return 0;
            }

            // NOTE: 貼り付け時の順序を安定させるため、表示順に並べてコピーします。
            indicesToCopy.Sort();

            var rowDataList = new List<TRowData>(indicesToCopy.Count);
            for (var i = 0; i < indicesToCopy.Count; i++)
            {
                rowDataList.Add(_rowStore.GetRowData(indicesToCopy[i]));
            }

            return WriteRowsToClipboard(rowDataList);
        }

        public bool CanPasteRowsFromClipboard()
        {
            return TryReadRowsFromClipboard(out _);
        }

        public int PasteRowsAfterRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out var index))
            {
                return 0;
            }

            return PasteRows(index + 1);
        }

        public int PasteRowsAfterSelection(IList<int> selection)
        {
            var indices = _rowStore.CollectIndicesByRowIds(selection);
            if (indices.Count == 0)
            {
                return PasteRowsAtEnd();
            }

            var maxIndex = indices[0];
            for (var i = 1; i < indices.Count; i++)
            {
                if (indices[i] > maxIndex)
                {
                    maxIndex = indices[i];
                }
            }

            return PasteRows(maxIndex + 1);
        }

        public int PasteRowsAtEnd()
        {
            return PasteRows(_rowStore.RowCount);
        }

        public void DuplicateRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Duplicate");
            var copy = _rowDataCloner.Clone(_rowStore.GetRowData(index));
            _rowStore.InsertRow(index + 1, copy);
            _actions.Reload();
            _undoHandler?.CaptureSnapshot();
        }

        public void DuplicateSelectedRows(IList<int> selection)
        {
            if (selection == null || selection.Count == 0)
            {
                return;
            }

            var indicesToDuplicate = _rowStore.CollectIndicesByRowIds(selection);
            if (indicesToDuplicate.Count == 0)
            {
                return;
            }

            indicesToDuplicate.Sort();

            _undoHandler?.Record("Duplicate");
            // NOTE: 追加位置のずれを防ぐため後ろから複製します。
            for (var i = indicesToDuplicate.Count - 1; i >= 0; i--)
            {
                var index = indicesToDuplicate[i];
                var copy = _rowDataCloner.Clone(_rowStore.GetRowData(index));
                _rowStore.InsertRow(index + 1, copy);
            }

            _actions.Reload();
            _undoHandler?.CaptureSnapshot();
        }

        public void DeleteRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Delete");
            _rowStore.RemoveAt(index);
            _actions.Reload();
            _undoHandler?.CaptureSnapshot();
        }

        public static bool SelectionContains(IList<int> selection, int id)
        {
            if (selection == null)
            {
                return false;
            }

            for (var i = 0; i < selection.Count; i++)
            {
                if (selection[i] == id)
                {
                    return true;
                }
            }

            return false;
        }

        private static int WriteRowsToClipboard(IReadOnlyList<TRowData> rowDataList)
        {
            if (rowDataList == null || rowDataList.Count == 0)
            {
                return 0;
            }

            var payload = new RowClipboardPayload
            {
                format = ClipboardFormat,
                version = ClipboardFormatVersion,
                rowType = typeof(TRowData).FullName,
                rowDataList = new List<TRowData>(rowDataList)
            };
            EditorGUIUtility.systemCopyBuffer = JsonUtility.ToJson(payload);
            return rowDataList.Count;
        }

        private int PasteRows(int insertIndex)
        {
            if (!TryReadRowsFromClipboard(out var rowDataList) || rowDataList.Count == 0)
            {
                return 0;
            }

            var clampedInsertIndex = insertIndex;
            if (clampedInsertIndex < 0)
            {
                clampedInsertIndex = 0;
            }
            else if (clampedInsertIndex > _rowStore.RowCount)
            {
                clampedInsertIndex = _rowStore.RowCount;
            }

            _undoHandler?.Record("Paste");

            var pastedCount = rowDataList.Count;
            for (var i = 0; i < pastedCount; i++)
            {
                var copy = _rowDataCloner.Clone(rowDataList[i]);
                _rowStore.InsertRow(clampedInsertIndex + i, copy);
            }

            var pastedRowIds = new List<int>(pastedCount);
            for (var i = 0; i < pastedCount; i++)
            {
                pastedRowIds.Add(_rowStore.Entries[clampedInsertIndex + i].Id);
            }

            _actions.Reload();
            _actions.SetSelection(pastedRowIds);
            _undoHandler?.CaptureSnapshot();
            return pastedCount;
        }

        private static bool TryReadRowsFromClipboard(out List<TRowData> rowDataList)
        {
            rowDataList = null;
            var json = EditorGUIUtility.systemCopyBuffer;
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            RowClipboardPayload payload;
            try
            {
                payload = JsonUtility.FromJson<RowClipboardPayload>(json);
            }
            catch (Exception)
            {
                return false;
            }

            if (payload == null
                || payload.format != ClipboardFormat
                || payload.version != ClipboardFormatVersion
                || payload.rowType != typeof(TRowData).FullName
                || payload.rowDataList == null
                || payload.rowDataList.Count == 0)
            {
                return false;
            }

            rowDataList = payload.rowDataList;
            return true;
        }

        [Serializable]
        private sealed class RowClipboardPayload
        {
            public string format;
            public int version;
            public string rowType;
            public List<TRowData> rowDataList;
        }
    }
}

