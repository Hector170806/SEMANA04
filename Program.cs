using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_02
{
    class Program
    {
        static void Main(string[] args)
        {
            double monto, desc1, desc2=0, prom;
            int elenco;//1. si - 2. no
            Console.WriteLine("Ingrese el monto pension");
            monto = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese promedio: ");
            prom = double.Parse(Console.ReadLine());
            Console.WriteLine("¿Perteneces a un elenco?"+ "\n1. Si \n2 No");
            elenco = int.Parse(Console.ReadLine());
            if (prom >= 16 && prom <= 20)
                desc1 = monto * 0.20;
            else
                desc1 = 0;
            if (elenco == 1)
                desc1 = (monto - desc1) * 0.05;

            double descTotal = desc1 + desc2;
            Console.WriteLine("Monto descuento es: " + descTotal);
            Console.ReadKey();
        }
    }
}
