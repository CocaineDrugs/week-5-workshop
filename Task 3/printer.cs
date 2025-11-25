namespace Task3
{
    public class Printer
    {
        public void Print(string message) =>
            Console.WriteLine($"String: {message}");

        public void Print(int number) =>
            Console.WriteLine($"Integer: {number}");

        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
                Console.WriteLine($"{i + 1}: {message}");
        }
    }
}
