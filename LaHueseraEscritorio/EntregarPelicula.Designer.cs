namespace LaHueseraEscritorio
{
    partial class EntregarPelicula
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
            this.lbSeleccionar = new System.Windows.Forms.Label();
            this.cbPrestamoActivo = new System.Windows.Forms.ComboBox();
            this.btEntregar = new System.Windows.Forms.Button();
            this.dgvPrestados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestados)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(25, 18);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(430, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Novedades: Entrega / Devolución de la Película";
            // 
            // lbSeleccionar
            // 
            this.lbSeleccionar.AutoSize = true;
            this.lbSeleccionar.Location = new System.Drawing.Point(25, 65);
            this.lbSeleccionar.Name = "lbSeleccionar";
            this.lbSeleccionar.Size = new System.Drawing.Size(160, 15);
            this.lbSeleccionar.TabIndex = 1;
            this.lbSeleccionar.Text = "Película en Préstamo Activo:";
            // 
            // cbPrestamoActivo
            // 
            this.cbPrestamoActivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPrestamoActivo.FormattingEnabled = true;
            this.cbPrestamoActivo.Location = new System.Drawing.Point(195, 62);
            this.cbPrestamoActivo.Name = "cbPrestamoActivo";
            this.cbPrestamoActivo.Size = new System.Drawing.Size(340, 23);
            this.cbPrestamoActivo.TabIndex = 2;
            // 
            // btEntregar
            // 
            this.btEntregar.BackColor = System.Drawing.Color.SeaGreen;
            this.btEntregar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btEntregar.ForeColor = System.Drawing.Color.White;
            this.btEntregar.Location = new System.Drawing.Point(550, 58);
            this.btEntregar.Name = "btEntregar";
            this.btEntregar.Size = new System.Drawing.Size(170, 32);
            this.btEntregar.TabIndex = 3;
            this.btEntregar.Text = "Recibir Película";
            this.btEntregar.UseVisualStyleBackColor = false;
            this.btEntregar.Click += new System.EventHandler(this.btEntregar_Click);
            // 
            // dgvPrestados
            // 
            this.dgvPrestados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestados.Location = new System.Drawing.Point(25, 110);
            this.dgvPrestados.Name = "dgvPrestados";
            this.dgvPrestados.ReadOnly = true;
            this.dgvPrestados.Size = new System.Drawing.Size(695, 265);
            this.dgvPrestados.TabIndex = 4;
            // 
            // EntregarPelicula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 405);
            this.Controls.Add(this.dgvPrestados);
            this.Controls.Add(this.btEntregar);
            this.Controls.Add(this.cbPrestamoActivo);
            this.Controls.Add(this.lbSeleccionar);
            this.Controls.Add(this.lbTitulo);
            this.Name = "EntregarPelicula";
            this.Text = "Novedades: Entrega de Película";
            this.Load += new System.EventHandler(this.EntregarPelicula_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbSeleccionar;
        private System.Windows.Forms.ComboBox cbPrestamoActivo;
        private System.Windows.Forms.Button btEntregar;
        private System.Windows.Forms.DataGridView dgvPrestados;
    }
}
