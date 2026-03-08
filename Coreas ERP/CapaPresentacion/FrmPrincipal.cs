using System;
using System.Windows.Forms;

namespace Coreas_ERP.CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        // ESTA ES LA FUNCIÓN QUE LANZA LOS FORMULARIOS AL PANEL
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            // Si ya hay un formulario abierto en el panel, lo quitamos
            if (this.panelContenedor.Controls.Count > 0)
                this.panelContenedor.Controls.RemoveAt(0);

            // Configuramos el formulario hijo
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            // Lo metemos al panel contenedor
            this.panelContenedor.Controls.Add(formularioHijo);
            this.panelContenedor.Tag = formularioHijo;

            // ¡ESTO ES LO QUE FALTA! Hacerlo visible
            formularioHijo.Show();
        }

        // BOTÓN CLIENTES
        private void btnMenuClientes_Click(object sender, EventArgs e)
        {

            // Llama a la función y le pasa tu formulario de clientes
            AbrirFormularioEnPanel(new FormClientes());
        }

        // BOTÓN PRODUCTOS / INVENTARIO
        private void btnMenuProductos_Click(object sender, EventArgs e)
        {
            // Llama a la función y le pasa tu formulario de inventario
            AbrirFormularioEnPanel(new frmInventario());
        }

        // BOTÓN SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            Temas.Aplicar(this, Temas.Modo.Light);// Aquí puedes dejarlo vacío o abrir una bienvenida
                                                  // 2. Control de Acceso por Niveles
            switch (UsuarioSesion.NivelAcceso)
            {
                case 1: // NIVEL MAESTRO (Mauricio Coreas)
                        // Tiene acceso total a todo el Coreas ERP. No ocultamos nada.
                    break;

                case 2: // NIVEL GERENTE / ADMIN
                        // El gerente puede vender, ver inventario y hacer compras.
                        // Pero ocultamos botones de configuración técnica o gestión de usuarios (si los tuvieras).
                        // Por ejemplo, si tuvieras un botón de 'Configuración' o 'Usuarios':
                        // btnMenuUsuarios.Visible = false; 
                    break;

                case 3: // NIVEL CAJERO
                        // El cajero solo debe ver lo básico para operar en el día a día.
                        // Ocultamos Compras e Inventario/Productos para evitar que alteren costos o existencias.
                    btnCompras.Visible = false;
                    btnMenuProductos.Visible = false;

                    // Solo dejamos visibles: btnMenuClientes y btnPos (Ventas).
                    break;

                default:
                    // Si por algún error el nivel no es válido, cerramos por seguridad.
                    Application.Exit();
                    break;
            }
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new frmCompras());
            /* // Creamos la instancia del nuevo formulario de compras
             CapaPresentacion.frmCompras ventana = new CapaPresentacion.frmCompras();

             // Lo mostramos
             ventana.Show();*/

            // OPCIONAL: Si quieres que se muestre dentro de un panel (como en un Dashboard)
            // ventana.TopLevel = false;
            // ventana.FormBorderStyle = FormBorderStyle.None;
            // ventana.Dock = DockStyle.Fill;
            // pnlContenedor.Controls.Add(ventana);
            // pnlContenedor.Tag = ventana;
            // ventana.BringToFront();
        }

        private void btnPos_Click(object sender, EventArgs e)
        {
            // Abrimos el formulario de ventas (frmVentas)
            using (frmVentas pos = new frmVentas())
            {
                pos.ShowDialog();
            }
        }

      
    }
}