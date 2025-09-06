using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Productos.Model
{
    public class Producto
    {
        private static int contadorId = 1; // autoincremental

        public int Id { get; private set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public Producto(string nombre, decimal precio)
        {
            Id = contadorId++;
            Nombre = nombre;
            Precio = precio;
        }

        public bool EsValido(out string mensajeError)
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                mensajeError = "El nombre no puede estar vacío.";
                return false;
            }
            if (Precio <= 0)
            {
                mensajeError = "El precio debe ser mayor a 0.";
                return false;
            }
            mensajeError = string.Empty;
            return true;
        }
    }
}
