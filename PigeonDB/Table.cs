namespace PigeonDB
{
    internal sealed class Table
    {
        public const int PageSize = 4096;
        public const int MaxPages = 100;
        public const int RowsPerPage = PageSize / Row.Size;
        public const int MaxRows = MaxPages * RowsPerPage;

        private readonly byte[]?[] pages=new byte[MaxPages][];

        public int NumRows { get; private set; }
        public bool IsFull => NumRows >= MaxRows;
        private Span<byte> GetRowSpan(int rowNumber)
        {
            if (rowNumber < 0 || rowNumber>NumRows)
            {
                throw new ArgumentOutOfRangeException(nameof(rowNumber));
            }
            int PageNumber = rowNumber / RowsPerPage;
            int RowIndex=rowNumber % RowsPerPage;
            
            if (RowIndex == 0 && pages[PageNumber]==null)
            {
                pages[PageNumber]=new byte[PageSize];
            }
            return pages[PageNumber].AsSpan(RowIndex*Row.Size,Row.Size);
        }
        
        public bool InsertRow(Row row, out string s)
        {
            if (IsFull)
            {
                s = "Table is full, insert is unsuccessful!";
                return false;
            }
            row.Serialize(GetRowSpan(NumRows));
            NumRows++;
            s = "Operation successful!";
            return true;
        }
        public IEnumerable<Row> Select()
        {
            for (int i = 0; i < NumRows; i++)
            {
                yield return Row.Deserialize(GetRowSpan(i));
            }
        }
    }
}
