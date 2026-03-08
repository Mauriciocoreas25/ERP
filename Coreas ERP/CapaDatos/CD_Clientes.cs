using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace Coreas_ERP.CapaDatos
{
    public class CD_Clientes
    {
        // 1. Usamos la clase central de conexión (Ya no repetimos la cadena aquí)
        private string cadenaConexion = Conexion.Cadena;

        // 2. Métodos de Conexión Simplificados (Usando la potencia de 'using')
        private SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            if (conexion.State == ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        // 3. Método para INSERTAR CLIENTE
        public void InsertarCliente(string nombre, string direccion, string telefono, string email, bool esContribuyente, string duiNit, string nrc, string giro)
        {
            using (var conexion = AbrirConexion())
            {
                using (var comando = new SqlCommand("sp_InsertarCliente", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.AddWithValue("@Nombre", nombre);
                    comando.Parameters.AddWithValue("@Direccion", direccion);
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@EsContribuyente", esContribuyente);
                    comando.Parameters.AddWithValue("@DUI_NIT", duiNit);

                    // Validación de nulos para campos fiscales de CBG
                    comando.Parameters.AddWithValue("@NRC", string.IsNullOrWhiteSpace(nrc) ? DBNull.Value : (object)nrc);
                    comando.Parameters.AddWithValue("@Giro", string.IsNullOrWhiteSpace(giro) ? DBNull.Value : (object)giro);

                    // Ubicaciones (puedes parametrizar esto después si agregas combos en el Form)
                    comando.Parameters.AddWithValue("@Departamento", "San Miguel");
                    comando.Parameters.AddWithValue("@Municipio", "San Miguel");

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 4. Método para LISTAR CLIENTES (DGV)
        public DataTable ListarClientes()
        {
            DataTable tabla = new DataTable();
            using (var conexion = AbrirConexion())
            {
                using (var comando = new SqlCommand("sp_ListarClientes", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader leer = comando.ExecuteReader())
                    {
                        tabla.Load(leer);
                    }
                }
            }
            return tabla;
        }

        // 5. Método para EDITAR CLIENTE
        public void EditarCliente(int id, string nombre, string direccion, string telefono, string email, bool esContribuyente, string dui, string nrc, string giro)
        {
            using (var conexion = AbrirConexion())
            {
                using (var comando = new SqlCommand("sp_EditarCliente", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdCliente", id);
                    comando.Parameters.AddWithValue("@Nombre", nombre);
                    comando.Parameters.AddWithValue("@Direccion", direccion);
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@EsContribuyente", esContribuyente);
                    comando.Parameters.AddWithValue("@DUI_NIT", dui);
                    comando.Parameters.AddWithValue("@NRC", string.IsNullOrWhiteSpace(nrc) ? DBNull.Value : (object)nrc);
                    comando.Parameters.AddWithValue("@Giro", string.IsNullOrWhiteSpace(giro) ? DBNull.Value : (object)giro);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 6. Método para ELIMINAR CLIENTE
        public void EliminarCliente(int id)
        {
            using (var conexion = AbrirConexion())
            {
                using (var comando = new SqlCommand("sp_EliminarCliente", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdCliente", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // 7. Método para BUSCAR CLIENTE POR DUI (Ventas rápidas)
        public DataTable BuscarPorDui(string dui)
        {
            DataTable tabla = new DataTable();
            using (var conexion = AbrirConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_BuscarClientePorDUI", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DUI", dui);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(tabla);
                    }
                }
            }
            return tabla;
        }
    }
}