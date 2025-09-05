using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOAP.ServiciosBD
{


    /// <summary>
    /// Summary description for ClientesService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class ClientesService : System.Web.Services.WebService
    {
        string CONN_STRING = "Host=localhost;Port=5432;Username=postgres;Password=Banano18!;Database=Unach;";

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        [WebMethod]
        public List<Cliente> ObtenerClientes()
        {

            var clientes = new List<Cliente>();
            using (var conn = new NpgsqlConnection(CONN_STRING))
            {
                conn.Open();

                string query = "SELECT id, nombre, correo FROM dbo.clientes";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cliente = new Cliente
                        {
                            ID = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Correo = reader.GetString(2)
                        };

                        clientes.Add(cliente);
                    }
                }
            }
            return clientes;
        }

        [WebMethod]
        public Cliente AgregarCliente(String nombre, String correo)
        {
            Cliente cliente = new Cliente()
            {
                Nombre = nombre,
                Correo = correo
            };


            using (var conn = new NpgsqlConnection(CONN_STRING))
            {
                conn.Open();

                string query = "Insert into dbo.clientes (Nombre,Correo) values (@Nombre,@Correo)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                    cmd.Parameters.AddWithValue("@Correo", cliente.Correo);

                    cmd.ExecuteNonQuery();
                }

            }

            return cliente;
        }
        [WebMethod]
        public String EliminarCliente(int id)
        {
            using (var conn = new NpgsqlConnection(CONN_STRING))
            {
                conn.Open();

                //string query = "Insert into dbo.clientes (Nombre,Correo) values (@Nombre,@Correo)";
                string query = "DELETE FROM dbo.clientes WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

            }
            String result = $"Eliminado cliente con ID: {id} correctamente.";
            return result;
        }

        [WebMethod]
        public bool ActualizarCliente(int id, string nombre, string correo)
        {
            try
            {
                using (var conn = new NpgsqlConnection(CONN_STRING))
                {
                    conn.Open();

                    string query = "UPDATE dbo.clientes SET nombre = @nombre, correo = @correo WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@correo", correo);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el cliente: {ex.Message}");
            }
        }
    }
}