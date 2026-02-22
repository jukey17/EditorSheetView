using UnityEditor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="EditorPrefs"/> を利用する <see cref="ISheetViewStateStorage"/> 実装です。
    /// </summary>
    public sealed class EditorPrefsSheetViewStateStorage : ISheetViewStateStorage
    {
        /// <inheritdoc />
        public void SetString(string key, string value)
        {
            EditorPrefs.SetString(key, value ?? string.Empty);
        }

        /// <inheritdoc />
        public bool TryGetString(string key, out string value)
        {
            if (!EditorPrefs.HasKey(key))
            {
                value = null;
                return false;
            }

            value = EditorPrefs.GetString(key);
            return true;
        }
    }
}
