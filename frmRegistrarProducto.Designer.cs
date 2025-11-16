namespace InventarioApp
{
    partial class frmRegistrarProducto
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.TextBox txtStockMinimo;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvRegistro;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNombre = new System.Windows.Forms.TextBox();
            txtCodigo = new System.Windows.Forms.TextBox();
            txtCategoria = new System.Windows.Forms.TextBox();
            txtPrecioUnitario = new System.Windows.Forms.TextBox();
            txtCantidad = new System.Windows.Forms.TextBox();
            txtStockMinimo = new System.Windows.Forms.TextBox();
            btnAgregar = new System.Windows.Forms.Button();
            dgvRegistro = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRegistro).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(14, 16);
            txtNombre.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(228, 27);
            txtNombre.TabIndex = 7;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new System.Drawing.Point(14, 55);
            txtCodigo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new System.Drawing.Size(228, 27);
            txtCodigo.TabIndex = 6;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new System.Drawing.Point(14, 93);
            txtCategoria.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new System.Drawing.Size(228, 27);
            txtCategoria.TabIndex = 5;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new System.Drawing.Point(14, 132);
            txtPrecioUnitario.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new System.Drawing.Size(114, 27);
            txtPrecioUnitario.TabIndex = 4;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new System.Drawing.Point(135, 132);
            txtCantidad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new System.Drawing.Size(107, 27);
            txtCantidad.TabIndex = 3;
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.Location = new System.Drawing.Point(14, 171);
            txtStockMinimo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.Size = new System.Drawing.Size(114, 27);
            txtStockMinimo.TabIndex = 2;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new System.Drawing.Point(14, 209);
            btnAgregar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new System.Drawing.Size(86, 40);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvRegistro
            // 
            dgvRegistro.AllowUserToAddRows = false;
            dgvRegistro.AllowUserToDeleteRows = false;
            dgvRegistro.ColumnHeadersHeight = 29;
            dgvRegistro.Location = new System.Drawing.Point(263, 16);
            dgvRegistro.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dgvRegistro.Name = "dgvRegistro";
            dgvRegistro.ReadOnly = true;
            dgvRegistro.RowHeadersWidth = 51;
            dgvRegistro.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvRegistro.Size = new System.Drawing.Size(868, 533);
            dgvRegistro.TabIndex = 0;
            dgvRegistro.CellDoubleClick += dgvRegistro_CellDoubleClick;
            // 
            // frmRegistrarProducto
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1143, 575);
            Controls.Add(dgvRegistro);
            Controls.Add(btnAgregar);
            Controls.Add(txtStockMinimo);
            Controls.Add(txtCantidad);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(txtCategoria);
            Controls.Add(txtCodigo);
            Controls.Add(txtNombre);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "frmRegistrarProducto";
            Text = "Registro de Productos";
            Load += frmRegistrarProducto_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRegistro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
