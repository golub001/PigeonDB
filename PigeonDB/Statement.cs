using System.Text;

namespace PigeonDB;
internal class Statement
{
    public StatementType Type { get; set; }
    public Row? RowInput { get; set; }

    public static Statement? PrepareStatement(string userInput, out string errorMessage)
    {
        errorMessage = "";
        string[] input = userInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (input[0]=="insert")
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
            if(Encoding.UTF8.GetByteCount(input[3]) > Row.EmailSize)
            {
                errorMessage = "Email needs to be at most 255 bytes";
                return null;
            }
            return new Statement() { Type = StatementType.Insert, RowInput = new Row(value, input[2], input[3]) };
        }
        if (input[0] == "select")
        {
            if (input.Length != 1)
            {
                errorMessage = "Select needs to have no arguments";
                return null;
            }
            return new Statement() { Type = StatementType.Select };
        }
        errorMessage = "Command is not either insert or select";
        return null;
    }
}




