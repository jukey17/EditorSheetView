using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal interface ISheetCommandEventActions
    {
        bool HasFocus();
        IList<int> GetSelection();
        bool CanPasteRowsFromClipboard();
        void CopySelectedRowsToClipboard();
        void PasteRowsFromClipboard();
        void DuplicateSelectedRows(IList<int> selection);
        void RemoveSelectedRows();
    }

    internal sealed class SheetCommandEventController
    {
        private readonly ISheetCommandEventActions _actions;

        public SheetCommandEventController(ISheetCommandEventActions actions)
        {
            _actions = actions ?? throw new ArgumentNullException(nameof(actions));
        }

        public void Handle(Event currentEvent)
        {
            if (currentEvent == null || !_actions.HasFocus())
            {
                return;
            }

            if (currentEvent.type == EventType.ValidateCommand)
            {
                if (CanExecuteCommand(currentEvent.commandName))
                {
                    currentEvent.Use();
                }

                return;
            }

            if (currentEvent.type != EventType.ExecuteCommand)
            {
                return;
            }

            if (!CanExecuteCommand(currentEvent.commandName))
            {
                return;
            }

            switch (currentEvent.commandName)
            {
                case "Copy":
                    _actions.CopySelectedRowsToClipboard();
                    break;
                case "Paste":
                    _actions.PasteRowsFromClipboard();
                    break;
                case "Duplicate":
                    _actions.DuplicateSelectedRows(_actions.GetSelection());
                    break;
                case "Delete":
                case "SoftDelete":
                    _actions.RemoveSelectedRows();
                    break;
                default:
                    return;
            }

            currentEvent.Use();
        }

        private bool CanExecuteCommand(string commandName)
        {
            var selection = _actions.GetSelection();
            var hasSelection = selection is { Count: > 0 };

            return commandName switch
            {
                "Copy" => hasSelection,
                "Paste" => _actions.CanPasteRowsFromClipboard(),
                "Duplicate" => hasSelection,
                "Delete" => hasSelection,
                "SoftDelete" => hasSelection,
                _ => false
            };
        }
    }
}
