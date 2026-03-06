using System;
using System.Reflection;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Shared
{
    /// <summary>
    /// テストコードで使うリフレクション処理を集約するヘルパーです。
    /// </summary>
    public static class ReflectionTestHelper
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        /// <summary>
        /// インスタンスフィールド値を取得します。
        /// </summary>
        public static TValue GetFieldValue<TValue>(object target, string fieldName)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var field = target.GetType().GetField(fieldName, InstanceFlags);
            if (field == null)
            {
                throw new InvalidOperationException($"フィールドが見つかりません。Type:{target.GetType().FullName}, Field:{fieldName}");
            }

            return (TValue)field.GetValue(target);
        }

        /// <summary>
        /// インスタンスメソッドを呼び出します。
        /// </summary>
        public static object InvokeMethod(object target, string methodName, params object[] parameters)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var method = target.GetType().GetMethod(methodName, InstanceFlags);
            if (method == null)
            {
                throw new InvalidOperationException($"メソッドが見つかりません。Type:{target.GetType().FullName}, Method:{methodName}");
            }

            return method.Invoke(target, parameters);
        }

        /// <summary>
        /// 型から最初に見つかった一致型フィールド値を取得します。
        /// </summary>
        public static TValue FindFieldValueByType<TValue>(object target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var type = target.GetType();
            while (type != null)
            {
                var fields = type.GetFields(InstanceFlags);
                for (var i = 0; i < fields.Length; i++)
                {
                    if (fields[i].FieldType != typeof(TValue))
                    {
                        continue;
                    }

                    return (TValue)fields[i].GetValue(target);
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException($"型一致フィールドが見つかりません。Target:{target.GetType().FullName}, FieldType:{typeof(TValue).FullName}");
        }

        /// <summary>
        /// 型から一致名のプロパティ値を取得します。
        /// </summary>
        public static TValue GetPropertyValue<TValue>(object target, string propertyName)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var type = target.GetType();
            while (type != null)
            {
                var property = type.GetProperty(propertyName, InstanceFlags);
                if (property != null)
                {
                    return (TValue)property.GetValue(target);
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException($"プロパティが見つかりません。Type:{target.GetType().FullName}, Property:{propertyName}");
        }

        /// <summary>
        /// staticメソッドを呼び出します。
        /// </summary>
        public static object InvokeStaticMethod(Type type, string methodName, params object[] parameters)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            var method = type.GetMethod(methodName, StaticFlags);
            if (method == null)
            {
                throw new InvalidOperationException($"staticメソッドが見つかりません。Type:{type.FullName}, Method:{methodName}");
            }

            return method.Invoke(null, parameters);
        }
    }
}
