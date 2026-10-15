using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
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
        private void FormPedidos_Load(object sender, EventArgs e)
        {
            cargarSaboresEnComboBox();
        }


        private void button_GuardarPedido_Click(object sender, EventArgs e)
        {
            if (txtbox_NumeroTClienteRegistrarPedidos.Text == "Numero de telefono" || txtbox_Nombre.Text == "Nombre" || txtbox_Direccion.Text == "Dirección" || txtbox_Apellido.Text == "Apellido")
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar el pedido.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numericUpDown_CantidadTotal.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que cero.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numericUpDown_CantidadTotal.Value > ObtenerStock(int.Parse(comboBox_Sabores.SelectedValue.ToString())))
            {
                MessageBox.Show("La cantidad solicitada excede el stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox_Sabores.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione un sabor.", "Sabor no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int stock = ObtenerStock(int.Parse(comboBox_Sabores.SelectedValue.ToString()));
            MessageBox.Show("Stock disponible: " + stock.ToString(), "Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtbox_NumeroTClienteRegistrarPedidos_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '+')
            {
                e.Handled = true; // Ignorar el carácter ingresado
            }
        }

        private int ObtenerStock(int idSabor)
        {
            using (SQLiteConnection sqlcon = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT Stock FROM Sabores WHERE idSabor = @idSabor";
                using (SQLiteCommand cmd = new SQLiteCommand(query, sqlcon))
                {
                    cmd.Parameters.AddWithValue("@idSabor", idSabor);
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int stock))
                    {
                        return stock;
                    }
                    else
                    {
                        return 0; // Retorna 0 si no se encuentra el sabor o hay un error
                    }
                }
            }
            GuardarCliente(txtbox_NumeroTClienteRegistrarPedidos.Text, txtbox_Nombre.Text, txtbox_Apellido.Text, txtbox_Direccion.Text);

        }

        private void cargarSaboresEnComboBox()
        {
            using (SQLiteConnection sqlcon = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT idSabor, Nombre FROM Sabores WHERE Stock > 0 ORDER BY Nombre";
                using (SQLiteCommand cmd = new SQLiteCommand(query, sqlcon))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        comboBox_Sabores.DisplayMember = "Nombre";
                        comboBox_Sabores.ValueMember = "idSabor";
                        comboBox_Sabores.DataSource = dt;
                    }
                }
            }
        }

        private void GuardarCliente(string numeroTelefono, string nombre, string apellido, string direccion)
        {
            using (SQLiteConnection sqlcon = ConexionBD.ObtenerConexion())
            {
                string query = "INSERT INTO Clientes (NumeroTelefono, Nombre, Apellido, Direccion) VALUES (@NumeroTelefono, @Nombre, @Apellido, @Direccion)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, sqlcon))
                {
                    cmd.Parameters.AddWithValue("@NumeroTelefono", numeroTelefono);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Apellido", apellido);
                    cmd.Parameters.AddWithValue("@Direccion", direccion);
                    cmd.ExecuteNonQuery();
                }
            }

        }

        private int ObtenerStockGeneral(int idSabor)
        {
            using (SQLiteConnection sqlcon = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT SUM(Stock) FROM Sabores WHERE idSabor = @idSabor";
                using (SQLiteCommand cmd = new SQLiteCommand(query, sqlcon))
                {
                    cmd.Parameters.AddWithValue("@idSabor", idSabor);
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int stock))
                    {
                        return stock;
                    }
                    else
                    {
                        return 0; // Retorna 0 si no se encuentra el sabor o hay un error
                    }
                }
            }
        }

        private void numericUpDown_CantidadTotal_ValueChanged(object sender, EventArgs e)
        {
            if (ObtenerStockGeneral(int.Parse(comboBox_Sabores.SelectedValue.ToString())) < 0)
            {
                MessageBox.Show("La cantidad solicitada excede el stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button_1DocenaRapido_Click(object sender, EventArgs e)
        {
            numericUpDown_CantidadTotal.Value = 12;
        }

        private void button_MediaDocena_Click(object sender, EventArgs e)
        {
            numericUpDown_CantidadTotal.Value = 6;
        }

        private void button_AgregarCyS_A_Lista_Click(object sender, EventArgs e)
        {
            if(comboBox_Sabores.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione un sabor antes de agregarlo a la lista.", "Sabor no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)numericUpDown_CantidadTotal.Value;

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que cero.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad > ObtenerStockGeneral(int.Parse(comboBox_Sabores.SelectedValue.ToString())))
            {
                MessageBox.Show("La cantidad solicitada excede el stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
          
        }

        private void dataGridView_Carrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView_Carrito.Rows.Add("idSabor", "Nombre del sabor", "Cantidad");
        }
    }
}

//CREO QUE LA ACTIVIDAD ES DECIR CÓMO LE DARÍAMOS INTERNET A UNA ZONA DE 25 CUADRAS Y DARLE CONECTIVIDAD A CADA CASA. Elegir una o varias tecnologías para hacer la conexio