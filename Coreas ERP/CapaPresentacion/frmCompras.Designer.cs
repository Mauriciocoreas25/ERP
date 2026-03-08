namespace Coreas_ERP.CapaPresentacion
{
    partial class frmCompras
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbProveedor = new ComboBox();
            txtNumeroFactura = new TextBox();
            dtpFecha = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnAgregarAlCarrito = new Button();
            txtCantidad = new TextBox();
            txtPrecioCosto = new TextBox();
            txtNombre = new TextBox();
            txtSku = new TextBox();
            dgvDetalleCompra = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Sku = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Costo = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            lblTotalCompra = new Label();
            btnCerrarCompra = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).BeginInit();
            SuspendLayout();
            // 
            // cmbProveedor
            // 
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(33, 22);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(357, 23);
            cmbProveedor.TabIndex = 0;
            // 
            // txtNumeroFactura
            // 
            txtNumeroFactura.Location = new Point(421, 22);
            txtNumeroFactura.Name = "txtNumeroFactura";
            txtNumeroFactura.PlaceholderText = "Ingresa el numero de  Factura ";
            txtNumeroFactura.Size = new Size(356, 23);
            txtNumeroFactura.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(421, 68);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 2;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 4);
            label1.Name = "label1";
            label1.Size = new Size(135, 15);
            label1.TabIndex = 3;
            label1.Text = "Seleccione el Proveedor ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 74);
            label2.Name = "label2";
            label2.Size = new Size(156, 15);
            label2.TabIndex = 4;
            label2.Text = "Selecione Fecha de Compra ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAgregarAlCarrito);
            groupBox1.Controls.Add(txtCantidad);
            groupBox1.Controls.Add(txtPrecioCosto);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(txtSku);
            groupBox1.Location = new Point(33, 128);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(721, 159);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agregar Producto";
            // 
            // btnAgregarAlCarrito
            // 
            btnAgregarAlCarrito.Location = new Point(90, 127);
            btnAgregarAlCarrito.Name = "btnAgregarAlCarrito";
            btnAgregarAlCarrito.Size = new Size(223, 23);
            btnAgregarAlCarrito.TabIndex = 4;
            btnAgregarAlCarrito.Text = "Agregar al Carrito ";
            btnAgregarAlCarrito.UseVisualStyleBackColor = true;
            btnAgregarAlCarrito.Click += btnAgregarAlCarrito_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(368, 81);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.PlaceholderText = "Cantidad  Comprada ";
            txtCantidad.Size = new Size(300, 23);
            txtCantidad.TabIndex = 3;
            // 
            // txtPrecioCosto
            // 
            txtPrecioCosto.Location = new Point(29, 81);
            txtPrecioCosto.Name = "txtPrecioCosto";
            txtPrecioCosto.PlaceholderText = "Precio de Costo ";
            txtPrecioCosto.Size = new Size(300, 23);
            txtPrecioCosto.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(368, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre ";
            txtNombre.Size = new Size(300, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtSku
            // 
            txtSku.Location = new Point(29, 32);
            txtSku.Name = "txtSku";
            txtSku.PlaceholderText = "Ingresa  el  UPC del  Producto";
            txtSku.Size = new Size(300, 23);
            txtSku.TabIndex = 0;
            txtSku.TextChanged += txtSku_TextChanged;
            txtSku.KeyPress += txtSku_KeyPress;
            // 
            // dgvDetalleCompra
            // 
            dgvDetalleCompra.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleCompra.Columns.AddRange(new DataGridViewColumn[] { ID, Sku, Producto, Cantidad, Costo, Subtotal });
            dgvDetalleCompra.Location = new Point(52, 308);
            dgvDetalleCompra.Name = "dgvDetalleCompra";
            dgvDetalleCompra.Size = new Size(548, 150);
            dgvDetalleCompra.TabIndex = 6;
            // 
            // ID
            // 
            ID.HeaderText = "";
            ID.Name = "ID";
            ID.Visible = false;
            // 
            // Sku
            // 
            Sku.HeaderText = "Codigo de  Barras";
            Sku.Name = "Sku";
            // 
            // Producto
            // 
            Producto.HeaderText = "Nombre del Poducto ";
            Producto.Name = "Producto";
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad Comprada";
            Cantidad.Name = "Cantidad";
            // 
            // Costo
            // 
            Costo.HeaderText = "Costo  unitario de Compra ";
            Costo.Name = "Costo";
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Cantidad *  Costo ";
            Subtotal.Name = "Subtotal";
            // 
            // lblTotalCompra
            // 
            lblTotalCompra.AutoSize = true;
            lblTotalCompra.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCompra.Location = new Point(625, 341);
            lblTotalCompra.Name = "lblTotalCompra";
            lblTotalCompra.Size = new Size(0, 32);
            lblTotalCompra.TabIndex = 7;
            // 
            // btnCerrarCompra
            // 
            btnCerrarCompra.Location = new Point(112, 488);
            btnCerrarCompra.Name = "btnCerrarCompra";
            btnCerrarCompra.Size = new Size(302, 23);
            btnCerrarCompra.TabIndex = 8;
            btnCerrarCompra.Text = "Cerrar  Compra ";
            btnCerrarCompra.UseVisualStyleBackColor = true;
            btnCerrarCompra.Click += btnCerrarCompra_Click;
            // 
            // frmCompras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 536);
            Controls.Add(btnCerrarCompra);
            Controls.Add(lblTotalCompra);
            Controls.Add(dgvDetalleCompra);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpFecha);
            Controls.Add(txtNumeroFactura);
            Controls.Add(cmbProveedor);
            Name = "frmCompras";
            Text = "frmCompras";
            Load += frmCompras_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProveedor;
        private TextBox txtNumeroFactura;
        private DateTimePicker dtpFecha;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private TextBox txtSku;
        private TextBox txtNombre;
        private TextBox txtPrecioCosto;
        private TextBox txtCantidad;
        private Button btnAgregarAlCarrito;
        private DataGridView dgvDetalleCompra;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Sku;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Costo;
        private DataGridViewTextBoxColumn Subtotal;
        private Label lblTotalCompra;
        private Button btnCerrarCompra;
    }
}