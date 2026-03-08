using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Coreas_ERP.CapaDatos
{
    public class CD_Usuarios
    {
        // Método para validar el acceso al sistema de Coreas Business Group
        public DataTable Login(string usuario, string clave)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                try
                {
                    // Consulta directa (puedes usar SP si prefieres, pero esta es la más rápida para recuperar)
                    string query = "SELECT IdUsuario, NombreFull, Usuario, NivelAcceso FROM Usuarios WHERE Usuario = @user AND Clave = @pass";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@user", usuario);
                    cmd.Parameters.AddWithValue("@pass", clave);
                    cmd.CommandType = CommandType.Text;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    con.Open();
                    adapter.Fill(tabla);
                }
                catch (Exception ex)
                {
                    // Si falla, mandamos una tabla vacía y el error
                    throw new Exception("Error al validar usuario en CD_Usuarios: " + ex.Message);
                }
            }
            return tabla;
        }

        // Método opcional por si necesitas listar usuarios en el futuro
        public DataTable ListarUsuarios()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string query = "SELECT IdUsuario, NombreFull, Usuario, NivelAcceso FROM Usuarios";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                adapter.Fill(tabla);
            }
            return tabla;
        }
    }
}