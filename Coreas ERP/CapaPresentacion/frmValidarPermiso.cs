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
    public partial class frmValidarPermiso : Form
    {
        // Aquí guardaremos el nombre del que autorizó para que lo use el Retiro o el Corte
        public string NombreUsuarioEncontrado { get; set; }
        public int NivelEncontrado { get; set; }
        public frmValidarPermiso()
        {
            InitializeComponent();
        }

        private void frmValidarPermiso_Load(object sender, EventArgs e)

        {
            Temas.Aplicar(this, Temas.Modo.Light);
            CD_Usuarios obj = new CD_Usuarios();
            // Usamos el mismo método de Login que ya tenés, ¡es eficiente!
            DataTable dt = obj.Login(txtUsuario.Text, txtClave.Text);

            if (dt.Rows.Count > 0)
            {
                int nivel = Convert.ToInt32(dt.Rows[0]["NivelAcceso"]);

                // Validamos que sea Nivel 1 (Maestro) o 2 (Admin)
                if (nivel == 1 || nivel == 2)
                {
                    this.NombreUsuarioEncontrado = dt.Rows[0]["NombreFull"].ToString();
                    this.NivelEncontrado = nivel;

                    this.DialogResult = DialogResult.OK; // Esto cierra el form y avisa que TODO BIEN
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Este usuario no tiene permisos de Administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // 1. Validamos que no dejen los campos vacíos
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtClave.Text))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Usamos tu capa de datos de usuarios para validar
            CD_Usuarios obj = new CD_Usuarios();
            DataTable dt = obj.Login(txtUsuario.Text, txtClave.Text); // Reutilizamos tu lógica de Login

            if (dt != null && dt.Rows.Count > 0)
            {
                // Sacamos el nivel de acceso (1 = Maestro, 2 = Admin)
                int nivel = Convert.ToInt32(dt.Rows[0]["NivelAcceso"]);

                if (nivel == 1 || nivel == 2)
                {
                    // ¡ÉXITO! Guardamos el nombre del que autorizó en la propiedad pública
                    this.NombreUsuarioEncontrado = dt.Rows[0]["NombreFull"].ToString();

                    // Cerramos avisando que la validación fue exitosa
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Acceso Denegado: Solo personal con nivel Administrativo puede autorizar esta acción.", "CBG Security", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close(); // O this.DialogResult = DialogResult.Cancel;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
