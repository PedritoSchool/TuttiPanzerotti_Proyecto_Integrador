using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormRecuperarAcceso : Form
    {
        public FormRecuperarAcceso()
        {
            InitializeComponent();
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
        private void pictureBox_Cerrar_Click(object sender, EventArgs e)
        {
            FormAcceso formAcceso = new FormAcceso();
            formAcceso.Show();
            this.Hide();
        }

        private void pictureBox_Minimizar_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].WindowState = FormWindowState.Minimized;
        }

        private void FormRecuperarAcceso_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        
    }
}
