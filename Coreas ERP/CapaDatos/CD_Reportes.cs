using System;
using System.Data;
using Microsoft.Data.SqlClient; // O System.Data.SqlClient si usas el viejo

namespace Coreas_ERP.CapaDatos
{
    public class CD_Reportes
    {
        // MÉTODO 1: Para el Ticket de Corte X
        public DataTable ObtenerDatosCorteX(int idUsuario)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_ReporteCorteX", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(tabla);
                }
                catch (Exception ex)
                {
                    // Esto ayuda a que el error no truene el programa de un solo
                    Console.WriteLine("Error en ObtenerDatosCorteX: " + ex.Message);
                }
            }
            return tabla;
        }

        // MÉTODO 2: Para registrar las salidas de dinero (Retiros)
        public void RegistrarRetiro(int idUsuario, decimal monto, string motivo, string autorizadoPor)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarRetiro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@Monto", monto);
                    cmd.Parameters.AddWithValue("@Motivo", motivo);
                    cmd.Parameters.AddWithValue("@AutorizadoPor", autorizadoPor);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al registrar retiro en SQL: " + ex.Message);
                }
            }
        }
        public DataTable GenerarCorteZ(int idUsuario)
        {
            DataTable dt = new DataTable();
            using (SqlConnection oconexion = new SqlConnection(Conexion.Cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_GenerarCorteZ", oconexion);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dt); }
                }
                catch { /* Manejar error */ }
            }
            return dt;
        }
    }
}