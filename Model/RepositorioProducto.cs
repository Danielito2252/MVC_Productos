using MVC_Productos.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Productos.Model
{
    public class RepositorioProducto
    {
        private List<Producto> productos = new List<Producto>();

        public void Agregar(Producto producto)
        {
            productos.Add(producto);
        }

        public List<Producto> ObtenerTodos()
        {
            return productos.ToList();
        }
    }
}

