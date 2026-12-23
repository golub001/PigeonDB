namespace PigeonDB;
internal class Program
{
    private static int Main(string[] args)
    {
        string? userInput;
        while (true)
        {
            Console.Write("db > ");
            userInput = Console.ReadLine();
            if (userInput == null) return 0;
            if (userInput == "") continue;
            if (userInput.StartsWith("."))
            {
                switch (userInput)
                {
                    case ".exit":
                        return 0;
                    case ".help":
                        Console.WriteLine("to do help ");
                        break;
                    default:
                        Console.WriteLine("Unrecognized command '" + userInput + "'");
                        break;
                }
            }
            else
            {
                Statement? statement = Statement.PrepareStatement(userInput);
                if (statement == null) Console.WriteLine("Unrecognized keyword at start of '" + userInput + "'");
                else
                {
                    Execute(statement);
                }
            }

        }
    }
    private static bool Execute(Statement statement)
    {
        switch (statement.Type)
        {
            case StatementType.Insert:
                Console.WriteLine("to do insert logic");
                return true;
            case StatementType.Select:
                Console.WriteLine("to do select logic");
                return true;
            default: return false;
        }
    }
}