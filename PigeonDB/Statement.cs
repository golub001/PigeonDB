using System.Text;

namespace PigeonDB;
internal class Statement
{
    public StatementType Type { get; set; }
    public Row? RowInput { get; set; }

    public static Statement? PrepareStatement(string userInput)
    {
        if (userInput.StartsWith("insert"))
        {
            string[] input = userInput.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            if (input.Length != 4 || !int.TryParse(input[1], out int id) || Encoding.UTF8.GetByteCount(input[2])>Row.UsernameSize|| Encoding.UTF8.GetByteCount(input[3]) > Row.EmailSize) return null;
            return new Statement() { Type = StatementType.Insert, RowInput = new Row(id, input[2], input[3]) };
        }
        if (userInput=="select")
        {
            return new Statement() { Type = StatementType.Select };
        }
        return null;
    }
}




