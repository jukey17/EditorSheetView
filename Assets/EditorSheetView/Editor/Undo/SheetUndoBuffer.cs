using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    [Serializable]
    public sealed class SheetUndoSnapshot
    {
        public string rowsSnapshot;
        public string searchString;
        public int sortedColumnIndex = -1;
        public bool sortAscending = true;
        public int[] selection = new int[0];
    }

    public sealed class SheetUndoBuffer : ScriptableObject
    {
        [SerializeField] private List<SheetUndoSnapshot> _snapshots = new();
        [SerializeField] private int _head = -1;
        [SerializeField] private int _count;
        [SerializeField] private int _currentIndex = -1;
        [SerializeField] private int _revision;

        public List<SheetUndoSnapshot> Snapshots => _snapshots;

        public int Head
        {
            get => _head;
            set => _head = value;
        }

        public int Count
        {
            get => _count;
            set => _count = value;
        }

        public int CurrentIndex
        {
            get => _currentIndex;
            set => _currentIndex = value;
        }

        public int Revision
        {
            get => _revision;
            set => _revision = value;
        }
    }
}
