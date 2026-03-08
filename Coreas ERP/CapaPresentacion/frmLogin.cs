using Coreas_ERP.CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coreas_ERP.CapaPresentacion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {

            CD_Usuarios obj = new CD_Usuarios();
            DataTable dt = obj.Login(txtUsuario.Text, txtClave.Text);

            if (dt.Rows.Count > 0)
            {
                // Guardamos los datos en la sesión
                UsuarioSesion.IdUsuario = Convert.ToInt32(dt.Rows[0]["IdUsuario"]);
                UsuarioSesion.Nombre = dt.Rows[0]["NombreFull"].ToString();
                UsuarioSesion.NivelAcceso = Convert.ToInt32(dt.Rows[0]["NivelAcceso"]);

                // Cerramos el login y abrimos el Menú Principal
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);
        }
    }
}
