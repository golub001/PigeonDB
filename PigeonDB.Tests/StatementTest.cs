using PigeonDB;
using Xunit.Sdk;
namespace PigeonDB.Tests
{
    public class StatementTest
    {
        [Fact]
        public void GoodInsert()
        {
            Statement? statement = Statement.PrepareStatement("insert 5 pera pera@gmail.com", out string error);
            Assert.NotNull(statement);
            Assert.Equal(StatementType.Insert, statement.Type);
            Assert.Empty(error);
            Assert.Equal(5, statement.RowInput!.Id);
            Assert.Equal("pera", statement.RowInput!.Username);
            Assert.Equal("pera@gmail.com", statement.RowInput!.Email);
        }
        [Fact]
        public void GoodSelect()
        {
            Statement? statement = Statement.PrepareStatement("select", out string error);
            Assert.NotNull(statement);
            Assert.Equal(StatementType.Select, statement.Type);
            Assert.Empty(error);
        }
        [Fact] public void SelectWithMoreArguments() {

            Statement? statement = Statement.PrepareStatement("select 1 3", out string error);
            Assert.Null(statement);
            Assert.Equal("Select can have no more than 1 argument", error);
        }
        [Fact]
        public void PrepareNegativeId()
        {
            Statement? statement = Statement.PrepareStatement("insert -5 pera pera@gmail.com", out string error);
            Assert.Null(statement);
            Assert.Equal("Id needs not to be a negative number", error);
        }
        [Fact]
        public void IdAsString()
        {
            Statement? statement = Statement.PrepareStatement("insert asd pera pera@gmail.com", out string error);
            Assert.Null(statement);
            Assert.Equal("Id needs to be a number", error);
        }
        [Fact]
        public void WrongNumberOfArguments()
        {
            Statement? statement = Statement.PrepareStatement("insert pera pera@gmail.com", out string error);
            Assert.Null(statement);
            Assert.Equal("Wrong number of arguments", error);
        }
        [Fact]
        public void UnknownCommand1()
        {
            Statement? statement = Statement.PrepareStatement("asd", out string error);
            Assert.Null(statement);
            Assert.Equal("Unknown Command", error);
        }
        [Fact]
        public void UnknownCommand2()
        {
            Statement? statement = Statement.PrepareStatement("insertasd 1 pera pera@gmail.com", out string error);
            Assert.Null(statement);
            Assert.Equal("Unknown Command", error);
        }
        [Fact]
        public void NameSize()
        {
            Statement? statement1 = Statement.PrepareStatement("insert 5 12345678901234567890123456789012 pera@gmail.com", out string error1);
            Assert.NotNull(statement1);
            Assert.Equal(StatementType.Insert, statement1.Type);
            Assert.Empty(error1);

            Statement? statement2 = Statement.PrepareStatement("insert 5 123456789012345678901234567890123 pera@gmail.com", out string error2);
            Assert.Null(statement2);
            Assert.Equal("Username needs to be at most 32 bytes", error2);
        }
        [Fact]
        public void EmailSize()
        {
            string email1 = new string('x', 255);
            Statement? statement1 = Statement.PrepareStatement("insert 5 pera "+email1, out string error1);
            Assert.NotNull(statement1);
            Assert.Equal(StatementType.Insert, statement1.Type);
            Assert.Empty(error1);

            string email2 = new string('x', 256);
            Statement? statement2 = Statement.PrepareStatement("insert 5 pera "+email2, out string error2);
            Assert.Null(statement2);
            Assert.Equal("Email needs to be at most 255 bytes", error2);
        }
        [Fact]
        public void IdEquals0()
        {
            Statement? statement = Statement.PrepareStatement("insert 0 pera pera@gmail.com", out string error);
            Assert.NotNull(statement);
            Assert.Equal(StatementType.Insert, statement.Type);
            Assert.Empty(error);
        }
        [Fact]
        public void SelectStatmentWithId()
        {
            Statement? statement = Statement.PrepareStatement("select 1", out string error);
            Assert.NotNull(statement);
            Assert.Equal(StatementType.Select, statement.Type);
            Assert.Equal(1, statement.Id);
            Assert.Empty(error);
        }
        [Fact]
        public void BadSelectWithId()
        {
            Statement? statement = Statement.PrepareStatement("select asd", out string error);
            Assert.Null(statement);
            Assert.Equal("Id needs to be a number",error);
        }
        [Fact]
        public void DeleteStatement()
        {
            Statement? statement = Statement.PrepareStatement("delete 1", out string error);
            Assert.NotNull(statement);
            Assert.Equal(StatementType.Delete, statement.Type);
            Assert.Equal(1, statement.Id);
            Assert.Empty(error);
        }
        [Fact]
        public void DeleteStatementWithoutId()
        {
            Statement? statement = Statement.PrepareStatement("delete", out string error);
            Assert.Null(statement);
            Assert.Equal("Delete needs 1 argument", error);
        }
        [Fact]
        public void DeleteStatementWith2Ids()
        {
            Statement? statement = Statement.PrepareStatement("delete 1 2", out string error);
            Assert.Null(statement);
            Assert.Equal("Delete needs 1 argument", error);
        }
        [Fact]
        public void DeleteStatementWithIdAsString()
        {
            Statement? statement = Statement.PrepareStatement("delete asd", out string error);
            Assert.Null(statement);
            Assert.Equal("Id needs to be a number", error);
        }
    }
}
