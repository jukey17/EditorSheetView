namespace Jukey17Games.Utilities.EditorSheetView.Editor.UndoSystem
{
    public interface ISheetUndoContext<TRowData>
    {
        SheetUndoState<TRowData> CaptureState();

        void ApplyState(SheetUndoState<TRowData> state);
    }
}
