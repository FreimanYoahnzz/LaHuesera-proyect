namespace LaHueseraEscritorio
{
    partial class ConsultaPeliculas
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
            this.lbCodigo = new System.Windows.Forms.Label();
            this.txCodigo = new System.Windows.Forms.TextBox();
            this.btBuscarCodigo = new System.Windows.Forms.Button();
            this.lbNombre = new System.Windows.Forms.Label();
            this.txNombre = new System.Windows.Forms.TextBox();
            this.btBuscarNombre = new System.Windows.Forms.Button();
            this.btVerTodas = new System.Windows.Forms.Button();
            this.dgvPeliculas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeliculas)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(20, 15);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(440, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Consulta de Películas (Por Código y por Nombre)";
            // 
            // lbCodigo
            // 
            this.lbCodigo.AutoSize = true;
            this.lbCodigo.Location = new System.Drawing.Point(20, 58);
            this.lbCodigo.Name = "lbCodigo";
            this.lbCodigo.Size = new System.Drawing.Size(115, 15);
            this.lbCodigo.TabIndex = 1;
            this.lbCodigo.Text = "Código de Película:";
            // 
            // txCodigo
            // 
            this.txCodigo.Location = new System.Drawing.Point(140, 55);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.Size = new System.Drawing.Size(110, 23);
            this.txCodigo.TabIndex = 2;
            // 
            // btBuscarCodigo
            // 
            this.btBuscarCodigo.BackColor = System.Drawing.Color.DarkRed;
            this.btBuscarCodigo.ForeColor = System.Drawing.Color.White;
            this.btBuscarCodigo.Location = new System.Drawing.Point(258, 53);
            this.btBuscarCodigo.Name = "btBuscarCodigo";
            this.btBuscarCodigo.Size = new System.Drawing.Size(130, 27);
            this.btBuscarCodigo.TabIndex = 3;
            this.btBuscarCodigo.Text = "Consultar Código";
            this.btBuscarCodigo.UseVisualStyleBackColor = false;
            this.btBuscarCodigo.Click += new System.EventHandler(this.btBuscarCodigo_Click);
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(405, 58);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(115, 15);
            this.lbNombre.TabIndex = 4;
            this.lbNombre.Text = "Nombre Película:";
            // 
            // txNombre
            // 
            this.txNombre.Location = new System.Drawing.Point(520, 55);
            this.txNombre.Name = "txNombre";
            this.txNombre.Size = new System.Drawing.Size(160, 23);
            this.txNombre.TabIndex = 5;
            // 
            // btBuscarNombre
            // 
            this.btBuscarNombre.BackColor = System.Drawing.Color.DarkRed;
            this.btBuscarNombre.ForeColor = System.Drawing.Color.White;
            this.btBuscarNombre.Location = new System.Drawing.Point(688, 53);
            this.btBuscarNombre.Name = "btBuscarNombre";
            this.btBuscarNombre.Size = new System.Drawing.Size(135, 27);
            this.btBuscarNombre.TabIndex = 6;
            this.btBuscarNombre.Text = "Consultar Nombre";
            this.btBuscarNombre.UseVisualStyleBackColor = false;
            this.btBuscarNombre.Click += new System.EventHandler(this.btBuscarNombre_Click);
            // 
            // btVerTodas
            // 
            this.btVerTodas.Location = new System.Drawing.Point(830, 53);
            this.btVerTodas.Name = "btVerTodas";
            this.btVerTodas.Size = new System.Drawing.Size(105, 27);
            this.btVerTodas.TabIndex = 7;
            this.btVerTodas.Text = "Mostrar Todas";
            this.btVerTodas.Click += new System.EventHandler(this.btVerTodas_Click);
            // 
            // dgvPeliculas
            // 
            this.dgvPeliculas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPeliculas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPeliculas.Location = new System.Drawing.Point(20, 95);
            this.dgvPeliculas.Name = "dgvPeliculas";
            this.dgvPeliculas.ReadOnly = true;
            this.dgvPeliculas.Size = new System.Drawing.Size(915, 360);
            this.dgvPeliculas.TabIndex = 8;
            // 
            // ConsultaPeliculas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(955, 475);
            this.Controls.Add(this.dgvPeliculas);
            this.Controls.Add(this.btVerTodas);
            this.Controls.Add(this.btBuscarNombre);
            this.Controls.Add(this.txNombre);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.btBuscarCodigo);
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.lbCodigo);
            this.Controls.Add(this.lbTitulo);
            this.Name = "ConsultaPeliculas";
            this.Text = "Consulta de Películas - Conexión Manual";
            this.Load += new System.EventHandler(this.ConsultaPeliculas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeliculas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbCodigo;
        private System.Windows.Forms.TextBox txCodigo;
        private System.Windows.Forms.Button btBuscarCodigo;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.TextBox txNombre;
        private System.Windows.Forms.Button btBuscarNombre;
        private System.Windows.Forms.Button btVerTodas;
        private System.Windows.Forms.DataGridView dgvPeliculas;
    }
}
