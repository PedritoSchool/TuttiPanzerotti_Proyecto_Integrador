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

       
    }
}
