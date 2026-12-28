namespace PigeonDB.Tests
{
    public class RowTest {
        [Fact]
        public void SavingAndReading()
        {
            Check(1, "pera", "pera@gmail.com");
        }
        [Fact]
        public void SerbianKeyboard()
        {
            Check(5, "šika", "šikić@gmail.com");
        }
        [Fact]
        public void MaxName()
        {
            Check(5, new string('x',32), "peric@gmail.com");
        }
        [Fact]
        public void MaxEmail()
        {
            Check(5, "pera", new string('x', 255));
        }
        [Fact]
        public void MaxIntId()
        {
            Check(int.MaxValue, "pera", "peric@gmail.com");
        }
        [Fact]
        public void TwoTimesWroteInTheSameBytes()
        {
            byte[] data = new byte[Row.Size];
            Row firstRow = new Row(1, "golub", "golub@gmail.com");
            firstRow.Serialize(data);
            Row secondRow = new Row(2, "pera", "pera@gmail.com");
            secondRow.Serialize(data);
            Assert.Equal(secondRow,Row.Deserialize(data));
        }
        private void Check(int Id,string name, string email)
        {
            byte[] data = new byte[Row.Size];
            Row check=new Row(Id, name, email);
            check.Serialize(data);
            Row readRow = Row.Deserialize(data);
            Assert.Equal(check, readRow);
        }
    }
}
