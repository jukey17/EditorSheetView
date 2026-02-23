using System;
using NUnit.Framework;
using UnityEditor;
using Jukey17Games.Utilities.EditorSheetView.Editor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor.Tests
{
    /// <summary>
    /// <see cref="ISheetViewStateStorage"/> 実装の永続化動作を検証するテストです。
    /// </summary>
    public sealed class SheetViewStateStorageTests
    {
        private const string SessionExistsSuffix = ".__EditorSheetView.Exists";

        [Test]
        public void EditorPrefsStorage_SetAndGet_RoundTripsValue()
        {
            // Arrange: 準備します。
            var storage = new EditorPrefsSheetViewStateStorage();
            var key = $"EditorSheetView.Tests.Storage.EditorPrefs.{Guid.NewGuid()}";
            const string expected = "value";

            try
            {
                // Act: 実行します。
                storage.SetString(key, expected);
                var exists = storage.TryGetString(key, out var actual);

                // Assert: 検証します。
                Assert.That(exists, Is.True);
                Assert.That(actual, Is.EqualTo(expected));
            }
            finally
            {
                EditorPrefs.DeleteKey(key);
            }
        }

        [Test]
        public void SessionStateStorage_SetAndGet_RoundTripsValue()
        {
            // Arrange: 準備します。
            var storage = new SessionStateSheetViewStateStorage();
            var key = $"EditorSheetView.Tests.Storage.Session.{Guid.NewGuid()}";
            const string expected = "value";

            try
            {
                // Act: 実行します。
                storage.SetString(key, expected);
                var exists = storage.TryGetString(key, out var actual);

                // Assert: 検証します。
                Assert.That(exists, Is.True);
                Assert.That(actual, Is.EqualTo(expected));
            }
            finally
            {
                SessionState.EraseString(key);
                SessionState.EraseBool($"{key}{SessionExistsSuffix}");
            }
        }
    }
}
