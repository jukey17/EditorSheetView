using System;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;

namespace EditorSheetViewExamples.Runtime
{
    /// <summary>
    /// 最小構成サンプル用の行データです。
    /// </summary>
    /// <remarks>
    /// <c>SheetTreeView</c> の基本的な編集対象を示すため、
    /// int、string、bool のみで構成します。
    /// </remarks>
    [Serializable]
    public sealed class MinimalData
    {
        [SerializeField, SheetColumnTarget, SheetColumnOrder(0), SheetColumnWidth(60.0f, false), SheetReadOnly]
        private int id;

        [SerializeField, SheetColumnTarget, SheetColumnOrder(1), SheetColumnWidth(180.0f)]
        private string value;

        [SerializeField, SheetColumnTarget, SheetColumnOrder(2), SheetColumnWidth(70.0f, false)]
        private bool check;

        /// <summary>
        /// 行IDを取得します。
        /// </summary>
        public int Id => id;

        /// <summary>
        /// 文字列値を取得します。
        /// </summary>
        public string Value => value;

        /// <summary>
        /// チェック値を取得します。
        /// </summary>
        public bool Check => check;

        /// <summary>
        /// 行データを初期化します。
        /// </summary>
        /// <param name="id">行IDです。</param>
        /// <param name="value">文字列値です。</param>
        /// <param name="check">チェック値です。</param>
        public MinimalData(int id, string value, bool check)
        {
            this.id = id;
            this.value = value;
            this.check = check;
        }
    }
}
