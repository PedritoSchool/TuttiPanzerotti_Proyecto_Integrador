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
    public partial class FormClientes : Form
    {
        public FormClientes()
        {
            InitializeComponent();
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_FiltrarNumeroT_Clientes, "Buscar por Numero telefonico ", false);

        }
        ClientesModulo moduloc = new ClientesModulo();
        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        int idCliente = 0;

        private void button_RegistrarCliente_Click(object sender, EventArgs e)
        {     //Ya registra
            try
            {

                string nombre = txtbox_NombreC.Text;
                string apellido = txtbox_ApellidoC.Text;
                string direccion = txtbox_DireccionC.Text;
                string numeroTelefono = txtbox_NumTelC.Text;
                moduloc.RegistrarCliente(nombre, apellido, numeroTelefono, direccion);
            }
           
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            DataGridViewRow filaSeleccionada = dataGridView1.Rows[e.RowIndex];
            idCliente = Convert.ToInt32(filaSeleccionada.Cells["idCliente"].Value);
            txtbox_NombreC.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
            //txtbox_ApellidoC.Text = Convert.ToDecimal(filaSeleccionada.Cells["Apellido"].Value.ToString()
            //txtbox_DireccionC.Text = Convert.ToDecimal(filaSeleccionada.Cells["Direccion"].Value.ToString();
            //txtbox_NumTelC.Text = Convert.ToDecimal(filaSeleccionada.Cells["Telefono"].Value.ToString();
            
        }

        private void button_ModificarCliente_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente de la grilla.");
                return;
            }
        }
    }
}
