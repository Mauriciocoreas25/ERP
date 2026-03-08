namespace Coreas_ERP.CapaPresentacion
{
    partial class FormClientes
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
            GboxDatosPersonales = new GroupBox();
            txtDireccion = new TextBox();
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtGiro = new TextBox();
            txtNrc = new TextBox();
            txtDui = new TextBox();
            cbxEsContribuyente = new CheckBox();
            btnGuardar = new Button();
            dvgListaClientes = new DataGridView();
            label2 = new Label();
            GboxDatosPersonales.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgListaClientes).BeginInit();
            SuspendLayout();
            // 
            // GboxDatosPersonales
            // 
            GboxDatosPersonales.Controls.Add(txtDireccion);
            GboxDatosPersonales.Controls.Add(txtEmail);
            GboxDatosPersonales.Controls.Add(txtTelefono);
            GboxDatosPersonales.Controls.Add(txtNombre);
            GboxDatosPersonales.Location = new Point(12, 45);
            GboxDatosPersonales.Name = "GboxDatosPersonales";
            GboxDatosPersonales.Size = new Size(361, 211);
            GboxDatosPersonales.TabIndex = 0;
            GboxDatosPersonales.TabStop = false;
            GboxDatosPersonales.Text = "Datos Personales";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(6, 148);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.PlaceholderText = "Dirección del Cliente";
            txtDireccion.Size = new Size(257, 23);
            txtDireccion.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(6, 106);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Correo Electrónico";
            txtEmail.Size = new Size(257, 23);
            txtEmail.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(6, 66);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Teléfono";
            txtTelefono.Size = new Size(257, 23);
            txtTelefono.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(6, 22);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre del Cliente";
            txtNombre.Size = new Size(257, 23);
            txtNombre.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(234, 14);
            label1.Name = "label1";
            label1.Size = new Size(154, 15);
            label1.TabIndex = 3;
            label1.Text = "Registro de Clientes Nuevos";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(txtGiro);
            groupBox1.Controls.Add(txtNrc);
            groupBox1.Controls.Add(txtDui);
            groupBox1.Controls.Add(cbxEsContribuyente);
            groupBox1.Location = new Point(398, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(390, 211);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Fiscales";
            // 
            // txtGiro
            // 
            txtGiro.Location = new Point(30, 148);
            txtGiro.Name = "txtGiro";
            txtGiro.PlaceholderText = "Giro";
            txtGiro.Size = new Size(234, 23);
            txtGiro.TabIndex = 0;
            txtGiro.Visible = false;
            // 
            // txtNrc
            // 
            txtNrc.Location = new Point(30, 106);
            txtNrc.Name = "txtNrc";
            txtNrc.PlaceholderText = "NRC";
            txtNrc.Size = new Size(234, 23);
            txtNrc.TabIndex = 1;
            txtNrc.Visible = false;
            // 
            // txtDui
            // 
            txtDui.Location = new Point(30, 66);
            txtDui.Name = "txtDui";
            txtDui.PlaceholderText = "DUI/NIT";
            txtDui.Size = new Size(234, 23);
            txtDui.TabIndex = 2;
            // 
            // cbxEsContribuyente
            // 
            cbxEsContribuyente.AutoSize = true;
            cbxEsContribuyente.Location = new Point(19, 26);
            cbxEsContribuyente.Name = "cbxEsContribuyente";
            cbxEsContribuyente.Size = new Size(126, 19);
            cbxEsContribuyente.TabIndex = 3;
            cbxEsContribuyente.Text = "¿Es Contribuyente?";
            cbxEsContribuyente.CheckedChanged += cbxEsContribuyente_CheckedChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(0, 192, 0);
            btnGuardar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnGuardar.Location = new Point(222, 283);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(308, 35);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar Cliente Nuevo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dvgListaClientes
            // 
            dvgListaClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgListaClientes.BackgroundColor = Color.FromArgb(255, 192, 192);
            dvgListaClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgListaClientes.Location = new Point(41, 365);
            dvgListaClientes.Name = "dvgListaClientes";
            dvgListaClientes.Size = new Size(595, 135);
            dvgListaClientes.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(76, 336);
            label2.Name = "label2";
            label2.Size = new Size(213, 20);
            label2.TabIndex = 4;
            label2.Text = "Lista de Clientes Registrados ";
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 512);
            Controls.Add(label2);
            Controls.Add(dvgListaClientes);
            Controls.Add(btnGuardar);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(GboxDatosPersonales);
            Name = "FormClientes";
            Text = "Gestión de Clientes - Coreas ERP";
            Load += FormClientes_Load;
            GboxDatosPersonales.ResumeLayout(false);
            GboxDatosPersonales.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgListaClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GboxDatosPersonales;
        private TextBox txtNombre;
        private Label label1;
        private TextBox txtDireccion;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private GroupBox groupBox1;
        private TextBox txtGiro;
        private TextBox txtNrc;
        private TextBox txtDui;
        private CheckBox cbxEsContribuyente;
        private Button btnGuardar;
        private DataGridView dvgListaClientes;
        private Label label2;
    }
}