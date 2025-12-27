namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultSheetRowDataFactory<TRowData> : ISheetRowDataFactory<TRowData>
        where TRowData : new()
    {
        public TRowData CreateDefault()
        {
            return new TRowData();
        }
    }
}
