using System;
using System.Diagnostics;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Runtime
{
    [AttributeUsage(AttributeTargets.Class)]
    [Conditional("UNITY_EDITOR")]
    public sealed class SheetUsePropertiesAttribute : Attribute
    {
        public BindingFlags BindingFlags { get; }

        public SheetUsePropertiesAttribute()
            : this(BindingFlags.Instance | BindingFlags.Public)
        {
        }

        public SheetUsePropertiesAttribute(BindingFlags bindingFlags)
        {
            BindingFlags = bindingFlags;
        }
    }
}
