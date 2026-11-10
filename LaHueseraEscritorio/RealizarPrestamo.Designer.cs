namespace LaHueseraEscritorio
{
    partial class RealizarPrestamo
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
            this.lbPelicula = new System.Windows.Forms.Label();
            this.cbPelicula = new System.Windows.Forms.ComboBox();
            this.lbCliente = new System.Windows.Forms.Label();
            this.cbCliente = new System.Windows.Forms.ComboBox();
            this.lbObs = new System.Windows.Forms.Label();
            this.txObservaciones = new System.Windows.Forms.TextBox();
            this.btPrestar = new System.Windows.Forms.Button();
            this.lbSub = new System.Windows.Forms.Label();
            this.dgvDisponibles = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisponibles)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(25, 18);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(440, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Novedades: Realizar Préstamo de Película (1 Ejemplar)";
            // 
            // lbPelicula
            // 
            this.lbPelicula.AutoSize = true;
            this.lbPelicula.Location = new System.Drawing.Point(25, 65);
            this.lbPelicula.Name = "lbPelicula";
            this.lbPelicula.Size = new System.Drawing.Size(115, 15);
            this.lbPelicula.TabIndex = 1;
            this.lbPelicula.Text = "Película Disponible:";
            // 
            // cbPelicula
            // 
            this.cbPelicula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPelicula.FormattingEnabled = true;
            this.cbPelicula.Location = new System.Drawing.Point(165, 62);
            this.cbPelicula.Name = "cbPelicula";
            this.cbPelicula.Size = new System.Drawing.Size(340, 23);
            this.cbPelicula.TabIndex = 2;
            // 
            // lbCliente
            // 
            this.lbCliente.AutoSize = true;
            this.lbCliente.Location = new System.Drawing.Point(25, 102);
            this.lbCliente.Name = "lbCliente";
            this.lbCliente.Size = new System.Drawing.Size(50, 15);
            this.lbCliente.TabIndex = 3;
            this.lbCliente.Text = "Cliente:";
            // 
            // cbCliente
            // 
            this.cbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCliente.FormattingEnabled = true;
            this.cbCliente.Location = new System.Drawing.Point(165, 99);
            this.cbCliente.Name = "cbCliente";
            this.cbCliente.Size = new System.Drawing.Size(340, 23);
            this.cbCliente.TabIndex = 4;
            // 
            // lbObs
            // 
            this.lbObs.AutoSize = true;
            this.lbObs.Location = new System.Drawing.Point(25, 140);
            this.lbObs.Name = "lbObs";
            this.lbObs.Size = new System.Drawing.Size(90, 15);
            this.lbObs.TabIndex = 5;
            this.lbObs.Text = "Observaciones:";
            // 
            // txObservaciones
            // 
            this.txObservaciones.Location = new System.Drawing.Point(165, 137);
            this.txObservaciones.Name = "txObservaciones";
            this.txObservaciones.Size = new System.Drawing.Size(340, 23);
            this.txObservaciones.TabIndex = 6;
            // 
            // btPrestar
            // 
            this.btPrestar.BackColor = System.Drawing.Color.DarkRed;
            this.btPrestar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btPrestar.ForeColor = System.Drawing.Color.White;
            this.btPrestar.Location = new System.Drawing.Point(525, 62);
            this.btPrestar.Name = "btPrestar";
            this.btPrestar.Size = new System.Drawing.Size(195, 98);
            this.btPrestar.TabIndex = 7;
            this.btPrestar.Text = "REGISTRAR PRÉSTAMO";
            this.btPrestar.UseVisualStyleBackColor = false;
            this.btPrestar.Click += new System.EventHandler(this.btPrestar_Click);
            // 
            // lbSub
            // 
            this.lbSub.AutoSize = true;
            this.lbSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSub.Location = new System.Drawing.Point(25, 180);
            this.lbSub.Name = "lbSub";
            this.lbSub.Size = new System.Drawing.Size(270, 17);
            this.lbSub.TabIndex = 8;
            this.lbSub.Text = "Catálogo de Ejemplares Disponibles Hoy:";
            // 
            // dgvDisponibles
            // 
            this.dgvDisponibles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDisponibles.Location = new System.Drawing.Point(25, 205);
            this.dgvDisponibles.Name = "dgvDisponibles";
            this.dgvDisponibles.ReadOnly = true;
            this.dgvDisponibles.Size = new System.Drawing.Size(695, 215);
            this.dgvDisponibles.TabIndex = 9;
            // 
            // RealizarPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 440);
            this.Controls.Add(this.dgvDisponibles);
            this.Controls.Add(this.lbSub);
            this.Controls.Add(this.btPrestar);
            this.Controls.Add(this.txObservaciones);
            this.Controls.Add(this.lbObs);
            this.Controls.Add(this.cbCliente);
            this.Controls.Add(this.lbCliente);
            this.Controls.Add(this.cbPelicula);
            this.Controls.Add(this.lbPelicula);
            this.Controls.Add(this.lbTitulo);
            this.Name = "RealizarPrestamo";
            this.Text = "Novedades: Realizar un Préstamo";
            this.Load += new System.EventHandler(this.RealizarPrestamo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisponibles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbPelicula;
        private System.Windows.Forms.ComboBox cbPelicula;
        private System.Windows.Forms.Label lbCliente;
        private System.Windows.Forms.ComboBox cbCliente;
        private System.Windows.Forms.Label lbObs;
        private System.Windows.Forms.TextBox txObservaciones;
        private System.Windows.Forms.Button btPrestar;
        private System.Windows.Forms.Label lbSub;
        private System.Windows.Forms.DataGridView dgvDisponibles;
    }
}
