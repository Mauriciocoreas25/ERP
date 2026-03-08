using Coreas_ERP.CapaDatos;
using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Coreas_ERP.CapaPresentacion
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
            this.KeyPreview = true;
            dgvCarritoVentas.CellEndEdit += new DataGridViewCellEventHandler(dgvCarritoVentas_CellEndEdit);
        }

        // Variables para el ticket final
        string efectivoTicket = "$0.00";
        string cambioTicket = "$0.00";
        string clienteTicket = "Consumidor Final";
        string nrcTicket = "N/A";

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1: btnTicket.PerformClick(); return true;
                case Keys.F2: btnCf.PerformClick(); return true;
                case Keys.F3: btnCcf.PerformClick(); return true;
                case Keys.F4: btnEnvio.PerformClick(); return true;
                case Keys.F5: btnCotizacion.PerformClick(); return true;
                case Keys.F6: btnRetiro.PerformClick(); return true;
                case Keys.F11: btnCorteX.PerformClick(); return true;
                case Keys.F12: btnCorteZ.PerformClick(); return true;

            }

            if (keyData == Keys.Enter && dgvCarritoVentas.Focused)
            {
                if (dgvCarritoVentas.CurrentCell != null && dgvCarritoVentas.CurrentCell.ColumnIndex == 0)
                {
                    string sku = dgvCarritoVentas.CurrentCell.EditedFormattedValue.ToString().Trim();
                    if (!string.IsNullOrEmpty(sku))
                    {
                        EjecutarBusquedaSku(sku);
                        return true;
                    }
                }
            }

            if (keyData == Keys.Space && dgvCarritoVentas.Focused && !dgvCarritoVentas.IsCurrentCellInEditMode)
            {
                AbrirBuscadorEmergente();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void EjecutarBusquedaSku(string sku)
        {
            CD_Productos obj = new CD_Productos();
            DataTable dt = obj.BuscarPorSku(sku);

            if (dt != null && dt.Rows.Count > 0)
            {
                var fila = dgvCarritoVentas.CurrentRow;
                decimal precioVenta = Convert.ToDecimal(dt.Rows[0]["PrecioVenta"]);
                int cantidadInicial = 1;

                fila.Cells["IdProducto"].Value = dt.Rows[0]["IdProducto"];
                fila.Cells["Nombre"].Value = dt.Rows[0]["Nombre"].ToString();
                fila.Cells["Precio"].Value = precioVenta;
                fila.Cells["Cantidad"].Value = cantidadInicial;
                fila.Cells["Total"].Value = precioVenta * cantidadInicial;

                dgvCarritoVentas.CurrentCell = fila.Cells["Cantidad"];
                CalcularTotalGeneral();
            }
            else
            {
                MessageBox.Show("El código '" + sku + "' no existe.");
            }
        }

        private void dgvCarritoVentas_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCarritoVentas.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                try
                {
                    var fila = dgvCarritoVentas.Rows[e.RowIndex];
                    decimal precio = fila.Cells["Precio"].Value != null ? Convert.ToDecimal(fila.Cells["Precio"].Value) : 0;
                    int cant = fila.Cells["Cantidad"].Value != null ? Convert.ToInt32(fila.Cells["Cantidad"].Value) : 0;

                    fila.Cells["Total"].Value = precio * cant;
                    CalcularTotalGeneral();
                }
                catch
                {
                    dgvCarritoVentas.Rows[e.RowIndex].Cells["Cantidad"].Value = 1;
                }
            }
        }

        private void CalcularTotalGeneral()
        {
            decimal totalGeneral = 0;
            foreach (DataGridViewRow f in dgvCarritoVentas.Rows)
            {
                if (!f.IsNewRow && f.Cells["Total"].Value != null)
                {
                    totalGeneral += Convert.ToDecimal(f.Cells["Total"].Value);
                }
            }
            LblTotal1.Text = totalGeneral.ToString("C2");
        }

        private void AbrirBuscadorEmergente()
        {
            using (var buscador = new frmListaProductos())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    var fila = dgvCarritoVentas.CurrentRow;
                    if (fila != null)
                    {
                        fila.Cells["IdProducto"].Value = buscador.IdSeleccionado;
                        fila.Cells["Sku"].Value = buscador.CodigoSeleccionado;
                        fila.Cells["Nombre"].Value = buscador.NombreSeleccionado;
                        fila.Cells["Precio"].Value = buscador.PrecioSeleccionado;
                        fila.Cells["Cantidad"].Value = 1;
                        fila.Cells["Total"].Value = buscador.PrecioSeleccionado;

                        dgvCarritoVentas.CurrentCell = fila.Cells["Cantidad"];
                        CalcularTotalGeneral();
                    }
                }
            }
        }

        /*private void ProcesarCobro()
        {
            if (dgvCarritoVentas.Rows.Count <= 1 && dgvCarritoVentas.Rows[0].Cells["IdProducto"].Value == null)
            {
                MessageBox.Show("No hay productos para vender.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (frmFinalizarVenta finalizar = new frmFinalizarVenta())
            {
                try
                {
                    string totalTexto = LblTotal1.Text.Replace("$", "").Replace(",", "").Trim();
                    finalizar.TotalVentaRecibido = Convert.ToDecimal(totalTexto);
                }
                catch { finalizar.TotalVentaRecibido = 0; }

                if (finalizar.ShowDialog() == DialogResult.OK)
                {
                    CD_Ventas objetoVenta = new CD_Ventas();
                    int idVentaTemporal = 0; // Para encadenar productos al mismo ticket

                    try
                    {
                        foreach (DataGridViewRow fila in dgvCarritoVentas.Rows)
                        {
                            if (!fila.IsNewRow && fila.Cells["IdProducto"].Value != null)
                            {
                                // AQUÍ ESTÁ EL CAMBIO:
                                // Guardamos el resultado en idVentaTemporal. 
                                // Si devuelve > 0, es que la operación fue exitosa.
                                idVentaTemporal = objetoVenta.Registrar(
                                    finalizar.IdClienteSeleccionado,
                                    UsuarioSesion.IdUsuario,
                                    "Ticket",
                                    finalizar.TotalVentaRecibido,
                                    "Efectivo",
                                    Convert.ToInt32(fila.Cells["IdProducto"].Value),
                                    Convert.ToInt32(fila.Cells["Cantidad"].Value),
                                    Convert.ToDecimal(fila.Cells["Precio"].Value),
                                    idVentaTemporal // Se lo pasamos al siguiente giro del ciclo
                                );

                                // Si en algún punto devuelve 0, es porque algo falló en SQL
                                if (idVentaTemporal == 0) break;
                            }
                        }

                        // Si terminamos el ciclo y tenemos un ID válido, todo fue un éxito
                        if (idVentaTemporal > 0)
                        {
                            efectivoTicket = finalizar.txtCantidad.Text;
                            cambioTicket = finalizar.lblCambio.Text;
                            clienteTicket = finalizar.lblNombreCliente.Text;

                            ImprimirTicket();
                            LimpiarCarrito();
                            MessageBox.Show("Venta completada e inventario actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se pudo completar el registro en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al registrar venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }*/
        private void ProcesarCobro()
        {
            // 1. Verificación básica de productos en carrito
            if (dgvCarritoVentas.Rows.Count <= 1 && dgvCarritoVentas.Rows[0].Cells["IdProducto"].Value == null)
            {
                MessageBox.Show("No hay productos para vender.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // --- EL PRIMER CANDADO (PREVENTIVO) ---
            CD_Ventas objetoVenta = new CD_Ventas(); // Instanciamos la capa de datos
            if (objetoVenta.EsCajaCerrada())
            {
                MessageBox.Show("ATENCIÓN: No se pueden realizar más ventas. El Corte Z ya fue generado para este día.",
                                "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return; // Detenemos el proceso por completo
            }
            // --------------------------------------

            using (frmFinalizarVenta finalizar = new frmFinalizarVenta())
            {
                try
                {
                    string totalTexto = LblTotal1.Text.Replace("$", "").Replace(",", "").Trim();
                    finalizar.TotalVentaRecibido = Convert.ToDecimal(totalTexto);
                }
                catch { finalizar.TotalVentaRecibido = 0; }

                if (finalizar.ShowDialog() == DialogResult.OK)
                {
                    int idVentaTemporal = 0; // Para encadenar productos al mismo ticket

                    try
                    {
                        foreach (DataGridViewRow fila in dgvCarritoVentas.Rows)
                        {
                            if (!fila.IsNewRow && fila.Cells["IdProducto"].Value != null)
                            {
                                // Registramos y encadenamos productos
                                idVentaTemporal = objetoVenta.Registrar(
                                    finalizar.IdClienteSeleccionado,
                                    UsuarioSesion.IdUsuario,
                                    "Ticket",
                                    finalizar.TotalVentaRecibido,
                                    "Efectivo",
                                    Convert.ToInt32(fila.Cells["IdProducto"].Value),
                                    Convert.ToInt32(fila.Cells["Cantidad"].Value),
                                    Convert.ToDecimal(fila.Cells["Precio"].Value),
                                    idVentaTemporal
                                );

                                if (idVentaTemporal == 0) break;
                            }
                        }

                        if (idVentaTemporal > 0)
                        {
                            efectivoTicket = finalizar.txtCantidad.Text;
                            cambioTicket = finalizar.lblCambio.Text;
                            clienteTicket = finalizar.lblNombreCliente.Text;

                            ImprimirTicket();
                            LimpiarCarrito();
                            MessageBox.Show("Venta completada e inventario actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se pudo completar el registro en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al registrar venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void LimpiarCarrito()
        {
            dgvCarritoVentas.Rows.Clear();
            LblTotal1.Text = "$0.00";
            dgvCarritoVentas.Focus();
        }

        // Eventos de botones
        private void btnTicket_Click(object sender, EventArgs e) => ProcesarCobro();
        private void btnCf_Click(object sender, EventArgs e) => ProcesarCobro();
        private void btnCcf_Click(object sender, EventArgs e) => ProcesarCobro();
        private void btnEnvio_Click(object sender, EventArgs e) => ProcesarCobro();
        private void btnCotizacion_Click(object sender, EventArgs e) => ProcesarCobro();

        private void ImprimirTicket()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            pd.PrintPage += new PrintPageEventHandler(GenerarDiseñoTicket);

            try { pd.Print(); }
            catch (Exception ex) { MessageBox.Show("Error al imprimir: " + ex.Message); }
        }

        private void GenerarDiseñoTicket(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitulo = new Font("Arial", 10, FontStyle.Bold);
            Font fontCuerpo = new Font("Arial", 8, FontStyle.Regular);
            Font fontNegrita = new Font("Arial", 8, FontStyle.Bold);
            int y = 20;
            int margen = 10;

            g.DrawString("COREAS BUSINESS GROUP (CBG)", fontTitulo, Brushes.Black, margen, y);
            y += 15;
            g.DrawString("NRC: 123456-7  |  NIT: 0614-110193-102-5", fontCuerpo, Brushes.Black, margen, y);
            y += 12;
            g.DrawString("San Miguel, El Salvador", fontCuerpo, Brushes.Black, margen, y);
            y += 15;
            g.DrawString("--------------------------------------------------", fontCuerpo, Brushes.Black, margen, y);
            y += 12;

            g.DrawString($"FECHA: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", fontCuerpo, Brushes.Black, margen, y);
            y += 12;
            g.DrawString($"CLIENTE: {clienteTicket}", fontCuerpo, Brushes.Black, margen, y);
            y += 15;

            g.DrawString("DESCRIPCION          CANT    SUBTOT", fontNegrita, Brushes.Black, margen, y);
            y += 15;

            foreach (DataGridViewRow fila in dgvCarritoVentas.Rows)
            {
                if (!fila.IsNewRow && fila.Cells["Nombre"].Value != null)
                {
                    string nombre = fila.Cells["Nombre"].Value.ToString();
                    if (nombre.Length > 18) nombre = nombre.Substring(0, 15) + "...";
                    string cant = fila.Cells["Cantidad"].Value.ToString();
                    string subtotal = Convert.ToDecimal(fila.Cells["Total"].Value).ToString("N2");

                    g.DrawString($"{nombre.PadRight(20)} {cant.PadRight(8)} ${subtotal}", fontCuerpo, Brushes.Black, margen, y);
                    y += 12;
                }
            }

            y += 10;
            g.DrawString("--------------------------------------------------", fontCuerpo, Brushes.Black, margen, y);
            y += 12;
            g.DrawString($"TOTAL A PAGAR:".PadRight(25) + LblTotal1.Text, fontTitulo, Brushes.Black, margen, y);
            y += 15;
            g.DrawString($"EFECTIVO:".PadRight(30) + $"${efectivoTicket}", fontCuerpo, Brushes.Black, margen, y);
            y += 12;
            g.DrawString($"CAMBIO:".PadRight(32) + cambioTicket, fontCuerpo, Brushes.Black, margen, y);
            y += 20;
            g.DrawString("¡GRACIAS POR SU COMPRA!", fontNegrita, Brushes.Black, margen + 20, y);
        }
        private void frmVentas_Load(object sender, EventArgs e)
        {

            Temas.Aplicar(this, Temas.Modo.Light);
        }

        private void btnRetiro_Click(object sender, EventArgs e)
        {
            // 1. Abrimos el validador
            using (var validar = new frmValidarPermiso())
            {
                if (validar.ShowDialog() == DialogResult.OK)
                {
                    // 2. Si llegamos aquí, es porque puso una clave de Admin correcta.
                    // Ahora abrimos el formulario de retiro y le pasamos el nombre del Admin.
                    using (var retiro = new frmRetiroCaja())
                    {
                        retiro.NombreAdminAutoriza = validar.NombreUsuarioEncontrado;

                        if (retiro.ShowDialog() == DialogResult.OK)
                        {
                            // El retiro ya se guardó en la base de datos con éxito
                            MessageBox.Show("Dinero retirado y registrado correctamente.", "CBG ERP");
                        }
                    }
                }
            }
        }
        private void ImprimirCorteX(int idParaReporte)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Font fTitulo = new Font("Arial", 10, FontStyle.Bold);
                Font fCuerpo = new Font("Arial", 8, FontStyle.Regular);
                int y = 20;
                int margen = 10;

                try
                {
                    CD_Reportes cd = new CD_Reportes();
                    DataTable dt = cd.ObtenerDatosCorteX(UsuarioSesion.IdUsuario);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];

                        g.DrawString("COREAS BUSINESS GROUP (CBG)", fTitulo, Brushes.Black, margen, y); y += 15;
                        g.DrawString("*** REPORTE DE CORTE X ***", fTitulo, Brushes.Black, margen + 20, y); y += 20;
                        g.DrawString($"FECHA: {DateTime.Now:dd/MM/yyyy HH:mm}", fCuerpo, Brushes.Black, margen, y); y += 15;
                        g.DrawString($"CAJERO: {r["Cajero"]}", fCuerpo, Brushes.Black, margen, y); y += 15;
                        g.DrawString("------------------------------------------", fCuerpo, Brushes.Black, margen, y); y += 15;

                        // Auditoría de correlativos
                        g.DrawString($"TICKET INICIAL: #{r["TicketInicial"]}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"TICKET FINAL:   #{r["TicketFinal"]}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"TOTAL VENTAS:   {r["CantidadVentas"]}", fCuerpo, Brushes.Black, margen, y); y += 20;

                        // Totales (Usamos decimal.Parse por seguridad si vienen de la DB)
                        decimal vBrutas = Convert.ToDecimal(r["TotalTickets"]) + Convert.ToDecimal(r["TotalFacturas"]);
                        g.DrawString($"VENTAS BRUTAS:      {vBrutas:C2}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"(-) DEVOLUCIONES:   {Convert.ToDecimal(r["MontoDevoluciones"]):C2}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"(-) RETIROS CAJA:   {Convert.ToDecimal(r["MontoRetiros"]):C2}", fCuerpo, Brushes.Black, margen, y); y += 15;

                        g.DrawString("------------------------------------------", fCuerpo, Brushes.Black, margen, y); y += 15;

                        g.DrawString($"TOTAL EN EFECTIVO: {Convert.ToDecimal(r["GranTotalNeto"]):C2}", fTitulo, Brushes.Black, margen, y); y += 35;

                        g.DrawString("F. _____________________", fCuerpo, Brushes.Black, margen, y); y += 15;
                        g.DrawString("      Firma Responsable", fCuerpo, Brushes.Black, margen, y);
                    }
                    else
                    {
                        g.DrawString("SIN VENTAS REGISTRADAS HOY", fTitulo, Brushes.Black, margen, y);
                    }
                }
                catch (Exception ex)
                {
                    g.DrawString("ERROR AL GENERAR DATOS: " + ex.Message, fCuerpo, Brushes.Red, margen, y);
                }
            };

            // ESTA ES LA MAGIA: En lugar de .Print(), usamos la Vista Previa
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.ShowDialog();
        }


        private void btnCorteX_Click(object sender, EventArgs e)
        {
            // 1. Primero validamos que un Admin autorice
            using (var validar = new frmValidarPermiso())
            {
                if (validar.ShowDialog() == DialogResult.OK)
                {
                    // ¡AQUÍ ESTÁ EL ERROR!
                    // Debemos usar el ID del cajero que inició sesión (ej. MCOREAS3)
                    // NO el ID del que acaba de poner la clave en el formulario de validar.

                    int idCajeroActual = UsuarioSesion.IdUsuario; // El que entró al sistema al inicio

                    ImprimirCorteX(idCajeroActual);

                    MessageBox.Show("Corte X generado para el cajero actual.", "CBG ERP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void ImprimirCorteZ(int idParaReporte)
        {
            // 1. Pregunta rápida de seguridad
            if (MessageBox.Show("¿CONFIRMAR CIERRE DE CAJA Z?\nNo podrá realizar más ventas hoy.", "CIERRE CBG", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.No) return;

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Font fTitulo = new Font("Arial", 10, FontStyle.Bold);
                Font fCuerpo = new Font("Arial", 8, FontStyle.Regular);
                int y = 20;
                int margen = 10;

                try
                {
                    CD_Reportes cd = new CD_Reportes();
                    // USAMOS EL NUEVO MÉTODO QUE HACE EL CIERRE EN SQL
                    DataTable dt = cd.GenerarCorteZ(UsuarioSesion.IdUsuario);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];
                        g.DrawString("COREAS BUSINESS GROUP (CBG)", fTitulo, Brushes.Black, margen, y); y += 15;
                        g.DrawString("*** REPORTE DE CIERRE Z ***", fTitulo, Brushes.Black, margen + 20, y); y += 20;
                        g.DrawString($"FECHA CIERRE: {DateTime.Now:dd/MM/yyyy HH:mm}", fCuerpo, Brushes.Black, margen, y); y += 15;
                        g.DrawString($"CAJERO: {r["Cajero"]}", fCuerpo, Brushes.Black, margen, y); y += 15;
                        g.DrawString("------------------------------------------", fCuerpo, Brushes.Black, margen, y); y += 15;

                        // El resto de los DrawString son iguales a tu Corte X...
                        g.DrawString($"TICKET INICIAL: #{r["TicketInicial"]}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"TICKET FINAL:   #{r["TicketFinal"]}", fCuerpo, Brushes.Black, margen, y); y += 12;
                        g.DrawString($"TOTAL EN EFECTIVO: {Convert.ToDecimal(r["GranTotalNeto"]):C2}", fTitulo, Brushes.Black, margen, y); y += 35;

                        g.DrawString("CIERRE DEFINITIVO REALIZADO", fCuerpo, Brushes.Black, margen, y);
                    }
                }
                catch (Exception ex) { g.DrawString("ERROR: " + ex.Message, fCuerpo, Brushes.Red, margen, y); }
            };

            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.ShowDialog();

            // AL CERRAR LA VISTA PREVIA, REINICIAMOS PARA BLOQUEAR TODO
            Application.Restart();
        }

        private void btnCorteZ_Click(object sender, EventArgs e)
        {

            // 1. Usamos tu misma lógica de validación de Admin
            using (var validar = new frmValidarPermiso())
            {
                if (validar.ShowDialog() == DialogResult.OK)
                {
                    // 2. Si el Admin autoriza, llamamos al método de impresión que ya armamos
                    // (Pasamos el ID del usuario actual para que SQL sepa de quién es el cierre)
                    ImprimirCorteZ(UsuarioSesion.IdUsuario);
                }
            }
        }
    }
    
}