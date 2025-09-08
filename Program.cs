using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace EJERCICIO_04
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantciudad, destino;
            double costpaq, interes=0, total;
            Console.WriteLine("Ingrese el costo del paquete: ");
            costpaq = double.Parse(Console.ReadLine());
            Console.WriteLine("Seleccione el numeor de ciudades: " +
                              "\n1. Ciudad 1 - 3 \n2. Ciudad 4 - 8" +
                              "\n3. Ciudad 9 a màs");
            cantciudad = int.Parse(Console.ReadLine());
            Console.WriteLine("Seleccione un destino: " +
                              "\n1. Nacional \n2. Internacional");
            destino = int.Parse(Console.ReadLine());
            switch (cantciudad)
            {
                case 1: //1-3
                    if (destino == 1)
                    { //nacional
                        interes = 0.03 * costpaq;
                    }
                    else if (destino == 2) 
                        //internacional
                    {
                        interes = 0.05 * costpaq;
                    }
                    else
                        interes = 0;
                    break;
                case 2: //4-8
                    if (destino == 1)
                    { //nacional
                        interes = 0.04 * costpaq;
                    }
                    else if (destino == 2)
                    //internacional
                    {
                        interes = 0.06 * costpaq;
                    }
                    else
                        interes = 0;
                    break;
                case 3: // de 9 a màs
                    if (destino == 1)
                        interes = 0.08 * costpaq;
                    else if (destino == 2)
                        interes = 0.10 * costpaq;
                    else
                        interes = 0;
                    break;
                default:
                    Console.WriteLine("Ingrese un opciòn valida");break;
            }
            if (cantciudad==1 || cantciudad==2 || cantciudad==3)
            {
                total = costpaq + interes;
                Console.WriteLine("El monto del interes es: " + interes +
                    "\nMonto final a pagar es: " + total);
            }
            Console.ReadKey();
        }   
    }
}
