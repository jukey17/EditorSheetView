using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Class)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetViewUseFieldsAttribute : Attribute
    {
        public BindingFlags BindingFlags { get; }

        public SheetViewUseFieldsAttribute()
            : this(BindingFlags.Instance | BindingFlags.Public)
        {
        }

        public SheetViewUseFieldsAttribute(BindingFlags bindingFlags)
        {
            BindingFlags = bindingFlags;
        }
    }
}