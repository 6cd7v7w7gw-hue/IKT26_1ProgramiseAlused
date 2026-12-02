    namespace AnimalLength
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");

                string[] animals = { "Koer", "Kass", "Jänes", "Siplegasiil", "Lendorav" };

                string lastLongest = "";
                foreach (var animal in animals)
                {
                    int currLen = CheckLen(animal);
                    Console.WriteLine($"{animal} - {currLen}");

                    if (currLen >= lastLongest.Length)
                    {
                        lastLongest = animal;
                    }
                }

                Console.WriteLine("Kõige pikkem nimetus on " + lastLongest);
            }

            static int CheckLen(string animalName)
            {
                return animalName.Length;
            }
        }
    }
