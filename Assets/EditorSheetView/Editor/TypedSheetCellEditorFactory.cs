using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Assertions;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// 型ごとのセルエディタ生成を管理するファクトリです。
    /// </summary>
    public sealed class TypedSheetCellEditorFactory : ISheetCellEditorFactory
    {
        private sealed class FuncSheetCellEditorCreator : ISheetCellEditorCreator
        {
            private readonly Func<MemberInfo, ISheetCellEditor> _creator;

            public FuncSheetCellEditorCreator(Func<MemberInfo, ISheetCellEditor> creator)
            {
                _creator = creator;
            }

            public ISheetCellEditor Create(MemberInfo member)
            {
                return _creator(member);
            }
        }

        private readonly Dictionary<Type, ISheetCellEditorCreator> _editorCreators = new();

        /// <summary>
        /// 型指定でセルエディタ生成処理を登録します。
        /// </summary>
        /// <typeparam name="T">対象型です。</typeparam>
        /// <param name="creator">セルエディタ生成処理です。</param>
        public void RegisterEditor<T>(Func<ISheetCellEditor> creator)
        {
            RegisterEditor(typeof(T), _ => creator());
        }

        /// <summary>
        /// 型指定でメンバー参照付きのセルエディタ生成処理を登録します。
        /// </summary>
        /// <typeparam name="T">対象型です。</typeparam>
        /// <param name="creator">セルエディタ生成処理です。</param>
        public void RegisterEditor<T>(Func<MemberInfo, ISheetCellEditor> creator)
        {
            RegisterEditor(typeof(T), creator);
        }

        /// <summary>
        /// 型指定でセルエディタ生成クリエータを登録します。
        /// </summary>
        /// <typeparam name="T">対象型です。</typeparam>
        /// <param name="creator">セルエディタ生成クリエータです。</param>
        public void RegisterEditor<T>(ISheetCellEditorCreator creator)
        {
            RegisterEditor(typeof(T), creator);
        }

        /// <summary>
        /// 型指定でメンバー参照付きのセルエディタ生成処理を登録します。
        /// </summary>
        /// <param name="type">対象型です。</param>
        /// <param name="creator">セルエディタ生成処理です。</param>
        public void RegisterEditor(Type type, Func<MemberInfo, ISheetCellEditor> creator)
        {
            RegisterEditor(type, new FuncSheetCellEditorCreator(creator));
        }

        /// <summary>
        /// 型指定でセルエディタ生成クリエータを登録します。
        /// </summary>
        /// <param name="type">対象型です。</param>
        /// <param name="creator">セルエディタ生成クリエータです。</param>
        public void RegisterEditor(Type type, ISheetCellEditorCreator creator)
        {
            Assert.IsNotNull(type);
            Assert.IsNotNull(creator);
            _editorCreators[type] = creator;
        }

        /// <summary>
        /// 型指定で登録済みエディタを解除します。
        /// </summary>
        /// <typeparam name="T">対象型です。</typeparam>
        /// <returns>解除に成功した場合はtrueを返却します。</returns>
        public bool UnregisterEditor<T>()
        {
            return _editorCreators.Remove(typeof(T));
        }

        /// <summary>
        /// 型指定で登録済みエディタを解除します。
        /// </summary>
        /// <param name="type">対象型です。</param>
        /// <returns>解除に成功した場合はtrueを返却します。</returns>
        public bool UnregisterEditor(Type type)
        {
            return _editorCreators.Remove(type);
        }

        /// <summary>
        /// 型に対応するクリエータを取得します。
        /// </summary>
        /// <param name="type">対象型です。</param>
        /// <param name="creator">取得したクリエータです。</param>
        /// <returns>取得に成功した場合はtrueを返却します。</returns>
        public bool TryGetCreator(Type type, out ISheetCellEditorCreator creator)
        {
            return _editorCreators.TryGetValue(type, out creator);
        }

        /// <summary>
        /// 指定メンバーに対応するセルエディタを生成します。
        /// </summary>
        /// <param name="member">対象メンバー情報です。</param>
        /// <returns>生成したセルエディタを返却します。</returns>
        /// <exception cref="NotSupportedException">未対応のメンバー型です。</exception>
        public ISheetCellEditor Create(MemberInfo member)
        {
            Assert.IsNotNull(member);

            var type = GetValueType(member);
            if (_editorCreators.TryGetValue(type, out var creator))
            {
                return creator.Create(member);
            }

            throw new NotSupportedException($"Type:{type} is not supported.");
        }

        private static Type GetValueType(MemberInfo member)
        {
            return member switch
            {
                FieldInfo field => field.FieldType,
                PropertyInfo property => property.PropertyType,
                _ => throw new NotSupportedException($"Member:{member.MemberType} is not supported.")
            };
        }
    }
}
