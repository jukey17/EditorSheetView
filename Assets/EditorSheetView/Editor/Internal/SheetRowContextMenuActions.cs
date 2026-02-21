using System;
using System.Collections.Generic;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal sealed class SheetRowContextMenuActions<TRowData>
    {
        private readonly SheetRowStore<TRowData> _rowStore;
        private readonly ISheetRowDataCloner<TRowData> _rowDataCloner;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly Action _reload;

        public SheetRowContextMenuActions(
            SheetRowStore<TRowData> rowStore,
            ISheetRowDataCloner<TRowData> rowDataCloner,
            ISheetUndoHandler undoHandler,
            Action reload)
        {
            _rowStore = rowStore ?? throw new ArgumentNullException(nameof(rowStore));
            _rowDataCloner = rowDataCloner ?? throw new ArgumentNullException(nameof(rowDataCloner));
            _undoHandler = undoHandler;
            _reload = reload ?? throw new ArgumentNullException(nameof(reload));
        }

        public void DuplicateRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out var index))
            {
                return;
            }

            _undoHandler?.Record("Duplicate");
            var copy = _rowDataCloner.Clone(_rowStore.GetRow(index));
            _rowStore.InsertRow(index + 1, copy);
            _reload();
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
                var copy = _rowDataCloner.Clone(_rowStore.GetRow(index));
                _rowStore.InsertRow(index + 1, copy);
            }

            _reload();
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
            _reload();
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
    }
}
