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
using System.IO; // Necesario para verificar archivos de imagen

namespace Coreas_ERP.CapaPresentacion
{
    public partial class frmInventario : Form
    {
        // Variables para controlar si estamos editando
        private bool Editar = false;
        private string idProducto = null;

        public frmInventario()
        {
            InitializeComponent();
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);
            CargarCategorias();
            ListarProductos();
        }

        // 1. CARGAR CATEGORÍAS AL COMBOBOX
        private void CargarCategorias()
        {
            try
            {
                CD_Productos objeto = new CD_Productos();
                DataTable dt = objeto.ListarCategorias();

                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "Nombre";    // Lo que el usuario ve
                cmbCategoria.ValueMember = "IdCategoria"; // El ID interno para la BD
                cmbCategoria.SelectedIndex = -1;          // Inicia vacío
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        // 2. LISTAR PRODUCTOS EN EL GRID
        private void ListarProductos()
        {
            try
            {
                CD_Productos objetoData = new CD_Productos();
                dgvProductos.DataSource = objetoData.ListarProductos();

                // Ocultamos columnas de IDs o rutas si no queremos que saturen la vista
                if (dgvProductos.Columns.Contains("Imagen"))
                    dgvProductos.Columns["Imagen"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de productos: " + ex.Message);
            }
        }

        // 3. BOTÓN GUARDAR (INSERTAR O EDITAR)
        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Por favor seleccione una categoría válida.");
                return;
            }

            try
            {
                CD_Productos objetoDatos = new CD_Productos();
                int idCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);

                // Obtenemos la ruta de la imagen desde el Tag del PictureBox
                string rutaImagen = pbImagenProducto.Tag != null ? pbImagenProducto.Tag.ToString() : "";

                if (Editar == false)
                {
                    // MODO INSERTAR
                    objetoDatos.InsertarProducto(
                        txtCodigoBarras.Text,
                        txtNombre.Text,
                        idCategoria,
                        Convert.ToDecimal(txtPrecioVenta.Text),
                        Convert.ToDecimal(txtPrecioCosto.Text),
                        Convert.ToInt32(txtStockActual.Text),
                        Convert.ToInt32(txtStockMinimo.Text),
                        rutaImagen
                    );
                    MessageBox.Show("¡Producto guardado exitosamente!");
                }
                else
                {
                    // MODO EDITAR
                    objetoDatos.EditarProducto(
                        txtCodigoBarras.Text,
                        txtNombre.Text,
                        idCategoria,
                        Convert.ToDecimal(txtPrecioVenta.Text),
                        Convert.ToDecimal(txtPrecioCosto.Text),
                        Convert.ToInt32(txtStockActual.Text),
                        Convert.ToInt32(txtStockMinimo.Text),
                        rutaImagen,
                        Convert.ToInt32(idProducto) // Necesitamos el ID para saber cuál editar
                    );
                    MessageBox.Show("¡Producto editado exitosamente!");
                    Editar = false;
                    idProducto = null;
                }

                ListarProductos();
                LimpiarCampos();
                pbImagenProducto.Image = null;
                pbImagenProducto.Tag = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar producto: " + ex.Message);
            }
        }

        // 4. BOTÓN SUBIR IMAGEN
        private void btnSubirImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog selector = new OpenFileDialog();
            selector.Filter = "Imágenes (*.jpg; *.png; *.jpeg)|*.jpg;*.png;*.jpeg";

