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
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();
            factory.RegisterEditor<int>(() => new TestEditor("int"));

            // Act: 実行します。
            var member = typeof(DummyRow).GetField(nameof(DummyRow.IntField), BindingFlags.Instance | BindingFlags.Public);
            var editor = factory.Create(member);

            // Assert: 検証します。
            Assert.That(editor, Is.TypeOf<TestEditor>());
            Assert.That(((TestEditor)editor).Id, Is.EqualTo("int"));
        }

        /// <summary>
        /// メンバー情報がクリエータに渡されることを確認します。
        /// </summary>
        [Test]
        public void Create_PassesMemberToCreator()
        {
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();
            MemberInfo captured = null;
            factory.RegisterEditor<string>(member =>
            {
                captured = member;
                return new TestEditor("string");
            });

            // Act: 実行します。
            var memberInfo = typeof(DummyRow).GetField(nameof(DummyRow.StringField), BindingFlags.Instance | BindingFlags.Public);
            factory.Create(memberInfo);

            // Assert: 検証します。
            Assert.That(captured, Is.EqualTo(memberInfo));
        }

        /// <summary>
        /// 解除後は取得できないことを確認します。
        /// </summary>
        [Test]
        public void Unregister_RemovesCreator()
        {
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();
            factory.RegisterEditor<int>(() => new TestEditor("int"));

            // Act: 実行します。
            var removed = factory.UnregisterEditor<int>();
            var exists = factory.TryGetCreator(typeof(int), out _);

            // Assert: 検証します。
            Assert.That(removed, Is.True);
            Assert.That(exists, Is.False);
        }

        /// <summary>
        /// 未登録の型で例外が発生することを確認します。
        /// </summary>
        [Test]
        public void Create_ThrowsWhenMissing()
        {
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();
            var member = typeof(DummyRow).GetField(nameof(DummyRow.IntField), BindingFlags.Instance | BindingFlags.Public);

            // Act/Assert: 実行結果を検証します。
            Assert.That(() => factory.Create(member), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// 未対応メンバー種別が例外になることを確認します。
        /// </summary>
        [Test]
        public void Create_ThrowsWhenMemberTypeIsUnsupported()
        {
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();
            var member = typeof(string).GetMethod(nameof(string.Clone), BindingFlags.Instance | BindingFlags.Public);

            // Act/Assert: 実行結果を検証します。
            Assert.That(() => factory.Create(member), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// 型指定登録時に型が<c>null</c>の場合はアサート例外になることを確認します。
        /// </summary>
        [Test]
        public void RegisterEditor_ThrowsAssertionException_WhenTypeIsNull()
        {
            // Arrange: 準備します。
            var factory = new TypedSheetCellEditorFactory();

            // Act/Assert: 実行結果を検証します。
            Assert.That(
                () => factory.RegisterEditor(type: null, creator: _ => new TestEditor("x")),
                Throws.TypeOf<UnityEngine.Assertions.AssertionException>());
        }
    }
}
