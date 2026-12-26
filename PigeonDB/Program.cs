namespace PigeonDB;
internal class Program
{
    private static int Main(string[] args)
    {
        Table Table=new Table();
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
                    Execute(statement, Table);
                }
            }

        }
    }
    private static bool Execute(Statement statement, Table Table)
    {
        switch (statement.Type)
        {
            case StatementType.Insert:
                bool check=Table.InsertRow(statement.RowInput!, out string s);
                Console.WriteLine(s);
                return check;
            case StatementType.Select:
                foreach(Row row in Table.Select())
                {
                    Console.WriteLine(row.ToString());
                }
                return true;
            default: return false;
        }
    }
}