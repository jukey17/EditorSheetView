using System;
using System.Collections.Generic;
using Jukey17Games.Utilities.EditorSheetView.Editor.Internal;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public partial class SheetTreeView<TRowData>
    {
        private abstract class AdapterBase
        {
            protected readonly SheetTreeView<TRowData> Owner;

            protected AdapterBase(SheetTreeView<TRowData> owner)
            {
                Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            }
        }

        private sealed class SheetSortStateActionsAdapter : AdapterBase, ISheetSortStateActions
        {
            public SheetSortStateActionsAdapter(SheetTreeView<TRowData> owner)
                : base(owner)
            {
            }

            public void Reload()
            {
                Owner.Reload();
            }

            public void UpdateSelection()
            {
                var selectionIds = Owner.state.selectedIDs?.ToArray();
                Owner.SetSelectionArray(selectionIds);
            }
        }

        private sealed class SheetRowContextMenuActionsAdapter : AdapterBase, ISheetRowContextMenuActions
        {
            public SheetRowContextMenuActionsAdapter(SheetTreeView<TRowData> owner)
                : base(owner)
            {
            }

            public void SetSelection(IList<int> selection)
            {
                Owner.SetSelectionFromContextAction(selection);
            }

            public void Reload()
            {
                Owner.Reload();
            }
        }

        private sealed class SheetContextMenuActionsAdapter : AdapterBase, ISheetContextMenuActions
        {
            public SheetContextMenuActionsAdapter(SheetTreeView<TRowData> owner)
                : base(owner)
            {
            }

            public IList<int> GetSelection()
            {
                return Owner.GetSelection();
            }

            public void RemoveSelectedRows()
            {
                Owner.RemoveSelectedRows();
            }
        }

        private sealed class SheetCommandEventActionsAdapter : AdapterBase, ISheetCommandEventActions
        {
            public SheetCommandEventActionsAdapter(SheetTreeView<TRowData> owner)
                : base(owner)
            {
            }

            public bool HasFocus()
            {
                return Owner.HasFocus();
            }

            public IList<int> GetSelection()
            {
                return Owner.GetSelection();
            }

            public bool CanPasteRowsFromClipboard()
            {
                return Owner._rowContextMenuActions.CanPasteRowsFromClipboard();
            }

            public void CopySelectedRowsToClipboard()
            {
                Owner.CopySelectedRowsToClipboard();
            }

            public void PasteRowsFromClipboard()
            {
                Owner.PasteRowsFromClipboard();
            }

            public void DuplicateSelectedRows(IList<int> selection)
            {
                Owner._rowContextMenuActions.DuplicateSelectedRows(selection);
            }

            public void RemoveSelectedRows()
            {
                Owner.RemoveSelectedRows();
            }
        }
    }
}
