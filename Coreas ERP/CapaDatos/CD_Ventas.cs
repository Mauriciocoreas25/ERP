using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Coreas_ERP.CapaDatos
{
    public class CD_Ventas
    {
        // Tu cadena de conexión se mantiene intacta
        private string cadenaConexion = Conexion.Cadena;

        // MANTENEMOS TU MÉTODO REGISTRAR TAL CUAL (YA FUNCIONA OK)
        public int Registrar(int idCliente, int idUsuario, string tipoDoc, decimal total, string metodo, int idProd, int cant, decimal precio, int idVentaExistente)
        {
            int idGenerado = 0;
            using (SqlConnection oconexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarVenta", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@TipoDocumento", tipoDoc);
                    cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@MetodoPago", metodo);
                    cmd.Parameters.AddWithValue("@IdProducto", idProd);
                    cmd.Parameters.AddWithValue("@Cantidad", cant);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", precio);
                    cmd.Parameters.AddWithValue("@IdVentaExistente", idVentaExistente);

                    oconexion.Open();
                    idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    idGenerado = 0;
                    throw new Exception("Error: " + ex.Message);
                }
            }
            return idGenerado;
        }

        // --- EL PRIMER CANDADO: AGREGADO AQUÍ ABAJO ---
        public bool EsCajaCerrada()
        {
            bool cerrado = false;
            using (SqlConnection oconexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Consultamos si para la fecha de hoy existe un registro 'CERRADO'
                    string query = "SELECT COUNT(*) FROM EstadoCaja WHERE Fecha = CAST(GETDATE() AS DATE) AND Estado = 'CERRADO'";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    oconexion.Open();

                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());
                    cerrado = resultado > 0;
                }
                catch
                {
                    // Si hay error (como que la tabla no existe), por seguridad devolvemos false 
                    // para no bloquear el sistema por error técnico.
                    cerrado = false;
                }
            }
            return cerrado;
        }
    }
}