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

        private Span<byte> GetRowSpan(int RowNumber)
        {
            if (RowNumber < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(RowNumber));
            }
            int PageNumber = RowNumber / RowsPerPage;
            int RowIndex=RowNumber % RowsPerPage;
            
            if (RowIndex == 0 && pages[PageNumber]==null)
            {
                pages[PageNumber]=new byte[RowsPerPage*Row.Size];
            }
            return pages[PageNumber].AsSpan(RowIndex*Row.Size,Row.Size);
        }

    }
}