            if (selector.ShowDialog() == DialogResult.OK)
            {
                pbImagenProducto.Image = Image.FromFile(selector.FileName);
                pbImagenProducto.Tag = selector.FileName; // Guardamos la ruta física
            }
        }

        // 5. BOTÓN EDITAR (CARGAR DATOS AL FORMULARIO)
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                Editar = true;
                // Asignamos los valores de la fila a los controles
                // Asegúrate que los nombres entre "" coincidan con los de tu BD/DataTable
                idProducto = dgvProductos.CurrentRow.Cells["IdProducto"].Value.ToString();
                txtCodigoBarras.Text = dgvProductos.CurrentRow.Cells["CodigoBarras"].Value.ToString();
                txtNombre.Text = dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();
                cmbCategoria.Text = dgvProductos.CurrentRow.Cells["NombreCategoria"].Value.ToString();
                txtPrecioCosto.Text = dgvProductos.CurrentRow.Cells["PrecioCosto"].Value.ToString();
                txtPrecioVenta.Text = dgvProductos.CurrentRow.Cells["PrecioVenta"].Value.ToString();
                txtStockActual.Text = dgvProductos.CurrentRow.Cells["StockActual"].Value.ToString();
                txtStockMinimo.Text = dgvProductos.CurrentRow.Cells["StockMinimo"].Value.ToString();

                string ruta = dgvProductos.CurrentRow.Cells["Imagen"].Value.ToString();
                if (File.Exists(ruta))
                {
                    pbImagenProducto.Image = Image.FromFile(ruta);
                    pbImagenProducto.Tag = ruta;
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar.");
            }
        }

        // 6. BOTÓN ELIMINAR
        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                DialogResult pregunta = MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo);
                if (pregunta == DialogResult.Yes)
                {
                    CD_Productos objeto = new CD_Productos();
                    int idEliminar = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
                    objeto.EliminarProducto(idEliminar);
                    MessageBox.Show("Eliminado con éxito");
                    ListarProductos();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
            }
        }

        private void LimpiarCampos()
        {
            txtCodigoBarras.Clear();
            txtNombre.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtPrecioCosto.Text = "0.00";
            txtPrecioVenta.Text = "0.00";
            txtStockActual.Text = "0";
            txtStockMinimo.Text = "0";
            pbImagenProducto.Image = null;
            pbImagenProducto.Tag = null;
        }

        // Evento opcional para ver la foto al hacer clic en el grid
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                string ruta = dgvProductos.CurrentRow.Cells["Imagen"].Value.ToString();
                if (File.Exists(ruta)) pbImagenProducto.Image = Image.FromFile(ruta);
                else pbImagenProducto.Image = null;
            }
        }

        private void btnEliminarProducto_Click_1(object sender, EventArgs e)
        {


            // 1. Validamos que haya una fila seleccionada en el dgvProductos
            if (dgvProductos.SelectedRows.Count > 0)
            {
                // 2. Pedimos confirmación para evitar accidentes
                DialogResult result = MessageBox.Show("¿Seguro que desea eliminar este producto de Coreas ERP?",
                    "Eliminar Producto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        CD_Productos objeto = new CD_Productos();

                        // 3. CAPTURAMOS EL ID: Verifica que en tu SQL el nombre sea "IdProducto"
                        // Si en el diseño de tu tabla se llama distinto, cámbialo aquí
                        int idEliminar = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);

                        // 4. Llamamos a la Capa de Datos
                        objeto.EliminarProducto(idEliminar);

                        MessageBox.Show("Producto eliminado correctamente.");

                        // 5. Refrescamos la lista para que desaparezca del cuadro gris
                        ListarProductos();
                        // 2. ¡ESTO ES LO QUE FALTA! Limpiamos el rastro de la imagen
                        pbImagenProducto.Image = null;
                        pbImagenProducto.Tag = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo eliminar: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila completa haciendo clic en la flechita de la izquierda.");
            }

        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // 1. Verificamos que se haya hecho clic en una fila válida
                if (dgvProductos.CurrentRow != null)
                {
                    // 2. Obtenemos la ruta de la columna "Imagen" (Asegúrate que el nombre coincida con tu SQL)
                    string ruta = dgvProductos.CurrentRow.Cells["Imagen"].Value.ToString();

                    // 3. Si la ruta existe en tu computadora, la mostramos
                    if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
                    {
                        pbImagenProducto.Image = Image.FromFile(ruta);
                        pbImagenProducto.SizeMode = PictureBoxSizeMode.Zoom; // Para que se ajuste bonito
                    }
                    else
                    {
                        // Si no hay imagen, limpiamos el cuadro
                        pbImagenProducto.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                // A veces da error si el archivo fue movido o borrado
                pbImagenProducto.Image = null;
            }

        }

        private void btnEditarProducto_Click(object sender, EventArgs e)

        {
            // 1. Verificamos que el usuario haya seleccionado una fila
            if (dgvProductos.SelectedRows.Count > 0)
            {
                // 2. Activamos el modo edición
                Editar = true;

                // 3. Capturamos el ID del producto para saber cuál vamos a actualizar después
                idProducto = dgvProductos.CurrentRow.Cells["IdProducto"].Value.ToString();

                // 4. Pasamos los datos del Grid a los TextBox
                // Asegúrate de que los nombres entre comillas sean iguales a los de tu SQL
                txtCodigoBarras.Text = dgvProductos.CurrentRow.Cells["CodigoBarras"].Value.ToString();
                txtNombre.Text = dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();
                cmbCategoria.Text = dgvProductos.CurrentRow.Cells["NombreCategoria"].Value.ToString();
                txtPrecioVenta.Text = dgvProductos.CurrentRow.Cells["PrecioVenta"].Value.ToString();
                txtPrecioCosto.Text = dgvProductos.CurrentRow.Cells["PrecioCosto"].Value.ToString();
                txtStockActual.Text = dgvProductos.CurrentRow.Cells["StockActual"].Value.ToString();
                txtStockMinimo.Text = dgvProductos.CurrentRow.Cells["StockMinimo"].Value.ToString();

                // 5. Cargamos la imagen si existe la ruta
                string ruta = dgvProductos.CurrentRow.Cells["Imagen"].Value.ToString();
                if (!string.IsNullOrEmpty(ruta) && System.IO.File.Exists(ruta))
                {
                    pbImagenProducto.Image = Image.FromFile(ruta);
                    pbImagenProducto.Tag = ruta; // Guardamos la ruta en el Tag para el Guardar
                }
                else
                {
                    pbImagenProducto.Image = null;
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila completa de la tabla.");
            }

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }
    }
}