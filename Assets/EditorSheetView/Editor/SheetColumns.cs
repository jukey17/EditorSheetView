using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem;
using Jukey17Games.Utilities.EditorSheetView.Runtime;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="FieldInfo"/> を用いてセル描画と比較を行う列実装です。
    /// </summary>
    public sealed class SheetFieldColumn : ISheetColumn
    {
        private readonly FieldInfo _fieldInfo;
        private readonly ISheetCellEditor _editor;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly bool _isReadOnly;

        /// <summary>
        /// フィールド列を初期化します。
        /// </summary>
        /// <param name="fieldInfo">対象フィールド情報です。</param>
        /// <param name="editor">セルエディタです。</param>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        public SheetFieldColumn(FieldInfo fieldInfo, ISheetCellEditor editor, ISheetUndoHandler undoHandler = null)
        {
            _fieldInfo = fieldInfo;
            _editor = editor;
            _undoHandler = undoHandler;
            _isReadOnly = fieldInfo.GetCustomAttribute<SheetReadOnlyAttribute>() != null;
        }

        /// <summary>
        /// 指定矩形にフィールド値のセルを描画します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="rowData">描画対象の行データです。</param>
        public void DrawCell(Rect rect, object rowData)
        {
            using (new EditorGUI.DisabledScope(_isReadOnly))
            {
                if (_editor.TryEdit(rect, _fieldInfo.GetValue(rowData), out var next))
                {
                    if (_isReadOnly)
                    {
                        return;
                    }

                    // NOTE: 変更があった場合のみUndo履歴を更新します。
                    _undoHandler?.Record("Edit Cell");
                    _fieldInfo.SetValue(rowData, next);
                    // NOTE: 変更後状態をスナップショットとして保持します。
                    _undoHandler?.CaptureSnapshot();
                }
            }
        }

        /// <summary>
        /// 2つの行データをフィールド値で比較します。
        /// </summary>
        /// <param name="a">比較対象の行データです。</param>
        /// <param name="b">比較対象の行データです。</param>
        /// <returns>比較結果の並び順値を返却します。</returns>
        public int Compare(object a, object b)
        {
            var valueA = _fieldInfo.GetValue(a);
            var valueB = _fieldInfo.GetValue(b);
            return SheetColumnsUtility.CompareValues(valueA, valueB);
        }
    }

    /// <summary>
    /// <see cref="PropertyInfo"/> を用いてセル描画と比較を行う列実装です。
    /// </summary>
    public sealed class SheetPropertyColumn : ISheetColumn
    {
        private readonly PropertyInfo _propertyInfo;
        private readonly ISheetCellEditor _editor;
        private readonly ISheetUndoHandler _undoHandler;
        private readonly bool _isReadOnly;

        /// <summary>
        /// プロパティ列を初期化します。
        /// </summary>
        /// <param name="propertyInfo">対象プロパティ情報です。</param>
        /// <param name="editor">セルエディタです。</param>
        /// <param name="undoHandler">Undo処理のハンドラです。</param>
        public SheetPropertyColumn(PropertyInfo propertyInfo, ISheetCellEditor editor, ISheetUndoHandler undoHandler = null)
        {
            _propertyInfo = propertyInfo;
            _editor = editor;
            _undoHandler = undoHandler;
            // NOTE: getterのみのプロパティは強制的に読み取り専用扱いにします。
            _isReadOnly = !propertyInfo.CanWrite
                          || propertyInfo.GetCustomAttribute<SheetReadOnlyAttribute>() != null;
        }

        /// <summary>
        /// 指定矩形にプロパティ値のセルを描画します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="rowData">描画対象の行データです。</param>
        public void DrawCell(Rect rect, object rowData)
        {
            using (new EditorGUI.DisabledScope(_isReadOnly))
            {
                if (_editor.TryEdit(rect, _propertyInfo.GetValue(rowData), out var next))
                {
                    if (_isReadOnly)
                    {
                        return;
                    }

                    // NOTE: 変更があった場合のみUndo履歴を更新します。
                    _undoHandler?.Record("Edit Cell");
                    _propertyInfo.SetValue(rowData, next);
                    // NOTE: 変更後状態をスナップショットとして保持します。
                    _undoHandler?.CaptureSnapshot();
                }
            }
        }

        /// <summary>
        /// 2つの行データをプロパティ値で比較します。
        /// </summary>
        /// <param name="a">比較対象の行データです。</param>
        /// <param name="b">比較対象の行データです。</param>
        /// <returns>比較結果の並び順値を返却します。</returns>
        public int Compare(object a, object b)
        {
            var valueA = _propertyInfo.GetValue(a);
            var valueB = _propertyInfo.GetValue(b);
            return SheetColumnsUtility.CompareValues(valueA, valueB);
        }
    }

    /// <summary>
    /// 行削除ボタンを表示する列実装です。
    /// </summary>
    public sealed class SheetRemoveButtonColumn : ISheetColumn
    {
        private readonly GUIContent _content;
        private readonly ISheetRemoveRowHandler _handler;

        /// <summary>
        /// 既定の表示文言で削除ボタン列を初期化します。
        /// </summary>
        /// <param name="handler">削除通知のハンドラです。</param>
        public SheetRemoveButtonColumn(ISheetRemoveRowHandler handler)
        {
            _content = new GUIContent("Remove");
            _handler = handler;
        }

        /// <summary>
        /// 任意の表示文言で削除ボタン列を初期化します。
        /// </summary>
        /// <param name="content">ボタンに表示する内容です。</param>
        /// <param name="handler">削除通知のハンドラです。</param>
        public SheetRemoveButtonColumn(GUIContent content, ISheetRemoveRowHandler handler)
        {
            _content = content;
            _handler = handler;
        }

        /// <summary>
        /// 指定矩形に削除ボタンを描画します。
        /// </summary>
        /// <param name="rect">描画対象の矩形です。</param>
        /// <param name="rowData">削除対象の行データです。</param>
        public void DrawCell(Rect rect, object rowData)
        {
            if (GUI.Button(rect, _content))
            {
                _handler.OnRemove(rowData);
            }
        }

        /// <summary>
        /// 削除ボタン列の比較結果を返却します。
        /// </summary>
        /// <param name="a">比較対象の行データです。</param>
        /// <param name="b">比較対象の行データです。</param>
        /// <returns>常に同順を示す値を返却します。</returns>
        public int Compare(object a, object b)
        {
            // NOTE: 操作列は並び替え対象外とします。
            return 0;
        }
    }

    internal static class SheetColumnsUtility
    {
        internal static int CompareValues(object a, object b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            if (a is IComparable comparableA)
            {
                return comparableA.CompareTo(b);
            }

            // TODO: IComparable未実装の型に対する拡張を検討します。
            // NOTE: 比較手段がないため文字列表現で順序を決める方針です。
            return string.Compare(a.ToString(), b.ToString(), StringComparison.Ordinal);
        }
    }
}
