namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] hello = { "H", "e", "l", "l", "o" };

            foreach (var letter in hello)
            {
                Console.Write(letter);
            }

            Console.WriteLine(" ");
            Console.WriteLine("------------------------");

            for (int i = 0; i < hello.Length; i++)
            {
                Console.Write(hello[i]);
            }
        }
    }
}
