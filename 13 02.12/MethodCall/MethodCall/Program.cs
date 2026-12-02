namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello or goodbye");

            if (Console.ReadLine() == "hello")
            {
                SayHello();
            }
            else
            {
                SayGoodbye();
            }

        }

        static void SayHello()
        {
            Console.WriteLine("Hello");
        }
        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
