using System.Globalization;
using ClassLibraryBanka;

namespace ConsoleBanka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ucet> ucty = new List<Ucet>();

            Console.WriteLine("ZADANI BEZNEHO UCTU");
            Console.WriteLine("Zadej cislo uctu: ");
            string cislo = Console.ReadLine() ?? "";

            Console.WriteLine("Zadej jmeno majitele");
            string majitel = Console.ReadLine() ?? "";

            double zustatek = NactiCislo("Zadejte zustatek uctu");

            Ucet u1 = new Ucet(cislo, majitel, zustatek);
            ucty.Add(u1);

            Ucet u2 = new KontokorentniUcet("22222", "Jana", 12500, 2000);
            Ucet u3 = new SporiciUcet("33333", "Marie", 4000, 2.2);
            ucty.Add(u2);
            ucty.Add(u3);

            foreach (var item in ucty)
            {
                Console.WriteLine(item);
                Console.WriteLine();
            }

        }

        static double NactiCislo(string vyzva)
        {
            while (true)
            {
                Console.WriteLine(vyzva);
                string vstup = (Console.ReadLine() ?? "").Replace(',', '.');

                if (double.TryParse(vstup, NumberStyles.Float, CultureInfo.InvariantCulture, out double cislo))
                    return cislo;

                Console.WriteLine("Neplatne cislo, zkus to znovu.");
            }
        }
    }
}
