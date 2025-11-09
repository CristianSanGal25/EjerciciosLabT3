using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3Libreria
{
    internal class Menu
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n");
                Console.WriteLine("**************************************");
                Console.WriteLine("*   SISTEMA DE GESTIÓN DE LIBRERÍA   *");
                Console.WriteLine("**************************************");
                Console.WriteLine("* 1. Registrar libro                 *");
                Console.WriteLine("* 2. Mostrar libros                  *");
                Console.WriteLine("* 3. Modificar libro                 *");
                Console.WriteLine("* 4. Eliminar libro                  *");
                Console.WriteLine("* 5. Salir                           *");
                Console.WriteLine("**************************************");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        libreria.Registrar();
                        break;
                    case 2:
                        libreria.Mostrar();
                        break;
                    case 3:
                        libreria.Modificar();
                        break;
                    case 4:
                        libreria.Eliminar();
                        break;
                    case 5:
                        libreria.Salir();
                        break;
                    default:
                        Console.WriteLine("Opción no válida Intente de nuevo.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 5);
        }
    }
}