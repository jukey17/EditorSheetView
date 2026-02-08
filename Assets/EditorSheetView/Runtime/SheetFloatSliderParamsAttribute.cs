using System;
using System.Diagnostics;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    /// <summary>
    /// float値スライダーの範囲を指定する属性です。
    /// </summary>
    /// <remarks>
    /// <see cref="ConditionalAttribute"/> によりエディタ環境でのみ有効です。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetFloatSliderParamsAttribute : Attribute
    {
        /// <summary>
        /// 最小値を取得します。
        /// </summary>
        public float MinValue { get; }
        /// <summary>
        /// 最大値を取得します。
        /// </summary>
        public float MaxValue { get; }

        /// <summary>
        /// スライダー範囲を指定して初期化します。
        /// </summary>
        /// <param name="minValue">最小値です。</param>
        /// <param name="maxValue">最大値です。</param>
        public SheetFloatSliderParamsAttribute(float minValue, float maxValue)
        {
            MinValue = minValue;
            MaxValue = maxValue;
        }
    }
}
