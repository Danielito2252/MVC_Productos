using MVC_Productos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Productos.View
{
    public class VistaConsola
    {
        public int MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            int.TryParse(Console.ReadLine(), out int opcion);
            return opcion;
        }

        public Producto LeerProducto()
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el precio: ");
            decimal.TryParse(Console.ReadLine(), out decimal precio);

            return new Producto(nombre, precio);
        }

        public void MostrarProductos(List<Producto> productos)
        {
            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos registrados.");
                return;
            }

            Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
            foreach (var p in productos)
            {
                Console.WriteLine($"ID: {p.Id} | Nombre: {p.Nombre} | Precio: {p.Precio:C}");
            }
        }

        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
    }
}