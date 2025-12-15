using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Class)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetViewUsePropertiesAttribute : Attribute
    {
        public BindingFlags BindingFlags { get; }

        public SheetViewUsePropertiesAttribute()
            : this(BindingFlags.Instance | BindingFlags.Public)
        {
        }

        public SheetViewUsePropertiesAttribute(BindingFlags bindingFlags)
        {
            BindingFlags = bindingFlags;
        }
    }
}