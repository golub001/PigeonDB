namespace PigeonDB;
internal class Statement
{
    public StatementType Type { get; set; }

    public static Statement? PrepareStatement(string userInput)
    {
        if (userInput.StartsWith("insert"))
        {
            return new Statement() { Type = StatementType.Insert };
        }
        if (userInput=="select")
        {
            return new Statement() { Type = StatementType.Select };
        }
        return null;
    }
}




