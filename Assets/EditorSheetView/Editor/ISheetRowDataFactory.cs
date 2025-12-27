namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface ISheetRowDataFactory<out TRowData>
    {
        public TRowData CreateDefault();
    }
}
