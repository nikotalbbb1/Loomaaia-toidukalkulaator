using ConsoleApp1;

namespace ConsoleApp1
{
    public class Lõvi : ILoom
    {
        public double Kaal { get; set; }

        public Lõvi(double kaal)
        {
            
            // Valideerimine
            if (kaal > 0 && kaal < 400)
            {
                Kaal = kaal;
            }
            else
            {
                Console.WriteLine("Viga: lõvi kaal peab olema suurem kui 0 ja väiksem kui 400 kg.");
                Kaal = 150;
            }
        }
        // Toiduvajadus
        public double ArvutaToiduvajadus()
        {
            return Kaal * 0.05;
        }
        public void KuvaInfo()
        {
            Console.WriteLine($"Lõvi | Kaal: {Kaal} kg | Toit: {ArvutaToiduvajadus()} kg");
        }

    }
}




