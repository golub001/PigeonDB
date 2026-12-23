namespace PigeonDB;

internal class Program
{
    private static int Main(string[] args)
    {
        string? userInput;
        while (true)
        {
            Console.Write("db > ");
            userInput=Console.ReadLine();

            switch (userInput)
            {
                case null:
                    return 1;
                case ".exit":
                    return 0;
                case ".help":
                    Console.Write("help: // to do \n");
                    break;
                default:
                    Console.WriteLine("Unrecognized command "+userInput);
                    break;
            }
        }
    }
}