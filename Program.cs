using ConsoleApp1;

class Public
{
    static void Main(string[] args)
    {
        List<ILoom> loomad = new List<ILoom>();

        while (true)
        {
            Console.WriteLine("\n=== LOOMAAED ===");
            Console.WriteLine("1 - Lisa Lõvi");
            Console.WriteLine("2 - Lisa Elevant");
            Console.WriteLine("3 - Lisa Ahv");
            Console.WriteLine("0 - Lõpeta ja kuva kokkuvõte");

            Console.Write("Valik: ");
            string valik = Console.ReadLine();

            if (valik == "1")
            {
                Console.Write("Sisesta lõvi kaal: ");
                double kaal = double.Parse(Console.ReadLine());

                loomad.Add(new Lõvi(kaal));
            }
            else if (valik == "2")
            {
                Console.Write("Sisesta elevandi kaal: ");
                double kaal;

                if (!double.TryParse(Console.ReadLine(), out kaal))
                {
                    Console.WriteLine("Vigane sisend! Kaaluks määratakse 2000 kg.");
                    kaal = 2000;
                }

                Console.Write("Sisesta kihvade pikkus: ");
                double kihvad = double.Parse(Console.ReadLine());

                loomad.Add(new Elevant(kaal, kihvad));
            }
            else if (valik == "3")
            {
                Console.Write("Sisesta banaanide arv päevas: ");
                int banaanid;

                if (!int.TryParse(Console.ReadLine(), out banaanid))
                {
                    Console.WriteLine("Vigane sisend! Banaanide arvuks määratakse 0.");
                    banaanid = 0;
                }

                loomad.Add(new Ahv(banaanid));
            }
            else if (valik == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Vale valik!");
            }
        }

        Console.WriteLine("\n=== KOKKUVÕTE ===");

        double koguToit = 0;

        foreach (ILoom loom in loomad)
        {
            loom.KuvaInfo();
            koguToit += loom.ArvutaToiduvajadus();
        }

        Console.WriteLine($"\nKOGU LOOMAAIA PÄEVANE TOIDUVAJADUS ON: {koguToit:F2} kg.");
    }

}
