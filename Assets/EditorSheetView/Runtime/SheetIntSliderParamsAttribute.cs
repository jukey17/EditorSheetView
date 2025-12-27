using System;
using System.Diagnostics;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetIntSliderParamsAttribute : Attribute
    {
        public int MinValue { get; }
        public int MaxValue { get; }
        
        public SheetIntSliderParamsAttribute(int minValue, int maxValue)
        {
            MinValue = minValue;
            MaxValue = maxValue;
        }
    }
}
