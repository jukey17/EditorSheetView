using System;
using System.Reflection;
using NUnit.Framework;
using Jukey17Games.Utilities.EditorSheetView.Editor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="TypedSheetCellEditorFactory"/> の登録・解除と生成を検証するテストです。
    /// </summary>
    public sealed class TypedSheetCellEditorFactoryTests
    {
        private sealed class DummyRow
        {
            public int IntField;
            public string StringField;
        }

        private sealed class TestEditor : ISheetCellEditor
        {
            public string Id { get; }

            public TestEditor(string id)
            {
                Id = id;
            }

            public bool TryEdit(UnityEngine.Rect rect, object current, out object next)
            {
                next = current;
                return false;
            }
        }

        /// <summary>
        /// 登録済みクリエータが使用されることを確認します。
        /// </summary>
        [Test]
        public void Create_UsesRegisteredFactory()
        {
            var factory = new TypedSheetCellEditorFactory();
            factory.RegisterEditor<int>(() => new TestEditor("int"));

            var member = typeof(DummyRow).GetField(nameof(DummyRow.IntField), BindingFlags.Instance | BindingFlags.Public);
            var editor = factory.Create(member);

            Assert.That(editor, Is.TypeOf<TestEditor>());
            Assert.That(((TestEditor)editor).Id, Is.EqualTo("int"));
        }

        /// <summary>
        /// メンバー情報がクリエータに渡されることを確認します。
        /// </summary>
        [Test]
        public void Create_PassesMemberToCreator()
        {
            var factory = new TypedSheetCellEditorFactory();
            MemberInfo captured = null;
            factory.RegisterEditor<string>(member =>
            {
                captured = member;
                return new TestEditor("string");
            });

            var memberInfo = typeof(DummyRow).GetField(nameof(DummyRow.StringField), BindingFlags.Instance | BindingFlags.Public);
            factory.Create(memberInfo);

            Assert.That(captured, Is.EqualTo(memberInfo));
        }

        /// <summary>
        /// 解除後は取得できないことを確認します。
        /// </summary>
        [Test]
        public void Unregister_RemovesCreator()
        {
            var factory = new TypedSheetCellEditorFactory();
            factory.RegisterEditor<int>(() => new TestEditor("int"));

            var removed = factory.UnregisterEditor<int>();
            var exists = factory.TryGetCreator(typeof(int), out _);

            Assert.That(removed, Is.True);
            Assert.That(exists, Is.False);
        }

        /// <summary>
        /// 未登録の型で例外が発生することを確認します。
        /// </summary>
        [Test]
        public void Create_ThrowsWhenMissing()
        {
            var factory = new TypedSheetCellEditorFactory();
            var member = typeof(DummyRow).GetField(nameof(DummyRow.IntField), BindingFlags.Instance | BindingFlags.Public);

            Assert.That(() => factory.Create(member), Throws.TypeOf<NotSupportedException>());
        }
    }
}
