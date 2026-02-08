using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    /// <summary>
    /// <see cref="SheetColumnTargetAttribute"/> が対象とするメンバー種別を表します。
    /// </summary>
    public enum SheetColumnTargetType
    {
        /// <summary>
        /// フィールドを対象にします。
        /// </summary>
        Fields,

        /// <summary>
        /// プロパティを対象にします。
        /// </summary>
        Properties
    }

    /// <summary>
    /// シート表示対象のメンバーまたはメンバー種別を指定する属性です。
    /// </summary>
    /// <remarks>
    /// クラスに付与した場合は <see cref="TargetType"/> と <see cref="BindingFlags"/> に従って対象を決定します。
    /// フィールドまたはプロパティに付与した場合は、そのメンバーを表示対象として扱います。
    /// </remarks>
    /// <example>
    /// <code>
    /// [SheetColumnTarget]
    /// public sealed class FieldRow
    /// {
    ///     public int Id;
    ///     public string Name;
    /// }
    ///
    /// public sealed class MemberRow
    /// {
    ///     [SheetColumnTarget]
    ///     public int Id;
    ///     [SheetColumnTarget]
    ///     public string Name;
    /// }
    /// </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetColumnTargetAttribute : Attribute
    {
        /// <summary>
        /// 対象とするメンバー種別を取得します。
        /// </summary>
        public SheetColumnTargetType TargetType { get; }

        /// <summary>
        /// 対象メンバー取得に使用する <see cref="BindingFlags"/> を取得します。
        /// </summary>
        public BindingFlags BindingFlags { get; }

        /// <summary>
        /// 既定の公開インスタンスフィールドを対象に初期化します。
        /// </summary>
        public SheetColumnTargetAttribute()
            : this(SheetColumnTargetType.Fields)
        {
        }

        /// <summary>
        /// 対象とするメンバー種別と対象メンバー取得に使用する <see cref="BindingFlags"/> を指定して初期化します。
        /// </summary>
        /// <param name="targetType">対象とするメンバー種別です。</param>
        /// <param name="bindingFlags">対象メンバー取得に使用するフラグです。</param>
        public SheetColumnTargetAttribute(SheetColumnTargetType targetType, BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public)
        {
            TargetType = targetType;
            BindingFlags = bindingFlags;
        }
    }
}
