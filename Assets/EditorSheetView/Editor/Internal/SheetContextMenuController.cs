using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal interface ISheetContextMenuActions
    {
        IList<int> GetSelection();
        void RemoveSelectedRows();
    }

    internal sealed class SheetContextMenuController<TRowData>
    {
        private readonly SheetRowStore<TRowData> _rowStore;
        private readonly SheetRowContextMenuActions<TRowData> _rowContextMenuActions;
        private readonly ISheetContextMenuActions _actions;

        
        public SheetContextMenuController(
            ISheetContextMenuActions actions,
            SheetRowStore<TRowData> rowStore,
            SheetRowContextMenuActions<TRowData> rowContextMenuActions)
        {
            _actions = actions ?? throw new ArgumentNullException(nameof(actions));
            _rowStore = rowStore ?? throw new ArgumentNullException(nameof(rowStore));
            _rowContextMenuActions = rowContextMenuActions ?? throw new ArgumentNullException(nameof(rowContextMenuActions));
        }

        public void ShowForRow(int id)
        {
            if (!_rowStore.TryGetRowIndex(id, out _))
            {
                return;
            }

            var selection = _actions.GetSelection();
            var useSelection = selection is { Count: > 1 }
                               && SheetRowContextMenuActions<TRowData>.SelectionContains(selection, id);

            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Copy"), false, () =>
            {
                if (useSelection)
                {
                    _rowContextMenuActions.CopyRows(selection);
                    return;
                }

                _rowContextMenuActions.CopyRow(id);
            });

            if (_rowContextMenuActions.CanPasteRowsFromClipboard())
            {
                menu.AddItem(new GUIContent("Paste"), false, () =>
                {
                    if (useSelection)
                    {
                        _rowContextMenuActions.PasteRowsAfterSelection(selection);
                        return;
                    }

                    _rowContextMenuActions.PasteRowsAfterRow(id);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste"));
            }

            menu.AddSeparator(string.Empty);
            menu.AddItem(new GUIContent("Duplicate"), false, () =>
            {
                if (useSelection)
                {
                    _rowContextMenuActions.DuplicateSelectedRows(selection);
                    return;
                }

                _rowContextMenuActions.DuplicateRow(id);
            });
            menu.AddItem(new GUIContent("Delete"), false, () =>
            {
                if (useSelection)
                {
                    _actions.RemoveSelectedRows();
                    return;
                }

                _rowContextMenuActions.DeleteRow(id);
            });
            menu.ShowAsContext();
        }
    }
}
