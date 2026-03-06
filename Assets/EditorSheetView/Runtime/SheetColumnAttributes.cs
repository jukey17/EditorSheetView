using System;
using System.Diagnostics;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    /// <summary>
    /// 列の表示順を指定する属性です。
    /// </summary>
    /// <remarks>
    /// <see cref="SheetColumnWidthAttribute"/> などと併用できます。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetColumnOrderAttribute : Attribute
    {
        /// <summary>
        /// 表示順を取得します。
        /// </summary>
        public int Order { get; }

        /// <summary>
        /// 表示順を指定して初期化します。
        /// </summary>
        /// <param name="order">表示順です。</param>
        public SheetColumnOrderAttribute(int order)
        {
            Order = order;
        }
    }

    /// <summary>
    /// 列幅を指定する属性です。
    /// </summary>
    /// <remarks>
    /// <see cref="AutoResize"/> が有効な場合は初期幅として扱います。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetColumnWidthAttribute : Attribute
    {
        /// <summary>
        /// 列幅を取得します。
        /// </summary>
        public float Width { get; }

        /// <summary>
        /// 自動リサイズを行うかどうかを取得します。
        /// </summary>
        public bool AutoResize { get; }

        /// <summary>
        /// 列幅と自動リサイズの有効/無効を指定して初期化します。
        /// </summary>
        /// <param name="width">列幅です。</param>
        /// <param name="autoResize">自動リサイズを有効にするかどうかです。</param>
        public SheetColumnWidthAttribute(float width, bool autoResize = true)
        {
            Width = width;
            AutoResize = autoResize;
        }
    }

    /// <summary>
    /// 読み取り専用列として扱う属性です。
    /// </summary>
    /// <remarks>
    /// セル描画は行いますが編集は無効化します。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetReadOnlyAttribute : Attribute
    {
    }
}
