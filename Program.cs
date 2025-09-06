using MVC_Productos.Model;
using MVC_Productos.View;
using MVC_Productos.Controller;

namespace MVC_Productos
{
    class Program
    {
        static void Main(string[] args)
        {
            var repositorio = new RepositorioProducto();
            var vista = new VistaConsola();
            var controlador = new ControladorProducto(repositorio, vista);

            controlador.Iniciar(); 
        }
    }
}
