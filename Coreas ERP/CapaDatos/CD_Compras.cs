using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Coreas_ERP.CapaDatos
{
    public class CD_Compras
    {
        // 1. Usamos la clase central de conexión (Adiós a repetir la cadena larga)
        private string cadenaConexion = Conexion.Cadena;

        // 2. Método principal para procesar la entrada de mercadería
        public void ProcesarNuevaCompra(int idProv, decimal total, int idProd, int cant, decimal costo)
        {
            // Usamos 'using' para que la conexión se cierre solita pase lo que pase
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                // Llamamos al Stored Procedure sp_ProcesarCompra del Script Maestro
                using (var cmd = new SqlCommand("sp_ProcesarCompra", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Sincronización exacta con los nombres del SQL
                    cmd.Parameters.AddWithValue("@IdProveedor", idProv);
                    cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@IdProducto", idProd);
                    cmd.Parameters.AddWithValue("@Cantidad", cant);
                    cmd.Parameters.AddWithValue("@CostoUnitario", costo);

                    try
                    {
                        conexion.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Si algo falla en SQL (como un ID de proveedor que no existe), 
                        // lanzamos el error para que la Capa de Presentación lo muestre.
                        throw new Exception("Error al procesar la compra en CBG ERP: " + ex.Message);
                    }
                }
            }
        }

        // 3. Método para listar proveedores (Útil para llenar ComboBoxes en el Form de Compras)
        public DataTable ListarProveedores()
        {
            DataTable tabla = new DataTable();
            using (var conexion = new SqlConnection(cadenaConexion))
            {
                using (var cmd = new SqlCommand("sp_ListarProveedores", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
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