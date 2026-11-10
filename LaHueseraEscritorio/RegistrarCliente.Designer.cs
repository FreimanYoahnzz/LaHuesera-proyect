namespace LaHueseraEscritorio
{
    partial class RegistrarCliente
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
            this.lbTitulo = new System.Windows.Forms.Label();
            this.lbDoc = new System.Windows.Forms.Label();
            this.txDocumento = new System.Windows.Forms.TextBox();
            this.lbNom = new System.Windows.Forms.Label();
            this.txNombre = new System.Windows.Forms.TextBox();
            this.lbApe = new System.Windows.Forms.Label();
            this.txApellidos = new System.Windows.Forms.TextBox();
            this.lbTel = new System.Windows.Forms.Label();
            this.txTelefono = new System.Windows.Forms.TextBox();
            this.lbDir = new System.Windows.Forms.Label();
            this.txDireccion = new System.Windows.Forms.TextBox();
            this.btGuardarCliente = new System.Windows.Forms.Button();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(25, 15);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(350, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Gestión de Clientes - Video Tienda";
            // 
            // lbDoc
            // 
            this.lbDoc.AutoSize = true;
            this.lbDoc.Location = new System.Drawing.Point(25, 58);
            this.lbDoc.Name = "lbDoc";
            this.lbDoc.Size = new System.Drawing.Size(110, 15);
            this.lbDoc.TabIndex = 1;
            this.lbDoc.Text = "Documento / DNI:";
            // 
            // txDocumento
            // 
            this.txDocumento.Location = new System.Drawing.Point(145, 55);
            this.txDocumento.Name = "txDocumento";
            this.txDocumento.Size = new System.Drawing.Size(160, 23);
            this.txDocumento.TabIndex = 2;
            // 
            // lbNom
            // 
            this.lbNom.AutoSize = true;
            this.lbNom.Location = new System.Drawing.Point(325, 58);
            this.lbNom.Name = "lbNom";
            this.lbNom.Size = new System.Drawing.Size(55, 15);
            this.lbNom.TabIndex = 3;
            this.lbNom.Text = "Nombre:";
            // 
            // txNombre
            // 
            this.txNombre.Location = new System.Drawing.Point(390, 55);
            this.txNombre.Name = "txNombre";
            this.txNombre.Size = new System.Drawing.Size(160, 23);
            this.txNombre.TabIndex = 4;
            // 
            // lbApe
            // 
            this.lbApe.AutoSize = true;
            this.lbApe.Location = new System.Drawing.Point(25, 95);
            this.lbApe.Name = "lbApe";
            this.lbApe.Size = new System.Drawing.Size(60, 15);
            this.lbApe.TabIndex = 5;
            this.lbApe.Text = "Apellidos:";
            // 
            // txApellidos
            // 
            this.txApellidos.Location = new System.Drawing.Point(145, 92);
            this.txApellidos.Name = "txApellidos";
            this.txApellidos.Size = new System.Drawing.Size(160, 23);
            this.txApellidos.TabIndex = 6;
            // 
            // lbTel
            // 
            this.lbTel.AutoSize = true;
            this.lbTel.Location = new System.Drawing.Point(325, 95);
            this.lbTel.Name = "lbTel";
            this.lbTel.Size = new System.Drawing.Size(55, 15);
            this.lbTel.TabIndex = 7;
            this.lbTel.Text = "Teléfono:";
            // 
            // txTelefono
            // 
            this.txTelefono.Location = new System.Drawing.Point(390, 92);
            this.txTelefono.Name = "txTelefono";
            this.txTelefono.Size = new System.Drawing.Size(160, 23);
            this.txTelefono.TabIndex = 8;
            // 
            // lbDir
            // 
            this.lbDir.AutoSize = true;
            this.lbDir.Location = new System.Drawing.Point(25, 132);
            this.lbDir.Name = "lbDir";
            this.lbDir.Size = new System.Drawing.Size(60, 15);
            this.lbDir.TabIndex = 9;
            this.lbDir.Text = "Dirección:";
            // 
            // txDireccion
            // 
            this.txDireccion.Location = new System.Drawing.Point(145, 129);
            this.txDireccion.Name = "txDireccion";
            this.txDireccion.Size = new System.Drawing.Size(405, 23);
            this.txDireccion.TabIndex = 10;
            // 
            // btGuardarCliente
            // 
            this.btGuardarCliente.BackColor = System.Drawing.Color.DarkRed;
            this.btGuardarCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btGuardarCliente.ForeColor = System.Drawing.Color.White;
            this.btGuardarCliente.Location = new System.Drawing.Point(570, 55);
            this.btGuardarCliente.Name = "btGuardarCliente";
            this.btGuardarCliente.Size = new System.Drawing.Size(150, 97);
            this.btGuardarCliente.TabIndex = 11;
            this.btGuardarCliente.Text = "Registrar Cliente";
            this.btGuardarCliente.UseVisualStyleBackColor = false;
            this.btGuardarCliente.Click += new System.EventHandler(this.btGuardarCliente_Click);
            // 
            // dgvClientes
            // 
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.Location = new System.Drawing.Point(25, 170);
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.Size = new System.Drawing.Size(695, 230);
            this.dgvClientes.TabIndex = 12;
            // 
            // RegistrarCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 425);
            this.Controls.Add(this.dgvClientes);
            this.Controls.Add(this.btGuardarCliente);
            this.Controls.Add(this.txDireccion);
            this.Controls.Add(this.lbDir);
            this.Controls.Add(this.txTelefono);
            this.Controls.Add(this.lbTel);
            this.Controls.Add(this.txApellidos);
            this.Controls.Add(this.lbApe);
            this.Controls.Add(this.txNombre);
            this.Controls.Add(this.lbNom);
            this.Controls.Add(this.txDocumento);
            this.Controls.Add(this.lbDoc);
            this.Controls.Add(this.lbTitulo);
            this.Name = "RegistrarCliente";
            this.Text = "Gestión de Clientes";
            this.Load += new System.EventHandler(this.RegistrarCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbDoc;
        private System.Windows.Forms.TextBox txDocumento;
        private System.Windows.Forms.Label lbNom;
        private System.Windows.Forms.TextBox txNombre;
        private System.Windows.Forms.Label lbApe;
        private System.Windows.Forms.TextBox txApellidos;
        private System.Windows.Forms.Label lbTel;
        private System.Windows.Forms.TextBox txTelefono;
        private System.Windows.Forms.Label lbDir;
        private System.Windows.Forms.TextBox txDireccion;
        private System.Windows.Forms.Button btGuardarCliente;
        private System.Windows.Forms.DataGridView dgvClientes;
    }
}
