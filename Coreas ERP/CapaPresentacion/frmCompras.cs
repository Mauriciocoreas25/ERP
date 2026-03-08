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
    public partial class frmCompras : Form
    {
        public frmCompras()
        {
            InitializeComponent();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Usamos la lógica de productos o creamos CD_Proveedores para listar
                CD_Productos objeto = new CD_Productos();
                DataTable dt = objeto.ListarProveedores(); // Asegúrate de tener este SP en SQL

                cmbProveedor.DataSource = dt;
                cmbProveedor.DisplayMember = "NombreEmpresa";
                cmbProveedor.ValueMember = "IdProveedor";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }

        }

        private void frmCompras_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);
            try
            {
                CD_Productos objPro = new CD_Productos();
                DataTable dt = objPro.ListarProveedores();

                cmbProveedor.DataSource = dt;
                cmbProveedor.DisplayMember = "NombreEmpresa"; // Lo que el usuario ve
                cmbProveedor.ValueMember = "IdProveedor";     // El ID que se guarda en la BD

                // Esto evita que aparezca un proveedor seleccionado por defecto al abrir
                cmbProveedor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }
        // 1. Crea este método dentro de tu formulario
        private void ejecutarBusquedaSku()
        {
            try
            {
                CD_Productos objetoProd = new CD_Productos();
                DataTable datos = objetoProd.BuscarPorSku(txtSku.Text);

                if (datos.Rows.Count > 0)
                {
                    txtNombre.Text = datos.Rows[0]["Nombre"].ToString();
                    txtPrecioCosto.Text = datos.Rows[0]["PrecioCosto"].ToString();
                    txtNombre.Tag = datos.Rows[0]["IdProducto"].ToString();
                    // No ponemos Focus aquí para no interrumpir el Tab del usuario
                }
                else
                {
                    MessageBox.Show("Producto no encontrado en Coreas ERP.");
                    txtNombre.Text = "0";
                    txtPrecioCosto.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // 2. Ahora tus eventos solo llaman a ese método:
        private void txtSku_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                ejecutarBusquedaSku();
                txtCantidad.Focus(); // Con Enter sí queremos saltar a cantidad
                e.Handled = true;
            }
        }
        private void CalcularTotalFactura()
        {
            decimal totalGeneral = 0;
            foreach (DataGridViewRow fila in dgvDetalleCompra.Rows)
            {
                // Sumamos la columna 'subtotal' (índice 5 si es la sexta columna)
                if (fila.Cells[5].Value != null)
                {
                    totalGeneral += Convert.ToDecimal(fila.Cells[5].Value);
                }
            }
            // Suponiendo que tienes un Label para mostrar el total
            lblTotalCompra.Text = totalGeneral.ToString("N2");
        }

       

        private void txtSku_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregarAlCarrito_Click(object sender, EventArgs e)

        {
            // 1. Definir las variables que estaban marcadas en rojo
            int cantidad = 0;
            decimal costo = 0;
            decimal subtotal = 0;

            try
            {
                // 2. Convertir los valores de los TextBox
                cantidad = Convert.ToInt32(txtCantidad.Text);
                costo = Convert.ToDecimal(txtPrecioCosto.Text);
                subtotal = cantidad * costo;

                // 3. Agregar la fila al DataGridView
                // Asegúrate de que tu Grid tenga exactamente 6 columnas creadas en el diseñador
                dgvDetalleCompra.Rows.Add(
                    txtNombre.Tag.ToString(), // ID oculto
                    txtSku.Text,
                    txtNombre.Text,
                    cantidad,
                    costo,
                    subtotal
                );

                // 4. Llamar al método de suma (debes crearlo abajo)
                CalcularTotalFactura();

                // 5. Limpiar campos
                txtSku.Clear();
                txtNombre.Clear();
                txtPrecioCosto.Text = "0.00";
                txtCantidad.Text = "0";
                txtSku.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
        }

        private void btnCerrarCompra_Click(object sender, EventArgs e)
        {
            if (dgvDetalleCompra.Rows.Count > 0)
            {
                try
                {
                    CD_Compras objCompra = new CD_Compras();

                    // Recorremos el preliminar del DataGridView
                    foreach (DataGridViewRow fila in dgvDetalleCompra.Rows)
                    {
                        if (fila.Cells[0].Value != null)
                        {
                            // Enviamos línea por línea a la BD para que sume al inventario
                            objCompra.ProcesarNuevaCompra(
                                Convert.ToInt32(cmbProveedor.SelectedValue), // Asegúrate de tener cargado el proveedor
                                Convert.ToDecimal(lblTotalCompra.Text),
                                Convert.ToInt32(fila.Cells[0].Value), // ID Producto
                                Convert.ToInt32(fila.Cells[3].Value), // Cantidad
                                Convert.ToDecimal(fila.Cells[4].Value) // Costo
                            );
                        }
                    }
                    MessageBox.Show("Compra registrada. El stock de Coreas Business Group ha sido actualizado.");
                    dgvDetalleCompra.Rows.Clear();
                    lblTotalCompra.Text = "0.00";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al procesar: " + ex.Message);
                }
            }
        }
    }
 
}

