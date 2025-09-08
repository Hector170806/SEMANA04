using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_03
{
    class Program
    {
        static void Main(string[] args)
        {
            int tipserv, edad;
            double pagmen, desc=0, incre=0, monpag;
            //Entradas: tipserv, pagmen, edad
            Console.WriteLine("Ingrese el pago mensual: ");
            pagmen = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.WriteLine("¿Seleccione un servicio?" + 
                              "\n1.Comida \n2.Sauna \n3.Hospedaje");
            tipserv = int.Parse(Console.ReadLine());
            switch (tipserv){
                case 1:incre = pagmen * 0.5;break;
                case 2: incre = pagmen * 0.7; break;
                case 3: incre = pagmen * 0.9; break;
                default:
                    Console.WriteLine("Ingrese una opciòn valida");break;
            }
            if (tipserv == 1 || tipserv == 2 || tipserv == 3)
            {
                if (edad > 60)
                    desc = 0.02 * (pagmen + incre);
                monpag = (pagmen + incre) - desc;
                Console.WriteLine("El incrmento: " + incre +
                                  "\nMonto a pagar: " + monpag);
                Console.ReadKey();
            }
        }
    }
}
