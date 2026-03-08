namespace Coreas_ERP.CapaPresentacion
{
    partial class frmVentas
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
            btnTicket = new Button();
            btnCf = new Button();
            btnCcf = new Button();
            btnEnvio = new Button();
            btnCotizacion = new Button();
            dgvCarritoVentas = new DataGridView();
            Sku = new DataGridViewTextBoxColumn();
            IdProducto = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            LblTotal = new Label();
            LblTotal1 = new Label();
            btnRetiro = new Button();
            btnCorteX = new Button();
            btnCorteZ = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCarritoVentas).BeginInit();
            SuspendLayout();
            // 
            // btnTicket
            // 
            btnTicket.FlatAppearance.BorderColor = Color.Cyan;
            btnTicket.FlatStyle = FlatStyle.Flat;
            btnTicket.Location = new Point(12, 4);
            btnTicket.Name = "btnTicket";
            btnTicket.Size = new Size(75, 23);
            btnTicket.TabIndex = 0;
            btnTicket.Text = "Ticket F1";
            btnTicket.UseVisualStyleBackColor = true;
            btnTicket.Click += btnTicket_Click;
            // 
            // btnCf
            // 
            btnCf.FlatAppearance.BorderColor = Color.Cyan;
            btnCf.FlatStyle = FlatStyle.Flat;
            btnCf.Location = new Point(93, 4);
            btnCf.Name = "btnCf";
            btnCf.Size = new Size(75, 23);
            btnCf.TabIndex = 1;
            btnCf.Text = "Factura F2";
            btnCf.UseVisualStyleBackColor = true;
            btnCf.Click += btnCf_Click;
            // 
            // btnCcf
            // 
            btnCcf.FlatAppearance.BorderColor = Color.Cyan;
            btnCcf.FlatStyle = FlatStyle.Flat;
            btnCcf.Location = new Point(174, 4);
            btnCcf.Name = "btnCcf";
            btnCcf.Size = new Size(75, 23);
            btnCcf.TabIndex = 2;
            btnCcf.Text = "CCF F3";
            btnCcf.UseVisualStyleBackColor = true;
            btnCcf.Click += btnCcf_Click;
            // 
            // btnEnvio
            // 
            btnEnvio.FlatAppearance.BorderColor = Color.Cyan;
            btnEnvio.FlatStyle = FlatStyle.Flat;
            btnEnvio.Location = new Point(255, 4);
            btnEnvio.Name = "btnEnvio";
            btnEnvio.Size = new Size(75, 23);
            btnEnvio.TabIndex = 3;
            btnEnvio.Text = "Envio F4";
            btnEnvio.UseVisualStyleBackColor = true;
            btnEnvio.Click += btnEnvio_Click;
            // 
            // btnCotizacion
            // 
            btnCotizacion.FlatAppearance.BorderColor = Color.Cyan;
            btnCotizacion.FlatStyle = FlatStyle.Flat;
            btnCotizacion.Location = new Point(336, 4);
            btnCotizacion.Name = "btnCotizacion";
            btnCotizacion.Size = new Size(99, 23);
            btnCotizacion.TabIndex = 4;
            btnCotizacion.Text = "Cotizacion F5";
            btnCotizacion.UseVisualStyleBackColor = true;
            btnCotizacion.Click += btnCotizacion_Click;
            // 
            // dgvCarritoVentas
            // 
            dgvCarritoVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCarritoVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarritoVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarritoVentas.Columns.AddRange(new DataGridViewColumn[] { Sku, IdProducto, Nombre, Cantidad, Precio, Total });
            dgvCarritoVentas.Location = new Point(12, 52);
            dgvCarritoVentas.Name = "dgvCarritoVentas";
            dgvCarritoVentas.Size = new Size(827, 390);
            dgvCarritoVentas.TabIndex = 5;
            // 
            // Sku
            // 
            Sku.HeaderText = "Codigo de  Barras";
            Sku.Name = "Sku";
            // 
            // IdProducto
            // 
            IdProducto.HeaderText = "ID";
            IdProducto.Name = "IdProducto";
            IdProducto.Visible = false;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Descripcion del Producto";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio Unitario";
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // LblTotal
            // 
            LblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LblTotal.AutoSize = true;
            LblTotal.Font = new Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTotal.ForeColor = Color.FromArgb(0, 192, 0);
            LblTotal.Location = new Point(418, 456);
            LblTotal.Name = "LblTotal";
            LblTotal.Size = new Size(277, 29);
            LblTotal.TabIndex = 6;
            LblTotal.Text = "Total de  la venta    ";
            // 
            // LblTotal1
            // 
            LblTotal1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LblTotal1.AutoSize = true;
            LblTotal1.Font = new Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTotal1.ForeColor = Color.FromArgb(0, 192, 0);
            LblTotal1.Location = new Point(766, 456);
            LblTotal1.Name = "LblTotal1";
            LblTotal1.Size = new Size(73, 29);
            LblTotal1.TabIndex = 7;
            LblTotal1.Text = "0.00";
            // 
            // btnRetiro
            // 
            btnRetiro.AutoSize = true;
            btnRetiro.Cursor = Cursors.IBeam;
            btnRetiro.FlatAppearance.BorderColor = Color.Cyan;
            btnRetiro.FlatStyle = FlatStyle.Flat;
            btnRetiro.Location = new Point(453, 4);
            btnRetiro.Name = "btnRetiro";
            btnRetiro.Size = new Size(126, 27);
            btnRetiro.TabIndex = 8;
            btnRetiro.Text = "Retiro de Efectivo F6";
            btnRetiro.UseVisualStyleBackColor = true;
            btnRetiro.Click += btnRetiro_Click;
            // 
            // btnCorteX
            // 
            btnCorteX.AutoSize = true;
            btnCorteX.Cursor = Cursors.IBeam;
            btnCorteX.FlatAppearance.BorderColor = Color.Cyan;
            btnCorteX.FlatStyle = FlatStyle.Flat;
            btnCorteX.Location = new Point(585, 4);
            btnCorteX.Name = "btnCorteX";
            btnCorteX.Size = new Size(126, 27);
            btnCorteX.TabIndex = 9;
            btnCorteX.Text = "Corte X - F11";
            btnCorteX.UseVisualStyleBackColor = true;
            btnCorteX.Click += btnCorteX_Click;
            // 
            // btnCorteZ
            // 
            btnCorteZ.AutoSize = true;
            btnCorteZ.Cursor = Cursors.IBeam;
            btnCorteZ.FlatAppearance.BorderColor = Color.Cyan;
            btnCorteZ.FlatStyle = FlatStyle.Flat;
            btnCorteZ.Location = new Point(717, 4);
            btnCorteZ.Name = "btnCorteZ";
            btnCorteZ.Size = new Size(126, 27);
            btnCorteZ.TabIndex = 10;
            btnCorteZ.Text = "Corte X - F12";
            btnCorteZ.UseVisualStyleBackColor = true;
            btnCorteZ.Click += btnCorteZ_Click;
            // 
            // frmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 494);
            Controls.Add(btnCorteZ);
            Controls.Add(btnCorteX);
            Controls.Add(btnRetiro);
            Controls.Add(LblTotal1);
            Controls.Add(LblTotal);
            Controls.Add(dgvCarritoVentas);
            Controls.Add(btnCotizacion);
            Controls.Add(btnEnvio);
            Controls.Add(btnCcf);
            Controls.Add(btnCf);
            Controls.Add(btnTicket);
            KeyPreview = true;
            Name = "frmVentas";
            Text = "frmVentas";
            Load += frmVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCarritoVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTicket;
        private Button btnCf;
        private Button btnCcf;
        private Button btnEnvio;
        private Button btnCotizacion;
        private DataGridView dgvCarritoVentas;
        private Label LblTotal;
        private Label LblTotal1;
        private DataGridViewTextBoxColumn Sku;
        private DataGridViewTextBoxColumn IdProducto;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Total;
        private Button btnRetiro;
        private Button btnCorteX;
        private Button btnCorteZ;
    }
}