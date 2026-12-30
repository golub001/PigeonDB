namespace PigeonDB
{
    internal sealed class Table:IDisposable
    {
        public const int RowsPerPage = Pager.PageSize / Row.Size;
        public const int MaxRows = Pager.MaxPages * RowsPerPage;

        public int NumRows { get; private set; }
        public bool IsFull => NumRows >= MaxRows;
        private Pager _pager;
        public Table(String fileName)
        {
            _pager=new Pager(fileName);
            NumRows=_pager.ReadRowCount();
        }
        private Span<byte> GetRowSpan(int rowNumber)
        {
            if (rowNumber < 0 || rowNumber>NumRows)
            {
                throw new ArgumentOutOfRangeException(nameof(rowNumber));
            }
            int PageNumber = rowNumber / RowsPerPage;
            int RowIndex=rowNumber % RowsPerPage;
            return _pager.GetPage(PageNumber).Slice(RowIndex * Row.Size, Row.Size);
        }
        
        public bool InsertRow(Row row, out string s)
        {
            if (IsFull)
            {
                s = "Table is full, insert is unsuccessful!";
                return false;
            }
            if (GetRowById(row.Id) != null)
            {
                s = "Row with that id already exists!";
                return false;
            }
            row.Serialize(GetRowSpan(NumRows));
            NumRows++;
            s = "Operation successful!";
            return true;
        }
        public void Save()
        {
            _pager.WriteRowCount(NumRows);
            _pager.Save();
        }
        public void Dispose()
        {
            _pager.Dispose();
        }
        public IEnumerable<Row> Select()
        {
            for (int i = 0; i < NumRows; i++)
            {
                yield return Row.Deserialize(GetRowSpan(i));
            }
        }
        public Row? GetRowById(int id)
        {
            foreach (Row row in this.Select())
            {
                if (row.Id == id)
                {
                    return row;
                }
            }
            return null;
        }
    }
}
