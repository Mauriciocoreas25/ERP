namespace Coreas_ERP.CapaPresentacion
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblBienvenida = new Label();
            btnPos = new Button();
            btnCompras = new Button();
            label1 = new Label();
            btnMenuVentas = new Button();
            btnMenuProductos = new Button();
            btnMenuClientes = new Button();
            btnSalir = new Button();
            panelContenedor = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Controls.Add(btnMenuVentas);
            panel1.Controls.Add(lblBienvenida);
            panel1.Controls.Add(btnPos);
            panel1.Controls.Add(btnCompras);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnMenuProductos);
            panel1.Controls.Add(btnMenuClientes);
            panel1.Controls.Add(btnSalir);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 450);
            panel1.TabIndex = 0;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Location = new Point(12, 435);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(78, 15);
            lblBienvenida.TabIndex = 7;
            lblBienvenida.Text = "Bienbenido/a";
            // 
            // btnPos
            // 
            btnPos.FlatStyle = FlatStyle.Flat;
            btnPos.ForeColor = Color.White;
            btnPos.Location = new Point(12, 284);
            btnPos.Name = "btnPos";
            btnPos.Size = new Size(196, 40);
            btnPos.TabIndex = 6;
            btnPos.Text = "POS - Punto de  Ventas";
            btnPos.UseVisualStyleBackColor = true;
            btnPos.Click += btnPos_Click;
            // 
            // btnCompras
            // 
            btnCompras.FlatStyle = FlatStyle.Flat;
            btnCompras.ForeColor = Color.White;
            btnCompras.Location = new Point(12, 222);
            btnCompras.Name = "btnCompras";
            btnCompras.Size = new Size(196, 40);
            btnCompras.TabIndex = 5;
            btnCompras.Text = "Compras ";
            btnCompras.UseVisualStyleBackColor = true;
            btnCompras.Click += btnCompras_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(45, 30);
            label1.Name = "label1";
            label1.Size = new Size(104, 21);
            label1.TabIndex = 0;
            label1.Text = "COREAS ERP";
            // 
            // btnMenuVentas
            // 
            btnMenuVentas.Location = new Point(12, 4);
            btnMenuVentas.Name = "btnMenuVentas";
            btnMenuVentas.Size = new Size(75, 23);
            btnMenuVentas.TabIndex = 1;
        
            // btnMenuProductos
            // 
            btnMenuProductos.FlatStyle = FlatStyle.Flat;
            btnMenuProductos.ForeColor = Color.White;
            btnMenuProductos.Location = new Point(12, 160);
            btnMenuProductos.Name = "btnMenuProductos";
            btnMenuProductos.Size = new Size(196, 40);
            btnMenuProductos.TabIndex = 2;
            btnMenuProductos.Text = "Inventario Productos";
            btnMenuProductos.UseVisualStyleBackColor = true;
            btnMenuProductos.Click += btnMenuProductos_Click;
            // 
            // btnMenuClientes
            // 
            btnMenuClientes.FlatStyle = FlatStyle.Flat;
            btnMenuClientes.ForeColor = Color.White;
            btnMenuClientes.Location = new Point(12, 100);
            btnMenuClientes.Name = "btnMenuClientes";
            btnMenuClientes.Size = new Size(196, 40);
            btnMenuClientes.TabIndex = 3;
            btnMenuClientes.Text = "Administración Clientes";
            btnMenuClientes.UseVisualStyleBackColor = true;
            btnMenuClientes.Click += btnMenuClientes_Click;
            // 
            // btnSalir
            // 
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.IndianRed;
            btnSalir.Location = new Point(12, 380);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(196, 40);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Cerrar Sistema";
            // 
            // panelContenedor
            // 
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(220, 0);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(580, 450);
            panelContenedor.TabIndex = 1;
            panelContenedor.Paint += panelContenedor_Paint;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelContenedor);
            Controls.Add(panel1);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel de Control - Coreas Business Group";
            Load += FrmPrincipal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnMenuClientes;
        private Button btnMenuVentas;
        private Button btnMenuProductos;
        private Button btnSalir;
        private Label label1;
        private Panel panelContenedor;
        private Button btnCompras;
        private Button btnPos;
        private Label lblBienvenida;
    }
}