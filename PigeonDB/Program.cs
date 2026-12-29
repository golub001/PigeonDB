namespace PigeonDB;
internal class Program
{
    private static int Main(string[] args)
    {
        Table table=new Table("pigeondb");
        string? userInput;
        while (true)
        {
            Console.Write("db > ");
            userInput = Console.ReadLine();
            if (userInput == null) return 0;
            if (string.IsNullOrWhiteSpace(userInput)) continue;
            if (userInput.StartsWith("."))
            {
                switch (userInput)
                {
                    case ".exit":
                        table.Save();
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
                Statement? statement = Statement.PrepareStatement(userInput,out string errorMessage);
                if (statement == null) Console.WriteLine(errorMessage);
                else
                {
                    Execute(statement, table);
                }
            }

        }
    }
    private static bool Execute(Statement statement, Table table)
    {
        switch (statement.Type)
        {
            case StatementType.Insert:
                bool check= table.InsertRow(statement.RowInput!, out string s);
                Console.WriteLine(s);
                return check;
            case StatementType.Select:
                foreach(Row row in table.Select())
                {
                    Console.WriteLine(row.ToString());
                }
                return true;
            default: return false;
        }
    }
}