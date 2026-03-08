using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing.Printing; // Esta librería permite "dibujar" el ticket

namespace Coreas_ERP.CapaPresentacion
{
    public partial class frmFinalizarVenta : Form
    {
        // Esta es la propiedad que recibirá el dato desde frmVentas
        public decimal TotalVentaRecibido { get; set; }

        public frmFinalizarVenta()
        {
            InitializeComponent();
            this.KeyPreview = true; // Importante para capturar las teclas F1, F3 y Escape
        }

        private void frmFinalizarVenta_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);// Al cargar, asignamos el valor recibido al label de "Total a Cancelar"
            // Asumo que 'label2' es tu label de total según tu código previo
            label2.Text = TotalVentaRecibido.ToString("C2");

            // Ponemos el foco en el cuadro de texto para que el cajero escriba rápido
            txtCantidad.Focus();
        }
        // Variable para guardar el ID del cliente que encontremos
        public int IdClienteSeleccionado = 0;

        // Método para buscar al cliente en la base de datos de Coreas Business Group
        /*private void BuscarCliente()
        {
            try
            {
                // Limpiamos espacios y guiones para validar si hay datos
                string duiLimpio = txtDuiCliente.Text.Replace("-", "").Trim();

                if (duiLimpio.Length == 9) // El DUI tiene 9 dígitos
                {
                    CapaDatos.CD_Clientes obj = new CapaDatos.CD_Clientes();
                    System.Data.DataTable dt = obj.BuscarPorDui(txtDuiCliente.Text);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        lblNombreCliente.Text = dt.Rows[0]["Nombre"].ToString(); // Rellena el nombre
                        IdClienteSeleccionado = Convert.ToInt32(dt.Rows[0]["IdCliente"]);
                        txtCantidad.Focus(); // Salta directo al pisto si el cliente ya existe
                    }
                    else
                    {
                        lblNombreCliente.Text = "CLIENTE NO REGISTRADO";
                        IdClienteSeleccionado = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
        }*/
        private void txtDuiCliente_TextChanged(object sender, EventArgs e)
        {
            // El DUI completo con máscara tiene 10 caracteres (9 números + 1 guion)
            if (txtDuiCliente.MaskCompleted)
            {
                BuscarCliente();
            }
        }

        private void BuscarCliente()
        {
            try
            {
                CapaDatos.CD_Clientes obj = new CapaDatos.CD_Clientes();
                DataTable dt = obj.BuscarPorDui(txtDuiCliente.Text);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Rellenamos los labels del diseño
                    lblNombreCliente.Text = dt.Rows[0]["Nombre"].ToString();
                    this.IdClienteSeleccionado = Convert.ToInt32(dt.Rows[0]["IdCliente"]);

                    // Salto automático para cobrar rápido
                    txtCantidad.Focus();
                }
                else
                {
                    lblNombreCliente.Text = "CLIENTE NO REGISTRADO";
                    IdClienteSeleccionado = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
        }

        // LÓGICA PARA CALCULAR EL CAMBIO AUTOMÁTICAMENTE
        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal total = TotalVentaRecibido;
                decimal paga = string.IsNullOrEmpty(txtCantidad.Text) ? 0 : Convert.ToDecimal(txtCantidad.Text);
                decimal cambio = paga - total;

                // Si el cambio es mayor a 0, lo muestra; si no, muestra $0.00
                lblCambio.Text = cambio >= 0 ? cambio.ToString("C2") : "$0.00";
            }
            catch
            {
                lblCambio.Text = "$0.00";
            }
        }

        private void frmFinalizarVenta_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    btnAtras.PerformClick();
                    break;
                case Keys.F1:
                    btnFinalizar.PerformClick();
                    break;
                case Keys.F3:
                    btnRegistro.PerformClick();
                    break;
            }
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            // Nota: Asegúrate de que el nombre del formulario sea correcto (ej. frmClientes)
            using (var frm = new FormClientes())
            {
                frm.ShowDialog();
            }
        }


        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN DE CLIENTE
            // Verificamos que se haya buscado y encontrado un cliente válido
            if (IdClienteSeleccionado <= 0)
            {
                MessageBox.Show("Debe identificar a un cliente por su DUI o registrarlo (F3) antes de finalizar.",
                                "Validación de Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDuiCliente.Focus();
                return;
            }

            // 2. VALIDACIÓN DE MONTO
            decimal total = TotalVentaRecibido;
            decimal pagaCon = 0;

            // Intentamos convertir el texto a decimal de forma segura
            if (!decimal.TryParse(txtCantidad.Text, out pagaCon))
            {
                MessageBox.Show("Por favor, ingrese un monto de pago válido.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCantidad.Focus();
                return;
            }

            if (pagaCon < total)
            {
                MessageBox.Show("El monto pagado es insuficiente para cubrir el total de la venta.",
                                "Pago Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            // 3. CUADRO DE CONFIRMACIÓN (ShowDialog)
            DialogResult pregunta = MessageBox.Show("¿Está seguro que desea finalizar esta venta?",
                                                    "Confirmar Venta - Coreas ERP",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

            if (pregunta == DialogResult.Yes)
            {
                // Si el usuario confirma, cerramos con éxito
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            // Si elige 'No', el formulario se queda abierto para corregir algo
        }

        private void lblNombreCliente_Click(object sender, EventArgs e)
        {

        }

    }
}