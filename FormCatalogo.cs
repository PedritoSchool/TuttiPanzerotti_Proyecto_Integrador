using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormCatalogo : Form
    {
        public FormCatalogo()
        {
            InitializeComponent();
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_BuscarSabor, "Buscar sabor...", false);
        }

        private void button_RegistrarSabor_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion()) //Esta sintaxis es la que tengo que usar al principio de cada método que requiera conexión a la base de datos
            {
                // Aquí puedes agregar la lógica para registrar un nuevo sabor en la base de datos.|

            }
        }

        private void txtbox_NombreSabor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtbox_costoUnitario_de_Elaboracion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtbox_costoUnitario_de_Elaboracion_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
