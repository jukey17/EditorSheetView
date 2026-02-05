using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Class)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetUseFieldsAttribute : Attribute
    {
        public BindingFlags BindingFlags { get; }

        public SheetUseFieldsAttribute()
            : this(BindingFlags.Instance | BindingFlags.Public)
        {
        }

        public SheetUseFieldsAttribute(BindingFlags bindingFlags)
        {
            BindingFlags = bindingFlags;
        }
    }
}
