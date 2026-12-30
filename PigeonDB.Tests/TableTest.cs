using System.Diagnostics;

namespace PigeonDB.Tests
{
    public class TableTest:IDisposable
    {
        Table table;
        public TableTest() { 
            table = new Table("test");
        }
        public void Dispose()
        {
            table.Dispose();
            File.Delete("test.bin");
        }
        [Fact]
        public void TableIsEmpty()
        {
            Assert.Empty(table.Select());
            Assert.Equal(0, table.NumRows);
        }
        [Fact]
        public void Insert3()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(3, "pera", "peric@gmail");
            List<Row> list = new List<Row>(){ row1,row2,row3};
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            Assert.Equal(list, table.Select());
        }
        [Fact]
        public void CheckForNextPage()
        {
            List<Row> list=new List<Row>();
            for (int i = 0; i <= Table.RowsPerPage; i++)
            {
                Row row = new Row(i, "golub", "golub@gmail.com");
                Assert.True(table.InsertRow(row, out _));
                list.Add(row);
            }
            Assert.Equal(15, table.NumRows);
            Assert.Equal(list,table.Select());
        }
        [Fact]
        public void FullTable()
        {

            for (int i = 0; i <Table.MaxRows; i++)
            {
                Assert.True(table.InsertRow(new Row(i, "golub", "golub@gmail.com"), out _));
            }
            Assert.False(table.InsertRow(new Row(Table.MaxRows, "golub", "golub@gmail.com"),out string s));
            Assert.Equal("Table is full, insert is unsuccessful!", s);
            Assert.Equal(Table.MaxRows,table.NumRows);
        }
        [Fact]
        public void TwoTablesSafe()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(3, "pera", "peric@gmail");
            List<Row> list = new List<Row>() { row1, row2, row3 };
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            table.Save();
            table.Dispose();
            Table table2 = new Table("test");
            Assert.Equal(list, table2.Select());
            table2.Dispose();
        }
        [Fact]
        public void SelectById()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(2, "pera", "peric@gmail");
            List<Row> list = new List<Row>() { row1, row2, row3 };
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            Assert.Equal(row2,table.GetRowById(1));
        }
        [Fact]
        public void SelectByBadId()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Assert.True(table.InsertRow(row1, out _));
            Assert.Equal(1, table.NumRows);
            Assert.Null(table.GetRowById(1));
        }
        [Fact]
        public void InsertWith2SameIds()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Assert.True(table.InsertRow(row1, out _));
            Assert.Equal(1, table.NumRows);
            Row row2 = new Row(0, "mata", "mata@gmail");
            Assert.False(table.InsertRow(row2, out string s));
            Assert.Equal("Row with that id already exists!",s);
            Assert.Equal(1, table.NumRows);
        }
        [Fact]
        public void MiddleRowDelete()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(2, "pera", "peric@gmail");
            List<Row> list = new List<Row>() { row1, row2, row3 };
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            Assert.True(table.DeleteById(1));
            Assert.Equal(2, table.NumRows);
            list.RemoveAt(1);
            Assert.Equal(list, table.Select());
        }
        [Fact]
        public void LastRowDelete()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(2, "pera", "peric@gmail");
            List<Row> list = new List<Row>() { row1, row2, row3 };
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            Assert.True(table.DeleteById(2));
            Assert.Equal(2, table.NumRows);
            list.RemoveAt(2);
            Assert.Equal(list, table.Select());
        }
        [Fact]
        public void DeleteByUnknownId()
        {
            Row row1 = new Row(0, "golub", "golub@gmail");
            Row row2 = new Row(1, "mata", "mata@gmail");
            Row row3 = new Row(2, "pera", "peric@gmail");
            List<Row> list = new List<Row>() { row1, row2, row3 };
            Assert.True(table.InsertRow(list[0], out _));
            Assert.True(table.InsertRow(list[1], out _));
            Assert.True(table.InsertRow(list[2], out _));
            Assert.Equal(3, table.NumRows);
            Assert.False(table.DeleteById(5));
            Assert.Equal(3, table.NumRows);
            Assert.Equal(list, table.Select());
        }
    }
}
