using UnityEditor;

namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    /// <summary>
    /// <see cref="SessionState"/> を利用する <see cref="ISheetViewStateStorage"/> 実装です。
    /// </summary>
    public sealed class SessionStateSheetViewStateStorage : ISheetViewStateStorage
    {
        private const string ExistsSuffix = ".__EditorSheetView.Exists";

        /// <inheritdoc />
        public void SetString(string key, string value)
        {
            SessionState.SetString(key, value ?? string.Empty);
            SessionState.SetBool(GenerateExistsKey(key), true);
        }

        /// <inheritdoc />
        public bool TryGetString(string key, out string value)
        {
            if (!SessionState.GetBool(GenerateExistsKey(key), false))
            {
                value = null;
                return false;
            }

            value = SessionState.GetString(key, string.Empty);
            return true;
        }

        private static string GenerateExistsKey(string key)
        {
            return $"{key}{ExistsSuffix}";
        }
    }
}
