namespace PigeonDB;
internal class Program
{
    private static int Main(string[] args)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Databases");
        Directory.CreateDirectory(folder);
        using (Table table = new Table(folder+"/pigeondb"))
        {
            string? userInput;
            while (true)
            {
                Console.Write("db > ");
                userInput = Console.ReadLine();
                if (userInput == null)
                {
                    table.Save();
                    return 0;
                }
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
                    Statement? statement = Statement.PrepareStatement(userInput, out string errorMessage);
                    if (statement == null) Console.WriteLine(errorMessage);
                    else
                    {
                        Execute(statement, table);
                    }
                }
            }
        }
    }
    private static bool Execute(Statement statement, Table table)
    {
        switch (statement.Type)
        {
            case StatementType.Insert:
                bool check = table.InsertRow(statement.RowInput!, out string s);
                Console.WriteLine(s);
                return check;
            case StatementType.Select when statement.Id==null:
                foreach (Row row in table.Select())
                {
                    Console.WriteLine(row.ToString());
                }
                return true;
            case StatementType.Select when statement.Id!=null:
                Row? ro = table.GetRowById(statement.Id.Value);
                if (ro != null)
                {
                    Console.WriteLine(ro.ToString());
                }
                else
                {
                    Console.WriteLine("There isn't row with that id");
                }
                return true;
            case StatementType.Delete:
                if (table.DeleteById(statement.Id!.Value)) {
                    Console.WriteLine("Successfully deleted 1 row");
                }
                else
                {
                    Console.WriteLine("There is no row with that id");
                }
                return true;
            default: return false;
        }
    }
}