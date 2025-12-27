using System;
using System.Diagnostics;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetFloatSliderParamsAttribute : Attribute
    {
        public float MinValue { get; }
        public float MaxValue { get; }

        public SheetFloatSliderParamsAttribute(float minValue, float maxValue)
        {
            MinValue = minValue;
            MaxValue = maxValue;
        }
    }
}
