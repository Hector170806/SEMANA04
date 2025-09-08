using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_01
{
    class Program
    {
        static void Main(string[] args)
        {
            int edad;
            Console.WriteLine("Ingrese la edad: ");
            edad = int.Parse(Console.ReadLine());
            if (edad >= 0)
            {//verdadero
                if (edad >= 0 && edad <= 18)

                    Console.WriteLine("Eres menor de edad");
                else
                    Console.WriteLine("Eres mayor de edad");

            }
            else
                Console.WriteLine("La edad debe ser positiva");
            Console.ReadKey();
        }
    }
}
