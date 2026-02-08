using System;
using System.Diagnostics;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    /// <summary>
    /// シート表示対象のメンバーであることを示す属性です。
    /// </summary>
    /// <remarks>
    /// 併用候補は <see cref="SheetUseFieldsAttribute"/> や <see cref="SheetUsePropertiesAttribute"/> です。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetUseMemberAttribute : Attribute
    {
    }
}
