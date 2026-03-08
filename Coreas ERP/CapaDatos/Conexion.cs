using System;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Threading;
using System.Text.RegularExpressions;

namespace Coreas_ERP.CapaDatos
{
    public class Conexion
    {
        // Variable global que usará todo el sistema
        public static string Cadena = "";

        public static void InicializarBaseDeDatos()
        {
            // 1. LISTA DE POSIBLES SERVIDORES (Para que funcione en cualquier PC)
            string[] servidores = {
                @".\SQLEXPRESS",
                @".\SQLEXPRESS01",
                @".\SQLEXPRESS02",
                @"(local)\SQLEXPRESS",
                ".",
                Environment.MachineName
            };

            string servidorEncontrado = "";

            // Bucle para encontrar dónde diablos está instalado el SQL
            foreach (string s in servidores)
            {
                string pruebaStr = $"Data Source={s};Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=2";
                using (SqlConnection temp = new SqlConnection(pruebaStr))
                {
                    try
                    {
                        temp.Open();
                        servidorEncontrado = s;
                        break;
                    }
                    catch { continue; }
                }
            }

            // Si no halló nada, usamos el punto por defecto
            if (string.IsNullOrEmpty(servidorEncontrado)) servidorEncontrado = ".";

            // ASIGNACIÓN DE LA CADENA PRINCIPAL
            Cadena = $"Data Source={servidorEncontrado};Initial Catalog=CoreasERP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            try
            {
                // 2. CREAR LA BASE DE DATOS SI NO EXISTE
                string cadenaMaster = $"Data Source={servidorEncontrado};Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
                using (SqlConnection conMaster = new SqlConnection(cadenaMaster))
                {
                    conMaster.Open();
                    string sqlCreateDB = "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CoreasERP') CREATE DATABASE CoreasERP";
                    using (SqlCommand cmd = new SqlCommand(sqlCreateDB, conMaster))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Pequeña pausa para que SQL procese la creación
                Thread.Sleep(1500);

                // 3. EJECUTAR EL SCRIPT DE TABLAS
                EjecutarScriptTablas();
            }
            catch (Exception ex)
            {
                // Mensaje profesional para el cliente de Coreas Business Group
                MessageBox.Show("Configuración Inicial: Si es la primera vez que abre el sistema, " +
                    "por favor ejecute el programa como ADMINISTRADOR para configurar la base de datos.\n\n" +
                    "Error: " + ex.Message, "CBG ERP - Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void EjecutarScriptTablas()
        {
            // Buscamos el archivo SQL en la carpeta de instalación
            string rutaScript = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InstalacionCBG.sql");

            if (!File.Exists(rutaScript)) return;

            try
            {
                string scriptCompleto = File.ReadAllText(rutaScript);

                // El SQL de C# no entiende el comando "GO", hay que separar el script
                string[] comandos = Regex.Split(scriptCompleto, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                using (SqlConnection con = new SqlConnection(Cadena))
                {
                    con.Open();
                    foreach (string consulta in comandos)
                    {
                        if (string.IsNullOrWhiteSpace(consulta)) continue;

                        using (SqlCommand cmd = new SqlCommand(consulta, con))
                        {
                            try { cmd.ExecuteNonQuery(); }
                            catch { /* Ignora si la tabla ya existe */ }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tablas: " + ex.Message);
            }
        }

        // Método para obtener la conexión en los formularios
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(Cadena);
        }
    }
}