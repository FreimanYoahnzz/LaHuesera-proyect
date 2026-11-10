namespace LaHueseraEscritorio
{
    partial class LoginForm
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lbTitulo = new System.Windows.Forms.Label();
            this.lbSubtitulo = new System.Windows.Forms.Label();
            this.lbUsuario = new System.Windows.Forms.Label();
            this.txUsuario = new System.Windows.Forms.TextBox();
            this.lbClave = new System.Windows.Forms.Label();
            this.txClave = new System.Windows.Forms.TextBox();
            this.btIngresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitulo.Location = new System.Drawing.Point(194, 22);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(399, 37);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "VIDEO TIENDA \"LA HUESERA\"";
            // 
            // lbSubtitulo
            // 
            this.lbSubtitulo.AutoSize = true;
            this.lbSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lbSubtitulo.Location = new System.Drawing.Point(212, 82);
            this.lbSubtitulo.Name = "lbSubtitulo";
            this.lbSubtitulo.Size = new System.Drawing.Size(337, 21);
            this.lbSubtitulo.TabIndex = 1;
            this.lbSubtitulo.Text = "Control de Acceso con Roles (Conectado al API)";
            // 
            // lbUsuario
            // 
            this.lbUsuario.AutoSize = true;
            this.lbUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbUsuario.Location = new System.Drawing.Point(167, 150);
            this.lbUsuario.Name = "lbUsuario";
            this.lbUsuario.Size = new System.Drawing.Size(75, 23);
            this.lbUsuario.TabIndex = 2;
            this.lbUsuario.Text = "Usuario:";
            // 
            // txUsuario
            // 
            this.txUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txUsuario.Location = new System.Drawing.Point(263, 143);
            this.txUsuario.Name = "txUsuario";
            this.txUsuario.Size = new System.Drawing.Size(274, 30);
            this.txUsuario.TabIndex = 3;
            // 
            // lbClave
            // 
            this.lbClave.AutoSize = true;
            this.lbClave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbClave.Location = new System.Drawing.Point(167, 202);
            this.lbClave.Name = "lbClave";
            this.lbClave.Size = new System.Drawing.Size(58, 23);
            this.lbClave.TabIndex = 4;
            this.lbClave.Text = "Clave:";
            // 
            // txClave
            // 
            this.txClave.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txClave.Location = new System.Drawing.Point(263, 195);
            this.txClave.Name = "txClave";
            this.txClave.PasswordChar = '*';
            this.txClave.Size = new System.Drawing.Size(274, 30);
            this.txClave.TabIndex = 5;
            // 
            // btIngresar
            // 
            this.btIngresar.BackColor = System.Drawing.Color.DarkRed;
            this.btIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btIngresar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btIngresar.ForeColor = System.Drawing.Color.White;
            this.btIngresar.Location = new System.Drawing.Point(201, 284);
            this.btIngresar.Name = "btIngresar";
            this.btIngresar.Size = new System.Drawing.Size(389, 41);
            this.btIngresar.TabIndex = 8;
            this.btIngresar.Text = "INGRESAR AL SISTEMA";
            this.btIngresar.UseVisualStyleBackColor = false;
            this.btIngresar.Click += new System.EventHandler(this.btIngresar_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 400);
            this.Controls.Add(this.btIngresar);
            this.Controls.Add(this.txClave);
            this.Controls.Add(this.lbClave);
            this.Controls.Add(this.txUsuario);
            this.Controls.Add(this.lbUsuario);
            this.Controls.Add(this.lbSubtitulo);
            this.Controls.Add(this.lbTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Control de Acceso - Video Tienda La Huesera";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbSubtitulo;
        private System.Windows.Forms.Label lbUsuario;
        private System.Windows.Forms.TextBox txUsuario;
        private System.Windows.Forms.Label lbClave;
        private System.Windows.Forms.TextBox txClave;
        private System.Windows.Forms.Button btIngresar;
    }
}
