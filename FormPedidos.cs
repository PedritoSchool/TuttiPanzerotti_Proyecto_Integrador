using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormPedidos : Form
    {
        public FormPedidos()
        {
            InitializeComponent();
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_NumeroTClienteRegistrarPedidos, "Numero de telefono", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Nombre, "Nombre", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Direccion, "Dirección", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Apellido, "Apellido", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_FiltrarTelefonoPedidos, "Buscar por Teléfono...", false);



        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormPedidos_Load(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
