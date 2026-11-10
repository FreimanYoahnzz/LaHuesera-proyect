namespace LaHueseraEscritorio
{
    partial class VistaForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.vistaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvVista = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.vistaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVista)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(229, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(621, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vista Película-Préstamo-Cliente (VW_PRESTAMOS_DETALLE)";
            // 
            // dgvVista
            // 
            this.dgvVista.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVista.ColumnHeadersHeight = 29;
            this.dgvVista.Location = new System.Drawing.Point(23, 75);
            this.dgvVista.Name = "dgvVista";
            this.dgvVista.ReadOnly = true;
            this.dgvVista.RowHeadersWidth = 51;
            this.dgvVista.Size = new System.Drawing.Size(1101, 363);
            this.dgvVista.TabIndex = 1;
            // 
            // VistaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 464);
            this.Controls.Add(this.dgvVista);
            this.Controls.Add(this.label1);
            this.Name = "VistaForm";
            this.Text = "Vista de Base de Datos (VW_PRESTAMOS_DETALLE)";
            this.Load += new System.EventHandler(this.VistaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vistaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVista)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource vistaBindingSource;
        private System.Windows.Forms.DataGridView dgvVista;
    }
}
