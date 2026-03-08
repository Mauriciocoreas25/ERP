using System;
using System.Data;
using System.Windows.Forms;

namespace Coreas_ERP.CapaPresentacion // 1. Namespace actualizado
{
    public partial class FormClientes : Form
    {
        private int idClienteSeleccionado = 0;

        public FormClientes()
        {
            InitializeComponent();
        }

        // 2. Se ejecuta al abrir el formulario
        private void FormClientes_Load(object sender, EventArgs e)
        {
            MostrarClientes();
            Temas.Aplicar(this, Temas.Modo.Light);
        }

        private void MostrarClientes()
        {
            try
            {
                CapaDatos.CD_Clientes objetoDatos = new CapaDatos.CD_Clientes();
                dvgListaClientes.DataSource = objetoDatos.ListarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtDui.Text))
            {
                MessageBox.Show("El Nombre y el DUI son campos obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CapaDatos.CD_Clientes objetoDatos = new CapaDatos.CD_Clientes();
                objetoDatos.InsertarCliente(
                    txtNombre.Text, txtDireccion.Text, txtTelefono.Text, txtEmail.Text,
                    cbxEsContribuyente.Checked, txtDui.Text, txtNrc.Text, txtGiro.Text
                );

                MessageBox.Show("¡Cliente guardado con éxito!", "Coreas Business Group");
                LimpiarFormulario();
                MostrarClientes();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UQ_DUI"))
                    MessageBox.Show("Error: El DUI/NIT ya existe.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (ex.Message.Contains("UQ_Email"))
                    MessageBox.Show("Error: El Correo ya existe.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado != 0)
            {
                CapaDatos.CD_Clientes objetoDatos = new CapaDatos.CD_Clientes();
                objetoDatos.EditarCliente(idClienteSeleccionado, txtNombre.Text, txtDireccion.Text, txtTelefono.Text, txtEmail.Text, cbxEsContribuyente.Checked, txtDui.Text, txtNrc.Text, txtGiro.Text);

                MessageBox.Show("Cliente actualizado");
                MostrarClientes();
                LimpiarFormulario();
                idClienteSeleccionado = 0;
            }
            else
            {
                MessageBox.Show("Seleccione un cliente de la tabla.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado != 0)
            {
                if (MessageBox.Show("¿Seguro que deseas eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    CapaDatos.CD_Clientes objetoDatos = new CapaDatos.CD_Clientes();
                    objetoDatos.EliminarCliente(idClienteSeleccionado);
                    MostrarClientes();
                    LimpiarFormulario();
                    idClienteSeleccionado = 0;
                }
            }
        }

        private void dvgListaClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dvgListaClientes.CurrentRow != null)
            {
                idClienteSeleccionado = Convert.ToInt32(dvgListaClientes.CurrentRow.Cells["ID"].Value);
                txtNombre.Text = dvgListaClientes.CurrentRow.Cells["Nombre Completo"].Value.ToString();
                txtDui.Text = dvgListaClientes.CurrentRow.Cells["DUI/NIT"].Value.ToString();
                txtTelefono.Text = dvgListaClientes.CurrentRow.Cells["Teléfono"].Value.ToString();
                txtEmail.Text = dvgListaClientes.CurrentRow.Cells["Correo electrónico"].Value.ToString();
                txtDireccion.Text = dvgListaClientes.CurrentRow.Cells["Dirección"].Value.ToString();
                cbxEsContribuyente.Checked = Convert.ToBoolean(dvgListaClientes.CurrentRow.Cells["Contribuyente"].Value);
                txtNrc.Text = dvgListaClientes.CurrentRow.Cells["NRC"].Value?.ToString();
                txtGiro.Text = dvgListaClientes.CurrentRow.Cells["Giro"].Value?.ToString();
            }
        }

        private void cbxEsContribuyente_CheckedChanged(object sender, EventArgs e)
        {
            // Habilitamos/Mostramos campos fiscales según el check
            txtNrc.Visible = cbxEsContribuyente.Checked;
            txtGiro.Visible = cbxEsContribuyente.Checked;
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtDui.Clear();
            txtNrc.Clear();
            txtGiro.Clear();
            cbxEsContribuyente.Checked = false;
        }
    }
}