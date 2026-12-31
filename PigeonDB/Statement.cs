using System.Text;

namespace PigeonDB;
internal class Statement
{
    public StatementType Type { get; init; }
    public Row? RowInput { get; init; }
    public int? Id { get; init; }
    public static Statement? PrepareStatement(string userInput, out string errorMessage)
    {
        errorMessage = "";
        string[] input = userInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (input[0] == "insert")
        {
            if (input.Length != 4)
            {
                errorMessage = "Wrong number of arguments";
                return null;
            }

            if (!int.TryParse(input[1], out int value))
            {
                errorMessage = "Id needs to be a number";
                return null;
            }
            if (value < 0)
            {
                errorMessage = "Id needs not to be a negative number";
                return null;
            }
            if (Encoding.UTF8.GetByteCount(input[2]) > Row.UsernameSize)
            {
                errorMessage = "Username needs to be at most 32 bytes";
                return null;
            }
            if (Encoding.UTF8.GetByteCount(input[3]) > Row.EmailSize)
            {
                errorMessage = "Email needs to be at most 255 bytes";
                return null;
            }
            return new Statement() { Type = StatementType.Insert, RowInput = new Row(value, input[2], input[3]) };
        }
        if (input[0] == "select")
        {
            if (input.Length > 2)
            {
                errorMessage = "Select can have no more than 1 argument";
                return null;
            }
            if (input.Length == 1)
            {
                return new Statement() { Type = StatementType.Select };
            }

            if (int.TryParse(input[1], out int id))
            {
                return new Statement { Type = StatementType.Select, Id = id };
            }
            else
            {
                errorMessage = "Id needs to be a number";
                return null;
            }
        }
        if (input[0] == "delete")
        {
            if (input.Length > 2 || input.Length==1)
            {
                errorMessage = "Delete needs 1 argument";
                return null;
            }
            if (int.TryParse(input[1], out int id))
            {
                return new Statement{ Type = StatementType.Delete, Id = id };
            }
            else
            {
                errorMessage = "Id needs to be a number";
                return null;
            }
        }
        errorMessage = "Command is not either insert or select";
        return null;
    }
}




