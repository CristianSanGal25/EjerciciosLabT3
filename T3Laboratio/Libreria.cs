using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3Libreria
{
    public class Libreria
    {
        public string[] nombres = new string[0];
        public double[] precios = new double[0];

        public void Registrar()
        {
            Console.WriteLine("\n=== REGISTRAR LIBRO ===");

            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine("ERROR: El nombre no puede estar vacío.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    Console.WriteLine("ERROR: Ya existe un libro con ese nombre.");
                    return;
                }
            }

            Console.Write("Ingrese el precio del libro: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            if (precio < 0)
            {
                Console.WriteLine("ERROR: El precio no puede ser negativo.");
                return;
            }

            if (precio > 1000)
            {
                Console.WriteLine("ERROR: El precio no puede ser mayor a 1000.");
                return;
            }

            string[] nuevosNombres = new string[nombres.Length + 1];
            double[] nuevosPrecios = new double[precios.Length + 1];

            for (int i = 0; i < nombres.Length; i++)
            {
                nuevosNombres[i] = nombres[i];
                nuevosPrecios[i] = precios[i];
            }

            nuevosNombres[nombres.Length] = nombre;
            nuevosPrecios[precios.Length] = precio;

            nombres = nuevosNombres;
            precios = nuevosPrecios;

            Console.WriteLine("Libro registrado exitosamente!");
        }

        public void Mostrar()
        {
            Console.WriteLine("\n=== LISTA DE LIBROS ===");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine($"Libro {i + 1}");
                Console.WriteLine($"Nombre: {nombres[i]}");
                Console.WriteLine($"Precio: S/ {precios[i]:F2}");
            }
            Console.WriteLine("---------------------------------------");
        }

        public void Modificar()
        {
            Console.WriteLine("\n=== MODIFICAR LIBRO ===");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.Write("Ingrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();

            int posicion = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine("ERROR: El libro no existe.");
                return;
            }

            Console.WriteLine("\nLibro encontrado:");
            Console.WriteLine($"Nombre: {nombres[posicion]}");
            Console.WriteLine($"Precio: S/ {precios[posicion]:F2}");

            Console.Write("\nIngrese el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            if (nuevoNombre == "")
            {
                Console.WriteLine("ERROR: El nombre no puede estar vacío.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nuevoNombre.ToLower() && i != posicion)
                {
                    Console.WriteLine("ERROR: Ya existe otro libro con ese nombre.");
                    return;
                }
            }

            Console.Write("Ingrese el nuevo precio: ");
            double nuevoPrecio = Convert.ToDouble(Console.ReadLine());

            if (nuevoPrecio < 0)
            {
                Console.WriteLine("ERROR: El precio no puede ser negativo.");
                return;
            }

            if (nuevoPrecio > 1000)
            {
                Console.WriteLine("ERROR: El precio no puede ser mayor a 1000.");
                return;
            }

            nombres[posicion] = nuevoNombre;
            precios[posicion] = nuevoPrecio;

            Console.WriteLine("Libro modificado exitosamente!");
        }

        public void Eliminar()
        {
            Console.WriteLine("\n=== ELIMINAR LIBRO ===");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string buscar = Console.ReadLine();

            int posicion = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine("ERROR: El libro no existe.");
                return;
            }

            Console.WriteLine("\nLibro encontrado:");
            Console.WriteLine($"Nombre: {nombres[posicion]}");
            Console.WriteLine($"Precio: S/ {precios[posicion]:F2}");

            string[] nuevosNombres = new string[nombres.Length - 1];
            double[] nuevosPrecios = new double[precios.Length - 1];

            int j = 0;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (i != posicion)
                {
                    nuevosNombres[j] = nombres[i];
                    nuevosPrecios[j] = precios[i];
                    j++;
                }
            }

            // Actualizar los arreglos
            nombres = nuevosNombres;
            precios = nuevosPrecios;

            Console.WriteLine("Libro eliminado exitosamente!");
        }

        // Método para Salir
        public void Salir()
        {
            Console.WriteLine("\nGracias por usar el sistema!");
        }
    }
}