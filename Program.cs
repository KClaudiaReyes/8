using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dictionary < int , string > empleados = new Dictionary < int , string > ();

            empleados.Add(1591,"Luisa Reynosa");
            empleados.Add(1624,"Alejandra Castro");
            empleados.Add(1267," Fernando Lopez");
            empleados.Add(4897," Marta Cifuentes");
            empleados.Add(8914, "Berta Mazariegos");

            Console.WriteLine("nombre original de ID 1624: " + empleados[1624]);

            Console.WriteLine(" ingrese el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            empleados[1624]= nuevoNombre;

            Console.WriteLine(" lista de emplleados actualizada ");
            foreach (var item in empleados)
            {
                Console.WriteLine("cod: "+ item.Key+ " nombre: "+ item.Value);
            }

        }
    }
}
