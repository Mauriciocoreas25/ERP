using Coreas_ERP.CapaDatos; // Asegurate de llamar al namespace de tus datos
using System;
using System.Windows.Forms;
using Coreas_ERP.CapaPresentacion;

namespace Coreas_ERP
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Motor de autoinstalación (CBG Power)
            Coreas_ERP.CapaDatos.Conexion.InicializarBaseDeDatos();

            // 2. Ejecutamos el Login como una ventana de diálogo
            using (frmLogin login = new frmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    // 3. SI EL LOGIN FUE EXITOSO, CORREMOS EL MENÚ PRINCIPAL
                    // Esto mantiene la aplicación viva
                    Application.Run(new FrmPrincipal());
                }
                // Si el usuario cierra el login o falla, el programa termina aquí naturalmente
            }
        }
    }
}