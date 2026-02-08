using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    /// <summary>
    /// シート表示に使うフィールドを指定する属性です。
    /// </summary>
    /// <remarks>
    /// 併用候補は <see cref="SheetUsePropertiesAttribute"/> や <see cref="SheetUseMemberAttribute"/> です。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetUseFieldsAttribute : Attribute
    {
        /// <summary>
        /// 対象フィールドの <see cref="BindingFlags"/> を取得します。
        /// </summary>
        public BindingFlags BindingFlags { get; }

        /// <summary>
        /// 既定の公開インスタンスフィールドを対象に初期化します。
        /// </summary>
        public SheetUseFieldsAttribute()
            : this(BindingFlags.Instance | BindingFlags.Public)
        {
        }

        /// <summary>
        /// 対象フィールドの <see cref="BindingFlags"/> を指定して初期化します。
        /// </summary>
        /// <param name="bindingFlags">対象フィールドのフラグです。</param>
        public SheetUseFieldsAttribute(BindingFlags bindingFlags)
        {
            BindingFlags = bindingFlags;
        }
    }
}
