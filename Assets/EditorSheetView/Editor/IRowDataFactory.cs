namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public interface IRowDataFactory<out TRowData>
    {
        public TRowData CreateDefault();
    }
}
