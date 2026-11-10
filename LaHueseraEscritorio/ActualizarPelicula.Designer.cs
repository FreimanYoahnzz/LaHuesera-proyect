namespace LaHueseraEscritorio
{
    partial class ActualizarPelicula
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
            this.btBuscar = new System.Windows.Forms.Button();
            this.lbNombre = new System.Windows.Forms.Label();
            this.txNombre = new System.Windows.Forms.TextBox();
            this.lbGenero = new System.Windows.Forms.Label();
            this.cbGenero = new System.Windows.Forms.ComboBox();
            this.lbDirector = new System.Windows.Forms.Label();
            this.txDirector = new System.Windows.Forms.TextBox();
            this.lbAnio = new System.Windows.Forms.Label();
            this.txAnio = new System.Windows.Forms.TextBox();
            this.lbPrecio = new System.Windows.Forms.Label();
            this.txPrecio = new System.Windows.Forms.TextBox();
            this.btActualizar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(85, 20);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(330, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Cambiar los Datos de una Película";
            // 
            // lbCodigo
            // 
            this.lbCodigo.AutoSize = true;
            this.lbCodigo.Location = new System.Drawing.Point(45, 68);
            this.lbCodigo.Name = "lbCodigo";
            this.lbCodigo.Size = new System.Drawing.Size(115, 15);
            this.lbCodigo.TabIndex = 1;
            this.lbCodigo.Text = "Código de Película:";
            // 
            // txCodigo
            // 
            this.txCodigo.Location = new System.Drawing.Point(185, 65);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.Size = new System.Drawing.Size(130, 23);
            this.txCodigo.TabIndex = 2;
            // 
            // btBuscar
            // 
            this.btBuscar.Location = new System.Drawing.Point(323, 64);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(105, 25);
            this.btBuscar.TabIndex = 3;
            this.btBuscar.Text = "Buscar Datos";
            this.btBuscar.Click += new System.EventHandler(this.btBuscar_Click);
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(45, 108);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(120, 15);
            this.lbNombre.TabIndex = 4;
            this.lbNombre.Text = "Nombre de Película:";
            // 
            // txNombre
            // 
            this.txNombre.Location = new System.Drawing.Point(185, 105);
            this.txNombre.Name = "txNombre";
            this.txNombre.Size = new System.Drawing.Size(243, 23);
            this.txNombre.TabIndex = 5;
            // 
            // lbGenero
            // 
            this.lbGenero.AutoSize = true;
            this.lbGenero.Location = new System.Drawing.Point(45, 146);
            this.lbGenero.Name = "lbGenero";
            this.lbGenero.Size = new System.Drawing.Size(55, 15);
            this.lbGenero.TabIndex = 6;
            this.lbGenero.Text = "Género:";
            // 
            // cbGenero
            // 
            this.cbGenero.FormattingEnabled = true;
            this.cbGenero.Items.AddRange(new object[] {
            "Terror / Suspenso",
            "Terror Psicológico",
            "Terror Gótico",
            "Ciencia Ficción / Terror",
            "Fantasía Oscura",
            "Acción",
            "Drama"});
            this.cbGenero.Location = new System.Drawing.Point(185, 143);
            this.cbGenero.Name = "cbGenero";
            this.cbGenero.Size = new System.Drawing.Size(243, 23);
            this.cbGenero.TabIndex = 7;
            // 
            // lbDirector
            // 
            this.lbDirector.AutoSize = true;
            this.lbDirector.Location = new System.Drawing.Point(45, 184);
            this.lbDirector.Name = "lbDirector";
            this.lbDirector.Size = new System.Drawing.Size(55, 15);
            this.lbDirector.TabIndex = 8;
            this.lbDirector.Text = "Director:";
            // 
            // txDirector
            // 
            this.txDirector.Location = new System.Drawing.Point(185, 181);
            this.txDirector.Name = "txDirector";
            this.txDirector.Size = new System.Drawing.Size(243, 23);
            this.txDirector.TabIndex = 9;
            // 
            // lbAnio
            // 
            this.lbAnio.AutoSize = true;
            this.lbAnio.Location = new System.Drawing.Point(45, 222);
            this.lbAnio.Name = "lbAnio";
            this.lbAnio.Size = new System.Drawing.Size(95, 15);
            this.lbAnio.TabIndex = 10;
            this.lbAnio.Text = "Año de Estreno:";
            // 
            // txAnio
            // 
            this.txAnio.Location = new System.Drawing.Point(185, 219);
            this.txAnio.Name = "txAnio";
            this.txAnio.Size = new System.Drawing.Size(243, 23);
            this.txAnio.TabIndex = 11;
            // 
            // lbPrecio
            // 
            this.lbPrecio.AutoSize = true;
            this.lbPrecio.Location = new System.Drawing.Point(45, 260);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(115, 15);
            this.lbPrecio.TabIndex = 12;
            this.lbPrecio.Text = "Precio Alquiler ($):";
            // 
            // txPrecio
            // 
            this.txPrecio.Location = new System.Drawing.Point(185, 257);
            this.txPrecio.Name = "txPrecio";
            this.txPrecio.Size = new System.Drawing.Size(243, 23);
            this.txPrecio.TabIndex = 13;
            // 
            // btActualizar
            // 
            this.btActualizar.BackColor = System.Drawing.Color.DarkRed;
            this.btActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btActualizar.ForeColor = System.Drawing.Color.White;
            this.btActualizar.Location = new System.Drawing.Point(185, 300);
            this.btActualizar.Name = "btActualizar";
            this.btActualizar.Size = new System.Drawing.Size(243, 36);
            this.btActualizar.TabIndex = 14;
            this.btActualizar.Text = "Actualizar Datos Película";
            this.btActualizar.UseVisualStyleBackColor = false;
            this.btActualizar.Click += new System.EventHandler(this.btActualizar_Click);
            // 
            // ActualizarPelicula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 365);
            this.Controls.Add(this.btActualizar);
            this.Controls.Add(this.txPrecio);
            this.Controls.Add(this.lbPrecio);
            this.Controls.Add(this.txAnio);
            this.Controls.Add(this.lbAnio);
            this.Controls.Add(this.txDirector);
            this.Controls.Add(this.lbDirector);
            this.Controls.Add(this.cbGenero);
            this.Controls.Add(this.lbGenero);
            this.Controls.Add(this.txNombre);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.btBuscar);
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.lbCodigo);
            this.Controls.Add(this.lbTitulo);
            this.Name = "ActualizarPelicula";
            this.Text = "Actualización: Cambiar Datos de Película";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbCodigo;
        private System.Windows.Forms.TextBox txCodigo;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.TextBox txNombre;
        private System.Windows.Forms.Label lbGenero;
        private System.Windows.Forms.ComboBox cbGenero;
        private System.Windows.Forms.Label lbDirector;
        private System.Windows.Forms.TextBox txDirector;
        private System.Windows.Forms.Label lbAnio;
        private System.Windows.Forms.TextBox txAnio;
        private System.Windows.Forms.Label lbPrecio;
        private System.Windows.Forms.TextBox txPrecio;
        private System.Windows.Forms.Button btActualizar;
    }
}
