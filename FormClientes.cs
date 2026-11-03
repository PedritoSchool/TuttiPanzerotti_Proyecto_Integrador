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
        private void FormClientes_Load(object sender, EventArgs e)
        {
            CargarClientesEnGrilla();   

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
            if (e.RowIndex < 0) 
            {
                return;
            }

            DataGridViewRow filaSeleccionada = dataGridView1.Rows[e.RowIndex];
            idCliente = Convert.ToInt32(filaSeleccionada.Cells["idCliente"].Value);
            txtbox_NombreC.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
            txtbox_ApellidoC.Text = filaSeleccionada.Cells["Apellido"].Value?.ToString();
            txtbox_DireccionC.Text = filaSeleccionada.Cells["Direccion"].Value?.ToString();
            txtbox_NumTelC.Text = filaSeleccionada.Cells["NumeroDeTelefono"].Value?.ToString();
            
            
        }

        private void button_ModificarCliente_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente de la grilla.");
                return;
            }
         
            bool modificado = moduloc.ModificarCliente(txtbox_NombreC.Text, txtbox_ApellidoC.Text, txtbox_DireccionC.Text, txtbox_NumTelC.Text, idCliente);
            if (modificado) 
            {
                MessageBox.Show("Cliente modificado correctamente");
                CargarClientesEnGrilla();
            }
           
        }
        private void CargarClientesEnGrilla(string telefono = "")
        {
            try
            {
                string consulta = @"
                SELECT idCliente, Nombre, Apellido, Direccion, NumeroDeTelefono
                FROM Clientes
                WHERE Estado <> 'Inactivo'
                AND (@telefono = '' OR NumeroDeTelefono LIKE '%' || @telefono || '%')
                ORDER BY Apellido, Nombre";
                CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, consulta,new System.Data.SQLite.SQLiteParameter("@telefono",telefono));
                dataGridView1.Columns["idCliente"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los clientes: {ex.Message}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void button_CancelarCliente_Click(object sender, EventArgs e)
        {
            CodigoRepetitivoSolucion.LimpiarCampos(this);
        }

        private void txtbox_FiltrarNumeroT_Clientes_TextChanged(object  sender, EventArgs e)
        {
            CargarClientesEnGrilla(txtbox_FiltrarNumeroT_Clientes.Text);
        }

        private void button_EliminarCliente_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"ID seleccionado: {idCliente}");

            if (idCliente <= 0)
            {
                MessageBox.Show("No hay un ID válido. Hacé clic en una fila y volvé a intentar.");
                return;
            }

            int filas = moduloc.EliminarCliente(idCliente);
            MessageBox.Show($"Filas modificadas en la base: {filas}");

            if (filas > 0)
            {
                CargarClientesEnGrilla(txtbox_FiltrarNumeroT_Clientes.Text);
                MessageBox.Show("Se marcó como Inactivo y se recargó la grilla.");
                idCliente = 0;
            }

        }
    }
}
