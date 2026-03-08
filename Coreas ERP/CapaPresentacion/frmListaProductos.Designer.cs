namespace Coreas_ERP.CapaPresentacion
{
    partial class frmListaProductos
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
            txtFiltro = new TextBox();
            dgvBusqueda = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBusqueda).BeginInit();
            SuspendLayout();
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(77, 27);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.PlaceholderText = "Ingresa el  nombre del  Articulo ";
            txtFiltro.Size = new Size(666, 23);
            txtFiltro.TabIndex = 0;
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            txtFiltro.KeyDown += txtFiltro_KeyDown;
            // 
            // dgvBusqueda
            // 
            dgvBusqueda.AllowUserToAddRows = false;
            dgvBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBusqueda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBusqueda.Location = new Point(38, 120);
            dgvBusqueda.MultiSelect = false;
            dgvBusqueda.Name = "dgvBusqueda";
            dgvBusqueda.ReadOnly = true;
            dgvBusqueda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBusqueda.Size = new Size(705, 318);
            dgvBusqueda.TabIndex = 1;
            dgvBusqueda.CellContentClick += dgvBusqueda_CellContentClick;
            dgvBusqueda.CellDoubleClick += dgvBusqueda_CellDoubleClick;
            dgvBusqueda.KeyDown += dgvBusqueda_KeyDown;
            // 
            // frmListaProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvBusqueda);
            Controls.Add(txtFiltro);
            KeyPreview = true;
            Name = "frmListaProductos";
            Text = "frmListaProductos";
            Load += frmListaProductos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBusqueda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFiltro;
        private DataGridView dgvBusqueda;
    }
}