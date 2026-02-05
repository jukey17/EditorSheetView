namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public interface ISheetUndoHandler
    {
        void Record(string actionName);
        void CaptureSnapshot();
        void ApplySnapshot();
    }
}
