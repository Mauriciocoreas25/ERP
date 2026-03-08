using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coreas_ERP.CapaDatos
{
    internal class CD_Productos
    {
        private string cadenaConexion = Conexion.Cadena;

        public void InsertarProducto(string codigo, string nombre, int idCat, decimal pVenta, decimal pCosto, int stock, int stockMin, string imagen)
        {
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_InsertarProducto", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CodigoBarras", codigo);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@IdCategoria", idCat);
                    cmd.Parameters.AddWithValue("@PrecioVenta", pVenta);
                    cmd.Parameters.AddWithValue("@PrecioCosto", pCosto);
                    cmd.Parameters.AddWithValue("@StockActual", stock);
                    cmd.Parameters.AddWithValue("@StockMinimo", stockMin);
                    cmd.Parameters.AddWithValue("@Imagen", imagen); // Enviamos la ruta de la foto

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ListarProductos()
        {
            DataTable tabla = new DataTable();
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_ListarProductos", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conexion.Open();
                    SqlDataReader leer = cmd.ExecuteReader();
                    tabla.Load(leer);
                }
            }
            return tabla;
        }
        public DataTable ListarCategorias()
        {
            DataTable tabla = new DataTable();
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                // Consulta directa para traer las categorías registradas
                string query = "SELECT IdCategoria, Nombre FROM Categorias";
                using (var cmd = new SqlCommand(query, conexion))
                {
                    conexion.Open();
                    SqlDataReader leer = cmd.ExecuteReader();
                    tabla.Load(leer);
                }
            }
            return tabla;
        }
        public DataTable BuscarPorSku(string sku)
        {
            DataTable tabla = new DataTable();
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_BuscarProductoPorSKU", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Sku", sku);
                    conexion.Open();
                    SqlDataReader leer = cmd.ExecuteReader();
                    tabla.Load(leer);
                }
            }
            return tabla;
        }
        public DataTable ListarProveedores()
        {
            DataTable tabla = new DataTable();
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_ListarProveedores", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conexion.Open();
                    using (SqlDataReader leer = cmd.ExecuteReader())
                    {
                        tabla.Load(leer);
                    }
                }
            }
            return tabla;
        }
        public void EditarProducto(string codigo, string nombre, int idCat, decimal pVenta, decimal pCosto, int stock, int stockMin, string imagen, int idProd)
        {
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_EditarProducto", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CodigoBarras", codigo);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@IdCategoria", idCat);
                    cmd.Parameters.AddWithValue("@PrecioVenta", pVenta);
                    cmd.Parameters.AddWithValue("@PrecioCosto", pCosto);
                    cmd.Parameters.AddWithValue("@StockActual", stock);
                    cmd.Parameters.AddWithValue("@StockMinimo", stockMin);
                    cmd.Parameters.AddWithValue("@Imagen", imagen);
                    cmd.Parameters.AddWithValue("@IdProducto", idProd); // Clave para saber cuál editar

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarProducto(int idProd)
        {
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_EliminarProducto", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProducto", idProd);
                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable FiltrarPorNombre(string busqueda)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conexion = new SqlConnection(cadenaConexion)) // Usa tu clase de conexión
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarProductoPorNombre", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Busqueda", busqueda);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }
    }
}    
    

    