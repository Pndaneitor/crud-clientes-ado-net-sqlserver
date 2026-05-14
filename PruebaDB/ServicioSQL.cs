using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PruebaDB
{
    internal class ServicioSQL
    {
        private readonly string connectionString;

        public ServicioSQL()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
        }



        public async Task<List<Cliente>> ObtenerTodos()
        {

            using SqlConnection conexion = new SqlConnection(connectionString);
            await conexion.OpenAsync();
            string query = "SELECT * FROM Clientes";

            using var comando = CrearComando(query, conexion);

            using var reader = await comando.ExecuteReaderAsync();

            List<Cliente> clientes = new List<Cliente>();

            while (await reader.ReadAsync())
            {
                var cliente = LeerCliente(reader);
                clientes.Add(cliente);
            }

            return clientes;
        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            using SqlConnection conexion = new SqlConnection(connectionString);
            await conexion.OpenAsync();
            string query = "SELECT * FROM Clientes WHERE Id = @Id";
            using var comando = CrearComando(query, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return LeerCliente(reader);
            }

            return null;
        }

        public async Task <Cliente?> Crear(string nombre, string telefono)
        {
            using SqlConnection conexion = new SqlConnection(connectionString);
            await conexion.OpenAsync();
            string query = "INSERT INTO Clientes (Nombre, Telefono) OUTPUT INSERTED.Id VALUES (@Nombre, @Telefono)";
            using var comando = CrearComando(query, conexion);

            comando.Parameters.AddWithValue("@Nombre", nombre);
            if (string.IsNullOrWhiteSpace(telefono))
            {
                comando.Parameters.AddWithValue("@Telefono", DBNull.Value);
            }
            else
            {
                comando.Parameters.AddWithValue("@Telefono", telefono);
            }

            object resultado = await comando.ExecuteScalarAsync();
            if (resultado != null)
            {
                int idgenerado = Convert.ToInt32(resultado);
                Cliente clientecreado = new Cliente();
                clientecreado.Id = idgenerado;
                clientecreado.Nombre = nombre;
                clientecreado.Telefono = string.IsNullOrWhiteSpace(telefono) ? null:telefono;
                return clientecreado;
            }
            

            return null;
        }

        public async Task <Cliente?> Actualizar(int id, string telefono)
        {
            using SqlConnection conexion = new SqlConnection(connectionString);
            await conexion.OpenAsync();
            string query = "UPDATE Clientes SET Telefono = @Telefono WHERE Id = @Id";
            using var comando = CrearComando(query, conexion);

            comando.Parameters.AddWithValue("@Id", id);
            if (string.IsNullOrWhiteSpace(telefono))
            {
                comando.Parameters.AddWithValue("@Telefono", DBNull.Value);
            }
            else
            {
                comando.Parameters.AddWithValue("@Telefono", telefono);
            }

            int filasafectadasupdate = await comando.ExecuteNonQueryAsync();

            if (filasafectadasupdate > 0)
            {
                return await ObtenerPorId(id);

            }

            return null;
        }

        public async Task <Cliente?> Eliminar(int id)
        {
            using SqlConnection conexion = new SqlConnection(connectionString);
            await conexion.OpenAsync();
            string query = "DELETE FROM Clientes WHERE Id = @Id";
            using var comando = CrearComando(query, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            var cliente = await ObtenerPorId(id);
            int filasafectadasupdate = await comando.ExecuteNonQueryAsync();
            if (filasafectadasupdate > 0)
            {
                return cliente;
            }

            return null;

        }


        public Cliente LeerCliente(SqlDataReader reader)
        {


            Cliente cliente = new Cliente
            {

                Id = Convert.ToInt32(reader["Id"]),
                Nombre = reader["Nombre"].ToString(),
                Telefono = reader["Telefono"] == DBNull.Value ? null : reader["Telefono"].ToString()

            };

            return cliente;

        }

        public SqlCommand CrearComando(string query, SqlConnection conexion)
        {
            SqlCommand comando = new SqlCommand(query, conexion);
            return comando;
        }



    }
}
