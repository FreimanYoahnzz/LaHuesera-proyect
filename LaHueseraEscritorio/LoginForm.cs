using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class LoginForm : Form
    {
        private static readonly HttpClient httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private const string UrlBaseApi = "https://lahuesera-api-itm-atgudrdvdsbhgzct.brazilsouth-01.azurewebsites.net";

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btIngresar_Click(object sender, EventArgs e)
        {
            string usuarioInput = txUsuario.Text.Trim();
            string claveInput = txClave.Text.Trim();

            if (string.IsNullOrEmpty(usuarioInput) || string.IsNullOrEmpty(claveInput))
            {
                MessageBox.Show("Por favor ingrese Usuario y Clave.", "Control de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btIngresar.Enabled = false;

            try
            {
                string urlApi = UrlBaseApi + "/api/Usuarios/login";
                var serializer = new JavaScriptSerializer();
                var payload = new { NombreUsuario = usuarioInput, Clave = claveInput };
                string json = serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(urlApi, content);

                if (response.IsSuccessStatusCode)
                {
                    string respBody = await response.Content.ReadAsStringAsync();
                    var datos = serializer.Deserialize<Dictionary<string, object>>(respBody);

                    if (datos != null)
                    {
                        SesionActual.NombreUsuario = datos.ContainsKey("nombreUsuario") ? datos["nombreUsuario"]?.ToString() : usuarioInput;
                        SesionActual.NombreCompleto = datos.ContainsKey("nombreCompleto") ? datos["nombreCompleto"]?.ToString() : usuarioInput;
                        SesionActual.Rol = datos.ContainsKey("rol") ? datos["rol"]?.ToString() : "Administrador";
                        SesionActual.OrigenAutenticacion = "API Web (" + UrlBaseApi + ")";

                        MessageBox.Show(
                            $"Acceso concedido vía API.\n\nUsuario: {SesionActual.NombreCompleto}\nRol asignado: {SesionActual.Rol}",
                            "Control de Acceso - La Huesera",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        AbrirMenuPrincipal();
                        return;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Usuario o clave incorrectos (Validado por el API).", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception)
            {
                // Respaldo automático si el proyecto API no fue iniciado simultáneamente
                if (ValidarRespaldoSQL(usuarioInput, claveInput))
                {
                    AbrirMenuPrincipal();
                    return;
                }
            }
            finally
            {
                btIngresar.Enabled = true;
            }
        }

        private bool ValidarRespaldoSQL(string usuarioInput, string claveInput)
        {
            SqlConnection conn = DB.conectarSilencioso("LAHUESERA");
            if (conn != null)
            {
                string sql = "SELECT NombreUsuario, Rol, NombreCompleto FROM Usuarios WHERE UPPER(NombreUsuario) = '" +
                             usuarioInput.ToUpper().Replace("'", "''") + "' AND Clave = '" + claveInput.Replace("'", "''") + "'";
                SqlDataReader dr = DB.consulta(sql, conn);
                if (dr != null && dr.Read())
                {
                    SesionActual.NombreUsuario = dr["NombreUsuario"].ToString();
                    SesionActual.Rol = dr["Rol"].ToString();
                    SesionActual.NombreCompleto = dr["NombreCompleto"].ToString();
                    SesionActual.OrigenAutenticacion = "SQL Server Directo (API apagada)";
                    dr.Close();
                    DB.cerrar(conn);

                    MessageBox.Show(
                        $"Autenticado correctamente.\n\nUsuario: {SesionActual.NombreCompleto}\nRol: {SesionActual.Rol}\n(Nota: Inicie también LaHueseraBack para validación vía API)",
                        "Control de Acceso - La Huesera",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return true;
                }
                DB.cerrar(conn);
                MessageBox.Show("Usuario o clave incorrectos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void AbrirMenuPrincipal()
        {
            this.Hide();
            Menu menuMdi = new Menu();
            menuMdi.FormClosed += (s, args) => this.Close();
            menuMdi.Show();
        }
    }
}
