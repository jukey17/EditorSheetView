using System.Collections.Generic;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal sealed class SheetRowStore<TRowData>
    {
        private const string LogTag = "EditorSheetView";
        private readonly List<RowEntry> _rows = new();
        private readonly Dictionary<int, int> _idLookup = new();
        private readonly ILogger _logger;
        private int _nextRowId;

        public SheetRowStore(ILogger logger = null)
        {
            _logger = logger ?? Debug.unityLogger;
        }

        public int RowCount => _rows.Count;

        public IReadOnlyList<RowEntry> Entries => _rows;

        public TRowData[] ToArray()
        {
            var result = new TRowData[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Data;
            }

            return result;
        }

        public TRowData GetRowData(int index)
        {
            return _rows[index].Data;
        }

        public void AddRowData(TRowData rowData)
        {
            _rows.Add(new RowEntry(rowData, GenerateRowId()));
        }

        public void AddRangeRowData(IEnumerable<TRowData> rowDataCollection)
        {
            if (rowDataCollection == null)
            {
                return;
            }

            foreach (var rowData in rowDataCollection)
            {
                _rows.Add(new RowEntry(rowData, GenerateRowId()));
            }
        }

        public bool RemoveRowData(TRowData rowData)
        {
            var comparer = EqualityComparer<TRowData>.Default;
            for (var i = 0; i < _rows.Count; i++)
            {
                if (comparer.Equals(_rows[i].Data, rowData))
                {
                    _rows.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public int RemoveRowsByIndices(IList<int> indices)
        {
            if (indices == null || indices.Count == 0)
            {
                return 0;
            }

            var removedCount = 0;
            // NOTE: 削除時のインデックスずれを防ぐため後ろから削除します。
            for (var i = indices.Count - 1; i >= 0; i--)
            {
                _rows.RemoveAt(indices[i]);
                removedCount++;
            }

            return removedCount;
        }

        public void ClearRows()
        {
            _rows.Clear();
        }

        public void SetRowDataList(List<TRowData> rowDataList)
        {
            _rows.Clear();
            if (rowDataList == null)
            {
                return;
            }

            foreach (var rowData in rowDataList)
            {
                _rows.Add(new RowEntry(rowData, GenerateRowId()));
            }
        }

        public void SetRowDataList(List<TRowData> rowDataList, List<int> rowIds)
        {
            _rows.Clear();
            if (rowDataList == null)
            {
                return;
            }

            if (rowIds != null && rowIds.Count == rowDataList.Count)
            {
                var maxId = _nextRowId;
                for (var i = 0; i < rowDataList.Count; i++)
                {
                    var id = rowIds[i];
                    _rows.Add(new RowEntry(rowDataList[i], id));
                    if (id > maxId)
                    {
                        maxId = id;
                    }
                }

                _nextRowId = maxId;
                return;
            }

            if (rowIds is { Count: > 0 })
            {
                _logger.LogWarning(LogTag, "Row id count does not match row count. Generating new ids.");
            }

            // NOTE: 行IDが不整合な場合は再生成して整合性を保ちます。
            foreach (var rowData in rowDataList)
            {
                _rows.Add(new RowEntry(rowData, GenerateRowId()));
            }
        }

        public int[] GetRowIdArray()
        {
            var result = new int[_rows.Count];
            for (var i = 0; i < _rows.Count; i++)
            {
                result[i] = _rows[i].Id;
            }

            return result;
        }

        public bool TryGetRowIndex(int id, out int index)
        {
            BuildIdLookup();
            return _idLookup.TryGetValue(id, out index);
        }

        public void BuildIdLookup()
        {
            _idLookup.Clear();

            for (var i = 0; i < _rows.Count; i++)
            {
                var id = _rows[i].Id;
                if (_idLookup.TryAdd(id, i))
                {
                    continue;
                }

                // WARN: 重複IDは表示や選択の整合性が崩れるためエラーを記録します。
                _logger.LogError(LogTag, $"Duplicate row id detected: {id}");
            }
        }

        public bool TryGetPrimaryIndex(int id, out int index)
        {
            return _idLookup.TryGetValue(id, out index);
        }

        public List<int> CollectIndicesByRowIds(IList<int> rowIds)
        {
            var result = new List<int>();
            if (rowIds == null || rowIds.Count == 0)
            {
                return result;
            }

            BuildIdLookup();
            foreach (var id in rowIds)
            {
                if (_idLookup.TryGetValue(id, out var index))
                {
                    result.Add(index);
                }
            }

            return result;
        }

        public void InsertRow(int index, TRowData rowData)
        {
            _rows.Insert(index, new RowEntry(rowData, GenerateRowId()));
        }

        public void RemoveAt(int index)
        {
            _rows.RemoveAt(index);
        }

        public void SortRows(ISheetColumn column, bool ascending)
        {
            _rows.Sort((a, b) =>
            {
                var result = column.Compare(a.Data, b.Data);
                return ascending ? result : -result;
            });
        }

        private int GenerateRowId()
        {
            return ++_nextRowId;
        }

        public readonly struct RowEntry
        {
            public readonly TRowData Data;
            public readonly int Id;

            public RowEntry(TRowData data, int id)
            {
                Data = data;
                Id = id;
            }
        }
    }
}

