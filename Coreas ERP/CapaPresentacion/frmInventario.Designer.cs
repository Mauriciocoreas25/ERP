namespace Coreas_ERP.CapaPresentacion
{
    partial class frmInventario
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
            groupBox1 = new GroupBox();
            cmbCategoria = new ComboBox();
            txtNombre = new TextBox();
            label1 = new Label();
            txtCodigoBarras = new TextBox();
            groupBox2 = new GroupBox();
            txtPrecioCosto = new TextBox();
            txtPrecioVenta = new TextBox();
            groupBox3 = new GroupBox();
            txtStockActual = new TextBox();
            txtStockMinimo = new TextBox();
            groupBox4 = new GroupBox();
            btnSubirImagen = new Button();
            pbImagenProducto = new PictureBox();
            btnGuardarProducto = new Button();
            btnEliminarProducto = new Button();
            dgvProductos = new DataGridView();
            btnEditarProducto = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImagenProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbCategoria);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtCodigoBarras);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(340, 165);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Identificacion del Producto";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(12, 108);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(275, 23);
            cmbCategoria.TabIndex = 3;
            cmbCategoria.Text = "Selecciona la  Categoria ";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 70);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre del Producto";
            txtNombre.Size = new Size(275, 23);
            txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 14);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(12, 31);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.PlaceholderText = "SKU o Codigo de  barras";
            txtCodigoBarras.Size = new Size(275, 23);
            txtCodigoBarras.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtPrecioCosto);
            groupBox2.Controls.Add(txtPrecioVenta);
            groupBox2.Location = new Point(12, 205);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(340, 111);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Costos  y  Precio de Ventas";
            // 
            // txtPrecioCosto
            // 
            txtPrecioCosto.Location = new Point(12, 22);
            txtPrecioCosto.Name = "txtPrecioCosto";
            txtPrecioCosto.PlaceholderText = "Costo del Producto ";
            txtPrecioCosto.Size = new Size(275, 23);
            txtPrecioCosto.TabIndex = 1;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(12, 64);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.PlaceholderText = "Precio de ventas del Producto ";
            txtPrecioVenta.Size = new Size(275, 23);
            txtPrecioVenta.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtStockActual);
            groupBox3.Controls.Add(txtStockMinimo);
            groupBox3.Location = new Point(12, 361);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(340, 123);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Gestion de  Inventario";
            // 
            // txtStockActual
            // 
            txtStockActual.Location = new Point(12, 27);
            txtStockActual.Name = "txtStockActual";
            txtStockActual.PlaceholderText = "Stock Actual";
            txtStockActual.Size = new Size(275, 23);
            txtStockActual.TabIndex = 2;
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.Location = new Point(12, 76);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.PlaceholderText = "Stock Minimo";
            txtStockMinimo.Size = new Size(275, 23);
            txtStockMinimo.TabIndex = 1;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnSubirImagen);
            groupBox4.Controls.Add(pbImagenProducto);
            groupBox4.Location = new Point(377, 26);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(270, 207);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Imagen del  Producto";
            groupBox4.Enter += groupBox4_Enter;
            // 
            // btnSubirImagen
            // 
            btnSubirImagen.AutoSize = true;
            btnSubirImagen.Location = new Point(82, 176);
            btnSubirImagen.Name = "btnSubirImagen";
            btnSubirImagen.Size = new Size(96, 25);
            btnSubirImagen.TabIndex = 1;
            btnSubirImagen.Text = "Subir  Imagen  ";
            btnSubirImagen.UseVisualStyleBackColor = true;
            btnSubirImagen.Click += btnSubirImagen_Click;
            // 
            // pbImagenProducto
            // 
            pbImagenProducto.Location = new Point(39, 22);
            pbImagenProducto.Name = "pbImagenProducto";
            pbImagenProducto.Size = new Size(178, 148);
            pbImagenProducto.SizeMode = PictureBoxSizeMode.StretchImage;
            pbImagenProducto.TabIndex = 0;
            pbImagenProducto.TabStop = false;
            // 
            // btnGuardarProducto
            // 
            btnGuardarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardarProducto.AutoSize = true;
            btnGuardarProducto.Location = new Point(653, 58);
            btnGuardarProducto.Name = "btnGuardarProducto";
            btnGuardarProducto.Size = new Size(114, 47);
            btnGuardarProducto.TabIndex = 4;
            btnGuardarProducto.Text = "Guardar  Producto";
            btnGuardarProducto.UseVisualStyleBackColor = true;
            btnGuardarProducto.Click += btnGuardarProducto_Click;
            // 
            // btnEliminarProducto
            // 
            btnEliminarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminarProducto.AutoSize = true;
            btnEliminarProducto.Location = new Point(655, 118);
            btnEliminarProducto.Name = "btnEliminarProducto";
            btnEliminarProducto.Size = new Size(112, 43);
            btnEliminarProducto.TabIndex = 5;
            btnEliminarProducto.Text = "Eliminar Producto";
            btnEliminarProducto.UseVisualStyleBackColor = true;
            btnEliminarProducto.Click += btnEliminarProducto_Click_1;
            // 
            // dgvProductos
            // 
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(402, 264);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(386, 220);
            dgvProductos.TabIndex = 6;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            // 
            // btnEditarProducto
            // 
            btnEditarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditarProducto.AutoSize = true;
            btnEditarProducto.Location = new Point(655, 184);
            btnEditarProducto.Name = "btnEditarProducto";
            btnEditarProducto.Size = new Size(112, 43);
            btnEditarProducto.TabIndex = 7;
            btnEditarProducto.Text = "Editar Producto";
            btnEditarProducto.UseVisualStyleBackColor = true;
            btnEditarProducto.Click += btnEditarProducto_Click;
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 513);
            Controls.Add(btnEditarProducto);
            Controls.Add(dgvProductos);
            Controls.Add(btnEliminarProducto);
            Controls.Add(btnGuardarProducto);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmInventario";
            Load += frmInventario_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImagenProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private TextBox txtCodigoBarras;
        private TextBox txtNombre;
        private ComboBox cmbCategoria;
        private TextBox txtPrecioCosto;
        private TextBox txtPrecioVenta;
        private TextBox txtStockActual;
        private TextBox txtStockMinimo;
        private GroupBox groupBox4;
        private PictureBox pbImagenProducto;
        private Button btnSubirImagen;
        private Button btnGuardarProducto;
        private Button btnEliminarProducto;
        private DataGridView dgvProductos;
        private Button btnEditarProducto;
    }
}