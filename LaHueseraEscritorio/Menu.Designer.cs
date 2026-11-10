namespace LaHueseraEscritorio
{
    partial class Menu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaPeliculasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualizacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ingresarPeliculaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarDatosPeliculaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarPeliculaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novedadesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.realizarPrestamoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.entregaPeliculaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesReportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maestroDetalleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vistaBDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaToolStripMenuItem,
            this.actualizacionToolStripMenuItem,
            this.novedadesToolStripMenuItem,
            this.clientesReportesToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1020, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // consultaToolStripMenuItem
            // 
            this.consultaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaPeliculasToolStripMenuItem});
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            this.consultaToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.consultaToolStripMenuItem.Text = "Consulta";
            // 
            // consultaPeliculasToolStripMenuItem
            // 
            this.consultaPeliculasToolStripMenuItem.Name = "consultaPeliculasToolStripMenuItem";
            this.consultaPeliculasToolStripMenuItem.Size = new System.Drawing.Size(290, 26);
            this.consultaPeliculasToolStripMenuItem.Text = "Consultar por Código y por Nombre";
            this.consultaPeliculasToolStripMenuItem.Click += new System.EventHandler(this.consultaPeliculasToolStripMenuItem_Click);
            // 
            // actualizacionToolStripMenuItem
            // 
            this.actualizacionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ingresarPeliculaToolStripMenuItem,
            this.cambiarDatosPeliculaToolStripMenuItem,
            this.eliminarPeliculaToolStripMenuItem});
            this.actualizacionToolStripMenuItem.Name = "actualizacionToolStripMenuItem";
            this.actualizacionToolStripMenuItem.Size = new System.Drawing.Size(105, 24);
            this.actualizacionToolStripMenuItem.Text = "Actualización";
            // 
            // ingresarPeliculaToolStripMenuItem
            // 
            this.ingresarPeliculaToolStripMenuItem.Name = "ingresarPeliculaToolStripMenuItem";
            this.ingresarPeliculaToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.ingresarPeliculaToolStripMenuItem.Text = "Ingresar una Nueva Película";
            this.ingresarPeliculaToolStripMenuItem.Click += new System.EventHandler(this.ingresarPeliculaToolStripMenuItem_Click);
            // 
            // cambiarDatosPeliculaToolStripMenuItem
            // 
            this.cambiarDatosPeliculaToolStripMenuItem.Name = "cambiarDatosPeliculaToolStripMenuItem";
            this.cambiarDatosPeliculaToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.cambiarDatosPeliculaToolStripMenuItem.Text = "Cambiar Datos de una Película";
            this.cambiarDatosPeliculaToolStripMenuItem.Click += new System.EventHandler(this.cambiarDatosPeliculaToolStripMenuItem_Click);
            // 
            // eliminarPeliculaToolStripMenuItem
            // 
            this.eliminarPeliculaToolStripMenuItem.Name = "eliminarPeliculaToolStripMenuItem";
            this.eliminarPeliculaToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.eliminarPeliculaToolStripMenuItem.Text = "Eliminar una Película";
            this.eliminarPeliculaToolStripMenuItem.Click += new System.EventHandler(this.eliminarPeliculaToolStripMenuItem_Click);
            // 
            // novedadesToolStripMenuItem
            // 
            this.novedadesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.realizarPrestamoToolStripMenuItem,
            this.entregaPeliculaToolStripMenuItem});
            this.novedadesToolStripMenuItem.Name = "novedadesToolStripMenuItem";
            this.novedadesToolStripMenuItem.Size = new System.Drawing.Size(92, 24);
            this.novedadesToolStripMenuItem.Text = "Novedades";
            // 
            // realizarPrestamoToolStripMenuItem
            // 
            this.realizarPrestamoToolStripMenuItem.Name = "realizarPrestamoToolStripMenuItem";
            this.realizarPrestamoToolStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.realizarPrestamoToolStripMenuItem.Text = "Realizar un Préstamo";
            this.realizarPrestamoToolStripMenuItem.Click += new System.EventHandler(this.realizarPrestamoToolStripMenuItem_Click);
            // 
            // entregaPeliculaToolStripMenuItem
            // 
            this.entregaPeliculaToolStripMenuItem.Name = "entregaPeliculaToolStripMenuItem";
            this.entregaPeliculaToolStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.entregaPeliculaToolStripMenuItem.Text = "Entrega de la Película";
            this.entregaPeliculaToolStripMenuItem.Click += new System.EventHandler(this.entregaPeliculaToolStripMenuItem_Click);
            // 
            // clientesReportesToolStripMenuItem
            // 
            this.clientesReportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrarClienteToolStripMenuItem,
            this.maestroDetalleToolStripMenuItem,
            this.vistaBDToolStripMenuItem});
            this.clientesReportesToolStripMenuItem.Name = "clientesReportesToolStripMenuItem";
            this.clientesReportesToolStripMenuItem.Size = new System.Drawing.Size(125, 24);
            this.clientesReportesToolStripMenuItem.Text = "Clientes y Vistas";
            // 
            // registrarClienteToolStripMenuItem
            // 
            this.registrarClienteToolStripMenuItem.Name = "registrarClienteToolStripMenuItem";
            this.registrarClienteToolStripMenuItem.Size = new System.Drawing.Size(250, 26);
            this.registrarClienteToolStripMenuItem.Text = "Gestión de Clientes";
            this.registrarClienteToolStripMenuItem.Click += new System.EventHandler(this.registrarClienteToolStripMenuItem_Click);
            // 
            // maestroDetalleToolStripMenuItem
            // 
            this.maestroDetalleToolStripMenuItem.Name = "maestroDetalleToolStripMenuItem";
            this.maestroDetalleToolStripMenuItem.Size = new System.Drawing.Size(250, 26);
            this.maestroDetalleToolStripMenuItem.Text = "Maestro-Detalle (Clientes)";
            this.maestroDetalleToolStripMenuItem.Click += new System.EventHandler(this.maestroDetalleToolStripMenuItem_Click);
            // 
            // vistaBDToolStripMenuItem
            // 
            this.vistaBDToolStripMenuItem.Name = "vistaBDToolStripMenuItem";
            this.vistaBDToolStripMenuItem.Size = new System.Drawing.Size(250, 26);
            this.vistaBDToolStripMenuItem.Text = "Vista BD (Préstamos)";
            this.vistaBDToolStripMenuItem.Click += new System.EventHandler(this.vistaBDToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cambiarUsuarioToolStripMenuItem,
            this.salirToolStripMenuItem1});
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(50, 24);
            this.salirToolStripMenuItem.Text = "Salir";
            // 
            // cambiarUsuarioToolStripMenuItem
            // 
            this.cambiarUsuarioToolStripMenuItem.Name = "cambiarUsuarioToolStripMenuItem";
            this.cambiarUsuarioToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.cambiarUsuarioToolStripMenuItem.Text = "Cambiar de Usuario";
            this.cambiarUsuarioToolStripMenuItem.Click += new System.EventHandler(this.cambiarUsuarioToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem1
            // 
            this.salirToolStripMenuItem1.Name = "salirToolStripMenuItem1";
            this.salirToolStripMenuItem1.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.salirToolStripMenuItem1.Size = new System.Drawing.Size(200, 26);
            this.salirToolStripMenuItem1.Text = "Salir del Programa";
            this.salirToolStripMenuItem1.Click += new System.EventHandler(this.salirToolStripMenuItem1_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusUsuario});
            this.statusStrip1.Location = new System.Drawing.Point(0, 628);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusUsuario
            // 
            this.toolStripStatusUsuario.Name = "toolStripStatusUsuario";
            this.toolStripStatusUsuario.Size = new System.Drawing.Size(200, 17);
            this.toolStripStatusUsuario.Text = "Conectado";
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 650);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Video Tienda La Huesera - Formulario Principal (Maestro MDI)";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaPeliculasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualizacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ingresarPeliculaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarDatosPeliculaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarPeliculaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novedadesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem realizarPrestamoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem entregaPeliculaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesReportesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maestroDetalleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vistaBDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarUsuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusUsuario;
    }
}
