using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Internal
{
    internal sealed class SheetCellDrawer
    {
        private const string LogTag = "EditorSheetView";
        private const float ErrorIconSize = 16.0f;
        private const string CellErrorTooltip = "Error";
        private static readonly GUIContent CellErrorIconContent = CreateCellErrorIconContent();
        private readonly HashSet<CellKey> _loggedCellErrors = new();
        private readonly Func<int, string> _columnNameProvider;
        private readonly ILogger _logger;

        public SheetCellDrawer(Func<int, string> columnNameProvider, ILogger logger = null)
        {
            _columnNameProvider = columnNameProvider ?? throw new ArgumentNullException(nameof(columnNameProvider));
            _logger = logger ?? Debug.unityLogger;
        }

        public void DrawCellWithGuard(Rect rect, int rowId, int columnIndex, ISheetColumn column, object rowData)
        {
            var key = new CellKey(rowId, columnIndex);
            try
            {
                column.DrawCell(rect, rowData);
                // NOTE: 正常描画できたセルはログ抑制対象から外します。
                _loggedCellErrors.Remove(key);
            }
            catch (Exception ex)
            {
                if (_loggedCellErrors.Add(key))
                {
                    var columnName = _columnNameProvider(columnIndex);
                    var logMessage =
                        $"Cell draw error. RowId: {rowId}, Column: {columnName}, Exception: {ex.GetType().Name}, Message: {ex.Message}";
                    _logger.LogError(LogTag, $"{logMessage}{Environment.NewLine}{ex}");
                }

                DrawErrorIcon(rect);
            }
        }

        private static void DrawErrorIcon(Rect rect)
        {
            if (Event.current == null)
            {
                // NOTE: OnGUI外から呼ばれた場合は描画を行わないようにします。
                return;
            }

            var iconRect = new Rect(
                rect.x + (rect.width - ErrorIconSize) * 0.5f,
                rect.y + (rect.height - ErrorIconSize) * 0.5f,
                ErrorIconSize,
                ErrorIconSize);
            GUI.Label(iconRect, CellErrorIconContent);
        }

        private static GUIContent CreateCellErrorIconContent()
        {
            var icon = EditorGUIUtility.IconContent("console.erroricon.sml");
            if (icon == null || icon.image == null)
            {
                return new GUIContent("!", CellErrorTooltip);
            }

            return new GUIContent(icon.image)
            {
                tooltip = CellErrorTooltip
            };
        }

        private readonly struct CellKey : IEquatable<CellKey>
        {
            private readonly int _rowId;
            private readonly int _columnIndex;

            public CellKey(int rowId, int columnIndex)
            {
                _rowId = rowId;
                _columnIndex = columnIndex;
            }

            public bool Equals(CellKey other)
            {
                return _rowId == other._rowId && _columnIndex == other._columnIndex;
            }

            public override bool Equals(object obj)
            {
                return obj is CellKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (_rowId * 397) ^ _columnIndex;
                }
            }
        }
    }
}
