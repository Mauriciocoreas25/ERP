namespace Coreas_ERP.CapaPresentacion
{
    partial class frmFinalizarVenta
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
            label1 = new Label();
            lblTotalAPagar = new Label();
            txtCantidad = new TextBox();
            lblCambio = new Label();
            label4 = new Label();
            lblNombreCliente = new Label();
            label2 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnRegistro = new Button();
            btnAtras = new Button();
            btnFinalizar = new Button();
            txtDuiCliente = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 151);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombe del cliente  ";
            // 
            // lblTotalAPagar
            // 
            lblTotalAPagar.AutoSize = true;
            lblTotalAPagar.Location = new Point(149, 48);
            lblTotalAPagar.Name = "lblTotalAPagar";
            lblTotalAPagar.Size = new Size(91, 15);
            lblTotalAPagar.TabIndex = 2;
            lblTotalAPagar.Text = "Total a Cancelar";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(263, 205);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 3;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            // 
            // lblCambio
            // 
            lblCambio.AutoSize = true;
            lblCambio.Location = new Point(263, 282);
            lblCambio.Name = "lblCambio";
            lblCambio.Size = new Size(28, 15);
            lblCambio.TabIndex = 4;
            lblCambio.Text = "0.00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(147, 99);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 5;
            label4.Text = "Dui del  Cliente  ";
            // 
            // lblNombreCliente
            // 
            lblNombreCliente.AutoSize = true;
            lblNombreCliente.Location = new Point(268, 151);
            lblNombreCliente.Name = "lblNombreCliente";
            lblNombreCliente.Size = new Size(0, 15);
            lblNombreCliente.TabIndex = 6;
            lblNombreCliente.Click += lblNombreCliente_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(263, 48);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 7;
            label2.Text = "0.00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(147, 213);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 9;
            label6.Text = "Cantidad $";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(147, 282);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 10;
            label7.Text = "Cambio";
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(641, 358);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(95, 42);
            btnRegistro.TabIndex = 11;
            btnRegistro.Text = "F3 - Registro de  Clientes";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // btnAtras
            // 
            btnAtras.Location = new Point(79, 368);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(75, 23);
            btnAtras.TabIndex = 12;
            btnAtras.Text = "Esc - Atras ";
            btnAtras.UseVisualStyleBackColor = true;
            btnAtras.Click += btnAtras_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.Location = new Point(315, 368);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(95, 23);
            btnFinalizar.TabIndex = 13;
            btnFinalizar.Text = "F1 - Finalizar ";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // txtDuiCliente
            // 
            txtDuiCliente.Location = new Point(268, 91);
            txtDuiCliente.Mask = "00000000-0";
            txtDuiCliente.Name = "txtDuiCliente";
            txtDuiCliente.Size = new Size(100, 23);
            txtDuiCliente.TabIndex = 14;
            txtDuiCliente.TextChanged += txtDuiCliente_TextChanged;
            // 
            // frmFinalizarVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDuiCliente);
            Controls.Add(btnFinalizar);
            Controls.Add(btnAtras);
            Controls.Add(btnRegistro);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(lblNombreCliente);
            Controls.Add(label4);
            Controls.Add(lblCambio);
            Controls.Add(txtCantidad);
            Controls.Add(lblTotalAPagar);
            Controls.Add(label1);
            KeyPreview = true;
            Name = "frmFinalizarVenta";
            Text = "frmFinalizarVenta";
            Load += frmFinalizarVenta_Load;
            KeyDown += frmFinalizarVenta_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label lblTotalAPagar;
        private Label label4;
        private Label label2;
        private Label label6;
        private Label label7;
        private Button btnRegistro;
        private Button btnAtras;
        private Button btnFinalizar;
        private MaskedTextBox txtDuiCliente;
        public TextBox txtCantidad;
        public Label lblCambio;
        public Label lblNombreCliente;
    }
}