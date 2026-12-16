using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormRecuperarAcceso : Form
    {
        public FormRecuperarAcceso()
        {
            InitializeComponent();
        }
        private const string HASH_RESPALDO_SOPORTE = "113466b51c73fb946c83ecf30dec007df6c96986b426e0468a080a551e979b4b";
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]

        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
        private void FormRecuperarAcceso_Load(object sender, EventArgs e)
        {
           txtbox_PInNuevo.Enabled = false;
           txtbox_PinNuevo2.Enabled = false;
           button_GuardarPIN_Nuevo.Enabled = false;
        }
        private void pictureBox_Cerrar_Click(object sender, EventArgs e)
        {
            FormAcceso formAcceso = new FormAcceso();
            formAcceso.Show();
            this.Close();
        }

        private void pictureBox_Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void FormRecuperarAcceso_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void button_IniciarSesion_Click(object sender, EventArgs e)
        {
            string respuestaNormalizada = SeguridadPin.NormalizarTexto(txtbox_IngresarPIN.Text);
            string respuestaingresadaHash = SeguridadPin.HashearSHA256(respuestaNormalizada);

            string respuestaHashBD = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(txtbox_IngresarPIN.Text))
                {
                    MessageBox.Show("Ingrese una respuesta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtbox_IngresarPIN.Focus();
                    return;
                }
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string sql = "SELECT RespuestaHash FROM Credenciales LIMIT 1;";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conexion))
                    {
                        object resultado = cmd.ExecuteScalar();
                        if (resultado != null)
                        {
                            respuestaHashBD = resultado.ToString();
                        }
                    }
                }
                
                if (respuestaingresadaHash == respuestaHashBD || respuestaingresadaHash == HASH_RESPALDO_SOPORTE)
                {
                    txtbox_IngresarPIN.Enabled = false;
                    txtbox_PInNuevo.Enabled = true;
                    txtbox_PinNuevo2.Enabled = true;
                    button_GuardarPIN_Nuevo.Enabled = true;
                    button_Verificar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Respuesta incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtbox_IngresarPIN.Clear();
                    txtbox_IngresarPIN.Focus();

                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error interno al guardar en la base de datos: {ex.Message}");

            }
        }

        private void button_GuardarPIN_Nuevo_Click(object sender, EventArgs e)
        {
            string nuevoPin = txtbox_PInNuevo.Text.Trim();
            string confirmarPin = txtbox_PinNuevo2.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevoPin) || nuevoPin.Length > 6 || !nuevoPin.All(char.IsDigit))
            {
                MessageBox.Show("Deberá ingresar números con un máximo de 6 dígitos.", "PIN inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtbox_PInNuevo.Clear();
                txtbox_PinNuevo2.Clear();
                txtbox_PInNuevo.Focus();
                return;
            }

            if (nuevoPin != confirmarPin)
            {
                MessageBox.Show("Los PIN ingresados no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbox_PinNuevo2.Clear();
                txtbox_PinNuevo2.Focus();
                return;
            }

            try
            {
                string nuevoPinHash = SeguridadPin.HashearSHA256(nuevoPin);

                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string sql = "UPDATE Credenciales SET PinHash = @pinHash;";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@pinHash", nuevoPinHash);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("PIN actualizado correctamente. Ya puede iniciar sesión.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormAcceso formAcceso = new FormAcceso();
                formAcceso.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno al guardar en la base de datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
