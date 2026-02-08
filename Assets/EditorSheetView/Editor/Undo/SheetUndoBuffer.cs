using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    [Serializable]
    public sealed class SheetUndoSnapshot
    {
        public string rowsSnapshot;
        public int[] rowIds = Array.Empty<int>();
        public string searchString;
        public int sortedColumnIndex = -1;
        public bool sortAscending = true;
        public int[] selection = Array.Empty<int>();
    }

    public sealed class SheetUndoBuffer : ScriptableObject
    {
        [SerializeField] private List<SheetUndoSnapshot> snapshots = new();
        [SerializeField] private int head = -1;
        [SerializeField] private int count;
        [SerializeField] private int currentIndex = -1;
        [SerializeField] private int revision;

        public List<SheetUndoSnapshot> Snapshots => snapshots;

        public int Head
        {
            get => head;
            set => head = value;
        }

        public int Count
        {
            get => count;
            set => count = value;
        }

        public int CurrentIndex
        {
            get => currentIndex;
            set => currentIndex = value;
        }

        public int Revision
        {
            get => revision;
            set => revision = value;
        }
    }
}
