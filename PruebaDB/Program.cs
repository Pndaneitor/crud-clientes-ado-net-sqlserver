using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Collections;
using System.Data;
using System.Net.Http.Headers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PruebaDB
{
    internal class Program
    {
        private static readonly ServicioSQL servicioSQL = new ServicioSQL();




        static async Task Main(string[] args)
        {
            

            try
            {

                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Bienvenido al menú CRUD");
                    Console.WriteLine("1.- Mostrar Clientes");
                    Console.WriteLine("2.- Añadir Cliente");
                    Console.WriteLine("3.- Actualizar Cliente");
                    Console.WriteLine("4.- Eliminar Cliente");
                    Console.WriteLine("5.- Buscar Cliente");
                    Console.WriteLine("6.- Salir");
                    Console.Write("Favor de ingresar una opción: ");
                    int opcion = ValidarInt();
                    Console.WriteLine();
                    switch (opcion)
                    {
                        case 1:
                            await MostrarTodos();
                            continue;
                        case 2:
                            await CrearRegistro();
                            continue;
                        case 3:
                            await EditarRegistro();
                            continue;
                        case 4:
                            await EliminarRegistro();
                            continue;
                        case 5:
                            await MostrarPorId();
                            continue;
                        case 6:
                            break;
                        default:
                            Console.WriteLine("Favor de ingresar una opción válida");
                            continue;
                    }
                    break;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Conexión fallida: {ex.Message}");
            }


        }

        static int ValidarInt()
        {
            while (true)
            {
                bool ok = int.TryParse(Console.ReadLine(), out int numero);
                if (ok)
                {
                    return numero;
                }
                else
                {
                    Console.WriteLine("Favor de ingresar un número válido");
                }
            }
        }

        static async Task MostrarTodos()
        {
            List<Cliente> listaclientes = await servicioSQL.ObtenerTodos();
            string textotelefono;
            foreach (var cliente in listaclientes)
            {
                if (cliente.Telefono == null)
                {
                    textotelefono = "Sin teléfono";
                }
                else
                {
                    textotelefono = cliente.Telefono;
                }

                Console.WriteLine($"El nombre del cliente es: {cliente.Nombre}, con Id: {cliente.Id} y teléfono: {textotelefono}");
            }
        }

        static async Task MostrarPorId()
        {
            string textotelefono;
            Console.WriteLine("Favor de ingresar el Id del cliente a buscar: ");
            int idcliente = ValidarInt();
            Cliente? cliente = await servicioSQL.ObtenerPorId(idcliente);
            if(cliente == null)
            {
                Console.WriteLine("No se encontró un cliente con la Id proporcionada");
            }
            else
            {
                if (cliente.Telefono == null)
                {
                    textotelefono = "Sin teléfono";
                }
                else
                {
                    textotelefono = cliente.Telefono;
                }
                Console.WriteLine($"El nombre del cliente es: {cliente.Nombre}, con Id: {cliente.Id} y teléfono: {textotelefono}");
            }
            
        }



        

        static async Task CrearRegistro()
        {

            string nombre;
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Ingrese el nombre del cliente: ");
                nombre = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("No puede dejar el nombre en blanco. Favor de ingresar un nombre correcto");
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Ingrese el teléfono de {nombre}: ");
            string telefono = Console.ReadLine();

            var clientecreado = await servicioSQL.Crear(nombre, telefono);


            await MostrarTodos();


        }

        static async Task EditarRegistro()
        {
            Console.WriteLine();
            Console.WriteLine("Ingrese el Id del cliente a modificar: ");
            int idupdate = ValidarInt();
            Console.WriteLine("Ingrese el nuevo teléfono del cliente: ");
            string telefonoupdate = Console.ReadLine();
            var clienteactualizado = await servicioSQL.Actualizar(idupdate, telefonoupdate);
            if (clienteactualizado == null)
            {
                Console.WriteLine("No se encontró un cliente con esa Id");
            }
            else
            {
                Console.WriteLine($"El cliente con la Id: {clienteactualizado.Id} se ha actualizado correctamente");
            }

            await MostrarTodos();
        }

        static async Task EliminarRegistro()
        {

            Console.WriteLine();
            Console.WriteLine("Ingrese el Id del cliente a eliminar: ");
            int iddelete = ValidarInt();

            var clienteeliminado = await servicioSQL.Eliminar(iddelete);
            if(clienteeliminado == null)
            {
                Console.WriteLine("No se encontró un cliente con el Id proporcionado");
            }
            else
            {
                Console.WriteLine($"Cliente con Id: {clienteeliminado.Id} eliminado correctamente");
            }

           await MostrarTodos();
        }


    }
}


