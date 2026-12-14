using System.Globalization;
using ClassLibraryBanka;

namespace ConsoleBanka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ucet> ucty = new List<Ucet>();
            try
            {
                Console.WriteLine("ZADANI BEZNEHO UCTU");
                Console.WriteLine("Zadej cislo uctu: ");
                string cislo = Console.ReadLine();

                Console.WriteLine("Zadej jmeno majitele");
                string majitel = Console.ReadLine();

                Console.WriteLine("Zadejte zustatek uctu");
                double zustatek = double.Parse(Console.ReadLine());

                Ucet u1 = new Ucet(cislo, majitel, zustatek);
                ucty.Add(u1);
            }
            catch (Exception)
            {
                Console.WriteLine("Chyba pri vytvoreni ucet");
                return;
            }
            Ucet u2 = new KontokorentniUcet("22222/1234", "Jana", 12500, 2000);
            Ucet u3 = new SporiciUcet("33333/1234", "Marie", 4000, 2.2);
            ucty.Add(u2);
            ucty.Add(u3);
            Console.WriteLine("\n \n");
            foreach (var item in ucty)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("\n \n");

            ucty[0].Vlozit(1000);
            Console.WriteLine("Po vlozeni");
            Console.WriteLine(ucty[0]);
            Console.WriteLine("Po vyberech");
            Console.WriteLine(ucty[0].Vybrat(500));
            Console.WriteLine(ucty[1].Vybrat(500));
            Console.WriteLine(ucty[2].Vybrat(500));
            Console.WriteLine("Pripsani uroku");
            Console.WriteLine(ucty[0].PripsatUrok());
            Console.WriteLine(ucty[1].PripsatUrok());
            Console.WriteLine(ucty[2].PripsatUrok());

            Console.WriteLine("\n \n");
            foreach (var item in ucty)
            {
                Console.WriteLine(item);
            }
        }
    }
}