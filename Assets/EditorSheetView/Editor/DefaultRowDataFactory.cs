namespace Jukey17Games.Utilities.EditorSheetView.Editor
{
    public sealed class DefaultRowDataFactory<TRowData> : IRowDataFactory<TRowData>
        where TRowData : new()
    {
        public TRowData CreateDefault()
        {
            return new TRowData();
        }
    }
}
