using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Elevant : ILoom
    {
        public double Kaal { get; set; }
        
        public double KihvadePikkus { get; set; }

        public Elevant(double kaal, double kihvad)
        {
           
            if (kaal > 0 && kaal < 2900)
            {
                Kaal = kaal;
                KihvadePikkus = kihvad;
            }
            else
            {
                Console.WriteLine("Viga: Elevant kaal peab olema suurem kui 1000 ja väiksem kui 2900 kg.");
                Kaal = 2000;
            }
            
        }
        public double ArvutaToiduvajadus()
        {
            return (Kaal * 0.10) + (20 * KihvadePikkus);
        }
        public void KuvaInfo()
        {
            Console.WriteLine($"Elevant | Kaal: {Kaal} kg | |Kihvade pikk: {KihvadePikkus} | Toit: {ArvutaToiduvajadus()} kg");
        }
    }
}
