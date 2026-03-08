using System.Data;

namespace Coreas_ERP.CapaPresentacion
{
    public partial class frmListaProductos : Form
    {
        // 1. Estas variables "guardan" lo que elegiste para llevárselo a Ventas
        public int IdSeleccionado;
        public string NombreSeleccionado;
        public decimal PrecioSeleccionado;
        public string CodigoSeleccionado; // Nueva variable para el Código de Barras

        public frmListaProductos()
        {
            InitializeComponent();
        }

        private void frmListaProductos_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);// Al cargar, muestra todos los productos de una vez
            txtFiltro.Focus();
            actualizarTabla(""); // Esto llena el grid con todas las columnas

            // --- AQUÍ LIMPIAMOS LA VISTA ---
            if (dgvBusqueda.Columns.Count > 0)
            {
                // 1. Ocultamos lo que el cajero no debe ver pero el sistema sí usa
                if (dgvBusqueda.Columns.Contains("IdProducto"))
                    dgvBusqueda.Columns["IdProducto"].Visible = false;

                // 2. Cambiamos los nombres de los encabezados para que se vean bien
                if (dgvBusqueda.Columns.Contains("Nombre"))
                    dgvBusqueda.Columns["Nombre"].HeaderText = "Descripción del Producto";

                if (dgvBusqueda.Columns.Contains("PrecioVenta"))
                    dgvBusqueda.Columns["PrecioVenta"].HeaderText = "Precio Unitario";

                if (dgvBusqueda.Columns.Contains("StockActual"))
                    dgvBusqueda.Columns["StockActual"].HeaderText = "Existencias";

                // 3. Ajustamos el ancho para que llene el formulario
                dgvBusqueda.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // 2. Este busca mientras escribes el nombre
        // Asegúrate de que este sea el único método de cambio de texto

        /*private void SeleccionarYEnviar()
        {
            if (dgvBusqueda.CurrentRow != null)
            {
                // 1. Capturamos los datos de la fila actual
                // Ojo: Asegurate que los nombres en las comillas sean los mismos que devuelve tu SP
                IdSeleccionado = Convert.ToInt32(dgvBusqueda.CurrentRow.Cells["IdProducto"].Value);
                NombreSeleccionado = dgvBusqueda.CurrentRow.Cells["Nombre"].Value.ToString();
                PrecioSeleccionado = Convert.ToDecimal(dgvBusqueda.CurrentRow.Cells["PrecioVenta"].Value);

                // 2. Cerramos indicando que TODO SALIÓ BIEN
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }*/

        // Vinculá este al evento CellDoubleClick del DataGrid

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            actualizarTabla(txtFiltro.Text);
        }

        private void actualizarTabla(string busqueda)
        {
            try
            {
                CapaDatos.CD_Productos obj = new CapaDatos.CD_Productos();
                // Llamamos al SP que ya confirmamos que está bien
                DataTable dt = obj.FiltrarPorNombre(busqueda);

                dgvBusqueda.DataSource = dt;

                // Re-aplicamos los nombres de las columnas porque al cambiar el DataSource se resetean
                if (dgvBusqueda.Columns.Count > 0)
                {
                    if (dgvBusqueda.Columns.Contains("IdProducto")) dgvBusqueda.Columns["IdProducto"].Visible = false;
                    if (dgvBusqueda.Columns.Contains("Nombre")) dgvBusqueda.Columns["Nombre"].HeaderText = "Descripción del Producto";
                    if (dgvBusqueda.Columns.Contains("PrecioVenta")) dgvBusqueda.Columns["PrecioVenta"].HeaderText = "Precio Unitario";
                    if (dgvBusqueda.Columns.Contains("StockActual")) dgvBusqueda.Columns["StockActual"].HeaderText = "Existencias";

                    dgvBusqueda.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                // Esto te dirá si hay un error de conexión con la base de datos de CBG
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }



        // 3. Este cierra la ventana y manda los datos al POS
        // 3. Este cierra la ventana y manda los datos al POS
        private void dgvBusqueda_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Solo si hizo clic en una fila con datos (no en el encabezado)
            if (e.RowIndex >= 0)
            {
                // Llamamos directamente al método que ya tiene la lógica de captura
                SeleccionarYEnviar();
            }
        }

        private void SeleccionarYEnviar()
        {
            if (dgvBusqueda.CurrentRow != null)
            {
                try
                {
                    // Obtenemos la fila de datos directamente
                    DataRowView filaActual = (DataRowView)dgvBusqueda.CurrentRow.DataBoundItem;

                    // Asignamos a las variables públicas de Coreas ERP
                    IdSeleccionado = Convert.ToInt32(filaActual["IdProducto"]);
                    NombreSeleccionado = filaActual["Nombre"].ToString();
                    PrecioSeleccionado = Convert.ToDecimal(filaActual["PrecioVenta"]);

                    // Si el SP ya tiene la columna, esto funcionará perfecto
                    CodigoSeleccionado = filaActual["CodigoBarras"].ToString();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Asegurate de que el SP devuelva 'CodigoBarras'. Error: " + ex.Message);
                }
            }
        }
        private void dgvBusqueda_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void txtFiltro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); // Cerrar sin seleccionar nada
            }

            if (e.KeyCode == Keys.Enter)
            {
                // Si hay resultados, seleccionamos el primero de la lista
                if (dgvBusqueda.Rows.Count > 0)
                {
                    dgvBusqueda_CellDoubleClick(null, new DataGridViewCellEventArgs(0, 0));
                }
            }
        }

        private void txtFiltro_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void dgvBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
        
            if (e.KeyCode == Keys.Enter)
            {
                // Evitamos que el Enter salte a la fila de abajo
                e.Handled = true;
                SeleccionarYEnviar();
            }
        }
    
    }
}