namespace DataGuard.OutputServices.interactiveServices
{
    public class ConsoleInteractive : IInteractive
    {
        public string? GetInput(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Please Enter... ");
            string? input = Console.ReadLine();
            return input;
        }
        public void Display(string message)
        {
            Console.WriteLine(message);
        }
    }
}