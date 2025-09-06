using MVC_Productos.Model;
using MVC_Productos.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Productos.Controller
{
    public class ControladorProducto
    {
        private RepositorioProducto repositorio;
        private VistaConsola vista;

        public ControladorProducto(RepositorioProducto repo, VistaConsola view)
        {
            repositorio = repo;
            vista = view;
        }

        public void Iniciar()
        {
            bool salir = false;

            while (!salir)
            {
                int opcion = vista.MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        var producto = vista.LeerProducto();
                        if (producto.EsValido(out string error))
                        {
                            repositorio.Agregar(producto);
                            vista.MostrarMensaje("Producto agregado correctamente.");
                        }
                        else
                        {
                            vista.MostrarMensaje($"Error: {error}");
                        }
                        break;

                    case 2:
                        var lista = repositorio.ObtenerTodos();
                        vista.MostrarProductos(lista);
                        break;

                    case 3:
                        salir = true;
                        vista.MostrarMensaje("Saliendo del programa...");
                        break;

                    default:
                        vista.MostrarMensaje("Opción inválida.");
                        break;
                }
            }
        }
    }
}
