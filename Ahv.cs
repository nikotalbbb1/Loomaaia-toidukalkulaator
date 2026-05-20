using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Ahv : ILoom
    {
        public int BanaanideArvPäevas { get; set; }

        public Ahv(int banaanid)
        {
            if (banaanid > 0)
            {
                BanaanideArvPäevas = banaanid;
            }
            else
            {
                Console.WriteLine("Banaanide arv ei saa olla negatiivne!");
            }
        }

        public double ArvutaToiduvajadus()
        {
            return BanaanideArvPäevas * 0.2;
        }

        public void KuvaInfo()
        {
            Console.WriteLine($"Ahv | Banaane päevas: {BanaanideArvPäevas} | Toit: {ArvutaToiduvajadus()} kg");
        }
    }
}
