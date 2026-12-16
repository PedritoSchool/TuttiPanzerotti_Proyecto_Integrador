using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.SQLite;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormAcceso : Form
    {
        public FormAcceso()
        {
            InitializeComponent();
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_IngresarPIN, "Ingrese su PIN", true);

        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        private void pictureBox_Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox_Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void FormAcceso_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void linkLabel_Pin_Olvidado_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormRecuperarAcceso formRecuperarAcceso = new FormRecuperarAcceso();
            formRecuperarAcceso.Show();
            this.Hide();
        }

        private void button_IniciarSesion_Click(object sender, EventArgs e)
        {
            string pinIngresado = txtbox_IngresarPIN.Text.Trim();

            if ( pinIngresado == "Ingrese su PIN"||string.IsNullOrWhiteSpace(pinIngresado) || pinIngresado.Length > 6 || !pinIngresado.All(char.IsDigit)) 
            {
                MessageBox.Show("Debera ingresar números con un máximo de 6 numeros","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                txtbox_IngresarPIN.Clear();
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_IngresarPIN, "Ingrese su PIN", true);
                txtbox_IngresarPIN.Focus();
                return;
            }
            try
            {
                string pinHash = SeguridadPin.HashearSHA256(pinIngresado);
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string sqlconsulta = "SELECT COUNT(1) FROM Credenciales WHERE PinHash = @pinHash;";
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlconsulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@pinHash", pinHash);
                        int coincide = Convert.ToInt32(cmd.ExecuteScalar());

                        if (coincide > 0)
                        {
                            FormMenuPrincipal menu = new FormMenuPrincipal();
                            menu.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("PIN Incorrecto", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtbox_IngresarPIN.Clear();
                            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_IngresarPIN, "Ingrese su PIN", true);
                            txtbox_IngresarPIN.Focus();
                        }
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error interno al guardar en la base de datos: {ex.Message}");

            }
        }
    }
}
