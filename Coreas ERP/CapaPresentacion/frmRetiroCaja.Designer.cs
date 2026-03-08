namespace Coreas_ERP.CapaPresentacion
{
    partial class frmRetiroCaja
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
            txtCantidad = new TextBox();
            txtMotivo = new TextBox();
            btnConfirmar = new Button();
            lblCantidad = new Label();
            lblMotivo = new Label();
            label3 = new Label();
            label4 = new Label();
            lblCajero = new Label();
            lblAdmin = new Label();
            SuspendLayout();
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(300, 50);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(208, 23);
            txtCantidad.TabIndex = 0;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(300, 113);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(208, 23);
            txtMotivo.TabIndex = 1;
            // 
            // btnConfirmar
            // 
            btnConfirmar.AutoSize = true;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Location = new Point(340, 295);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(174, 27);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar Retiro de  Efectivo ";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(154, 64);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad ";
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(154, 121);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(45, 15);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(154, 245);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 5;
            label3.Text = "Admin";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(154, 194);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 6;
            label4.Text = "Cajero ";
            // 
            // lblCajero
            // 
            lblCajero.AutoSize = true;
            lblCajero.Location = new Point(300, 204);
            lblCajero.Name = "lblCajero";
            lblCajero.Size = new Size(0, 15);
            lblCajero.TabIndex = 7;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Location = new Point(300, 256);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(0, 15);
            lblAdmin.TabIndex = 8;
            // 
            // frmRetiroCaja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAdmin);
            Controls.Add(lblCajero);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblMotivo);
            Controls.Add(lblCantidad);
            Controls.Add(btnConfirmar);
            Controls.Add(txtMotivo);
            Controls.Add(txtCantidad);
            Name = "frmRetiroCaja";
            Text = "frmRetiroCaja";
            Load += frmRetiroCaja_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCantidad;
        private TextBox txtMotivo;
        private Button btnConfirmar;
        private Label lblCantidad;
        private Label lblMotivo;
        private Label label3;
        private Label label4;
        private Label lblCajero;
        private Label lblAdmin;
    }
}