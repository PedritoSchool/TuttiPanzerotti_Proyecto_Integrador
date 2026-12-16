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
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            button_ModificarCliente.Enabled = false;


        }
        private void FormClientes_Load(object sender, EventArgs e)
        {
            CargarClientesEnGrilla();

        }
        ClientesModulo moduloc = new ClientesModulo();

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
                if (string.IsNullOrWhiteSpace(txtbox_NombreC.Text) || string.IsNullOrWhiteSpace(txtbox_ApellidoC.Text) || string.IsNullOrWhiteSpace(txtbox_NumTelC.Text))
                {
                    MessageBox.Show("Por favor, complete Nombre,Apellido y Teléfono.");
                    return;
                }
                if (moduloc.ExisteCliente(numeroTelefono))
                {
                    MessageBox.Show("Ya existe un cliente registrado con ese numero de telefono");
                    return;
                }
                  bool registrado =  moduloc.RegistrarCliente(nombre, apellido, numeroTelefono, direccion);
                if (!registrado)
                {
                    MessageBox.Show("No se pudo registrar el cliente.");
                    return;
                } 
                button_CancelarCliente_Click(null, null);
                CargarClientesEnGrilla();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
        }

        private void button_ModificarCliente_Click(object sender, EventArgs e)
        {
          
            string telefono = txtbox_NumTelC.Text;
            if (idCliente <= 0)
            {
                MessageBox.Show("Seleccione un cliente de la grilla.");
                return;
            }
            if (moduloc.ExisteCliente(telefono, idCliente))
            {
                MessageBox.Show("Otro cliente ya está registrado con ese número de telefono");
                return;
            }

            bool modificado = moduloc.ModificarCliente(txtbox_NombreC.Text, txtbox_ApellidoC.Text, txtbox_NumTelC.Text, txtbox_DireccionC.Text, idCliente);
            if (modificado)
            {
                MessageBox.Show("Cliente modificado correctamente");
                button_CancelarCliente_Click(null, null);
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
                CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, consulta, new System.Data.SQLite.SQLiteParameter("@telefono", telefono));
                dataGridView1.Columns["idCliente"].Visible = false;
                dataGridView1.ClearSelection();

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
            button_RegistrarCliente.Enabled = true;
            button_ModificarCliente.Enabled = false;
            idCliente = 0;
            dataGridView1.ClearSelection();

            CargarClientesEnGrilla();
        }

        private void txtbox_FiltrarNumeroT_Clientes_TextChanged(object sender, EventArgs e)
        {
            CargarClientesEnGrilla(txtbox_FiltrarNumeroT_Clientes.Text);
        }

        private void button_EliminarCliente_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione un cliente");
                return;
            }

            int idSeleccionado = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["idCliente"].Value);

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea eliminar el cliente seleccionado del sistema?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            int filas = moduloc.EliminarCliente(idSeleccionado);

            if (filas > 0)
            {
                MessageBox.Show("Se ha eliminado el cliente.", "Cliente eliminado correctamente");
                idCliente = 0;
                button_CancelarCliente_Click(null, null);
            }
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow filaSeleccionada = dataGridView1.Rows[e.RowIndex];
                idCliente = Convert.ToInt32(filaSeleccionada.Cells["idCliente"].Value);
                txtbox_NombreC.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
                txtbox_ApellidoC.Text = filaSeleccionada.Cells["Apellido"].Value?.ToString();
                txtbox_DireccionC.Text = filaSeleccionada.Cells["Direccion"].Value?.ToString();
                txtbox_NumTelC.Text = filaSeleccionada.Cells["NumeroDeTelefono"].Value?.ToString();

                button_RegistrarCliente.Enabled = false;
                button_ModificarCliente.Enabled = true;
            }
        }
    }
}
