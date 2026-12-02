namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //naide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //massiiv e array on muutuja kus on mitu vaartust sees

            //Tuple all on viis erinevat vaartust ja selleparast saab antud
            //juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("--------------------------------");

            //naide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            //panna muutuja city for loopi sisse ja peab kuvama kõiki väärtusi massiivis

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linn: " + city[i]);
            }

            //for loopi abil kuvatakse koik city muutuja all olevad vaartused konsooli
            //kui lisan [] siis see tahendab et muutuja on massiiv ejk array

            Console.WriteLine("---------------------------------");
            //naid 3
            Console.WriteLine("Euroopa linn: " + city[3]);
            Console.WriteLine("---------------------------------");

            // naide 4
            // kasutada randomit ja kuvada konsoolis linna nimi

            Random rand = new Random();
            int num = rand.Next(0, city.Length);
            Console.WriteLine("Linn : " + city[num]);
        }
    }
}
