namespace LaHueseraEscritorio
{
    partial class IngresarPelicula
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
            this.btIngresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(85, 20);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(340, 25);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Ingresar Nueva Película (1 Ejemplar)";
            // 
            // lbCodigo
            // 
            this.lbCodigo.AutoSize = true;
            this.lbCodigo.Location = new System.Drawing.Point(50, 70);
            this.lbCodigo.Name = "lbCodigo";
            this.lbCodigo.Size = new System.Drawing.Size(115, 15);
            this.lbCodigo.TabIndex = 1;
            this.lbCodigo.Text = "Código de Película:";
            // 
            // txCodigo
            // 
            this.txCodigo.Location = new System.Drawing.Point(190, 67);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.Size = new System.Drawing.Size(230, 23);
            this.txCodigo.TabIndex = 2;
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(50, 108);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(120, 15);
            this.lbNombre.TabIndex = 3;
            this.lbNombre.Text = "Nombre de Película:";
            // 
            // txNombre
            // 
            this.txNombre.Location = new System.Drawing.Point(190, 105);
            this.txNombre.Name = "txNombre";
            this.txNombre.Size = new System.Drawing.Size(230, 23);
            this.txNombre.TabIndex = 4;
            // 
            // lbGenero
            // 
            this.lbGenero.AutoSize = true;
            this.lbGenero.Location = new System.Drawing.Point(50, 146);
            this.lbGenero.Name = "lbGenero";
            this.lbGenero.Size = new System.Drawing.Size(55, 15);
            this.lbGenero.TabIndex = 5;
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
            this.cbGenero.Location = new System.Drawing.Point(190, 143);
            this.cbGenero.Name = "cbGenero";
            this.cbGenero.Size = new System.Drawing.Size(230, 23);
            this.cbGenero.TabIndex = 6;
            this.cbGenero.Text = "Terror / Suspenso";
            // 
            // lbDirector
            // 
            this.lbDirector.AutoSize = true;
            this.lbDirector.Location = new System.Drawing.Point(50, 184);
            this.lbDirector.Name = "lbDirector";
            this.lbDirector.Size = new System.Drawing.Size(55, 15);
            this.lbDirector.TabIndex = 7;
            this.lbDirector.Text = "Director:";
            // 
            // txDirector
            // 
            this.txDirector.Location = new System.Drawing.Point(190, 181);
            this.txDirector.Name = "txDirector";
            this.txDirector.Size = new System.Drawing.Size(230, 23);
            this.txDirector.TabIndex = 8;
            // 
            // lbAnio
            // 
            this.lbAnio.AutoSize = true;
            this.lbAnio.Location = new System.Drawing.Point(50, 222);
            this.lbAnio.Name = "lbAnio";
            this.lbAnio.Size = new System.Drawing.Size(95, 15);
            this.lbAnio.TabIndex = 9;
            this.lbAnio.Text = "Año de Estreno:";
            // 
            // txAnio
            // 
            this.txAnio.Location = new System.Drawing.Point(190, 219);
            this.txAnio.Name = "txAnio";
            this.txAnio.Size = new System.Drawing.Size(230, 23);
            this.txAnio.TabIndex = 10;
            this.txAnio.Text = "2024";
            // 
            // lbPrecio
            // 
            this.lbPrecio.AutoSize = true;
            this.lbPrecio.Location = new System.Drawing.Point(50, 260);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(115, 15);
            this.lbPrecio.TabIndex = 11;
            this.lbPrecio.Text = "Precio Alquiler ($):";
            // 
            // txPrecio
            // 
            this.txPrecio.Location = new System.Drawing.Point(190, 257);
            this.txPrecio.Name = "txPrecio";
            this.txPrecio.Size = new System.Drawing.Size(230, 23);
            this.txPrecio.TabIndex = 12;
            this.txPrecio.Text = "8000";
            // 
            // btIngresar
            // 
            this.btIngresar.BackColor = System.Drawing.Color.DarkRed;
            this.btIngresar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btIngresar.ForeColor = System.Drawing.Color.White;
            this.btIngresar.Location = new System.Drawing.Point(190, 300);
            this.btIngresar.Name = "btIngresar";
            this.btIngresar.Size = new System.Drawing.Size(230, 36);
            this.btIngresar.TabIndex = 13;
            this.btIngresar.Text = "Guardar Nueva Película";
            this.btIngresar.UseVisualStyleBackColor = false;
            this.btIngresar.Click += new System.EventHandler(this.btIngresar_Click);
            // 
            // IngresarPelicula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 365);
            this.Controls.Add(this.btIngresar);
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
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.lbCodigo);
            this.Controls.Add(this.lbTitulo);
            this.Name = "IngresarPelicula";
            this.Text = "Actualización: Ingresar Película";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbCodigo;
        private System.Windows.Forms.TextBox txCodigo;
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
        private System.Windows.Forms.Button btIngresar;
    }
}
