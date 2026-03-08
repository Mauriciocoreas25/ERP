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
    public partial class frmRetiroCaja : Form
    {
        // Variable para guardar el nombre del Admin que autorizó
        public string NombreAdminAutoriza { get; set; }
        public frmRetiroCaja()
        {
            InitializeComponent();
        }

        private void frmRetiroCaja_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);

            // 1. Llenamos los labels con la identidad de ambos
            lblCajero.Text = "Cajero: " + UsuarioSesion.Nombre; // El que tiene la sesión abierta
            lblAdmin.Text = "Autoriza: " + NombreAdminAutoriza; // El que puso la clave ahorita
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            // 1. Validaciones básicas de seguridad
            if (string.IsNullOrEmpty(txtCantidad.Text) || string.IsNullOrEmpty(txtMotivo.Text))
            {
                MessageBox.Show("Debe ingresar el monto y el motivo del retiro.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal monto = Convert.ToDecimal(txtCantidad.Text);

                if (monto <= 0)
                {
                    MessageBox.Show("El monto debe ser mayor a $0.00", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Guardamos en la Base de Datos
                CD_Reportes obj = new CD_Reportes();

                // Enviamos: ID del Cajero, Monto, Motivo y el Nombre del Admin que autorizó
                obj.RegistrarRetiro(
                    UsuarioSesion.IdUsuario,
                    monto,
                    txtMotivo.Text,
                    this.NombreAdminAutoriza // La propiedad que llenamos desde el frmVentas
                );

                MessageBox.Show("Retiro registrado exitosamente.", "CBG ERP", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Cerramos con OK para que el frmVentas sepa que terminó bien
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el retiro: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
