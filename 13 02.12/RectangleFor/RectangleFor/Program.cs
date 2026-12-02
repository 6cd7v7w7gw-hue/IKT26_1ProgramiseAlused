namespace RectangleFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud!");
            Console.WriteLine("Pikkus : ");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius : ");
            double width = double.Parse(Console.ReadLine());

            for (int column = 1; column <= height; column++)
            {
                for (int row = 1; row <= width; row++)
                {
                    string mark;
                    if (column == row || column + row <= 1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
        }
    }
}
