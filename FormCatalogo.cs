using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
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
            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, "SELECT * FROM Sabores");
          
        }
       private int idSaborSeleccionado = 0;
        private void button_RegistrarSabor_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtbox_NombreSabor.Text) || string.IsNullOrWhiteSpace(txtboxCantidadStockSabor.Text) || string.IsNullOrWhiteSpace(txtbox_costoUnitario_de_Elaboracion.Text) || string.IsNullOrWhiteSpace(txtbox_IngresarPrecioUnitarioEmpanadas.Text))
            {
                MessageBox.Show("Por favor, ingrese todos los datos requeridos.");
                return;
            }



            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion()) //Esta sintaxis es la que tengo que usar al principio de cada método que requiera conexión a la base de datos
            { string nombreSabor = txtbox_NombreSabor.Text.Trim();
                using (SQLiteCommand csaborexistente = new SQLiteCommand("SELECT Nombre FROM Sabores", conexion))
                {
                    using (SQLiteDataReader lector = csaborexistente.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            string nombreExistente = lector.GetString(0);
                            if (CodigoRepetitivoSolucion.normalizarTexto(nombreSabor).Equals(CodigoRepetitivoSolucion.normalizarTexto(nombreExistente), StringComparison.OrdinalIgnoreCase))
                            {
                                MessageBox.Show("El sabor ya existe.");
                                return;
                            }
                        }
                    }
                }

                string sql = "INSERT INTO Sabores (Nombre, CostoUnitario,CostoUnitarioEmpanadas,Stock,Estado) VALUES (@NombreSabor, @CostoUnitario,@CostoUnitarioEmpanadas,@Stock,'Activo')";
                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@NombreSabor", nombreSabor);
                    comando.Parameters.AddWithValue("@CostoUnitario", txtbox_costoUnitario_de_Elaboracion.Text);
                    comando.Parameters.AddWithValue("@CostoUnitarioEmpanadas", txtbox_IngresarPrecioUnitarioEmpanadas.Text);
                    comando.Parameters.AddWithValue("@Stock", txtboxCantidadStockSabor.Text);
                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Sabor registrado correctamente.");
                        CodigoRepetitivoSolucion.LimpiarCampos(this);
                        radioButton_No_PrecioUnitario.Checked = false;
                        radioButton_Si_PrecioUnitario.Checked = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al registrar el sabor.");
                    }
                }

            }
            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, "SELECT * FROM Sabores");
        }

        

        private void txtbox_costoUnitario_de_Elaboracion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtbox_IngresarPrecioUnitarioEmpanadas_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtboxCantidadStockSabor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }   

        private void txtbox_NombreSabor_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }   
        }

        private void button_CancelarSabor_Click(object sender, EventArgs e)
        {
            CodigoRepetitivoSolucion.LimpiarCampos(this);
            radioButton_No_PrecioUnitario.Checked = false;
            radioButton_Si_PrecioUnitario.Checked = false;
        }

        private void button_ModificarSabor_Click(object sender, EventArgs e)
        {
            CodigoRepetitivoSolucion.HabilitarControles(this);
            if (radioButton_Si_PrecioUnitario.Checked) 
            {
                txtbox_costoUnitario_de_Elaboracion.Enabled = true;
                txtbox_IngresarPrecioUnitarioEmpanadas.Enabled = true;
            }
            else if (radioButton_No_PrecioUnitario.Checked)
            {
                txtbox_costoUnitario_de_Elaboracion.Enabled = false;
                txtbox_IngresarPrecioUnitarioEmpanadas.Enabled = false;
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.Rows[e.RowIndex];
                idSaborSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["idSabor"].Value);
                txtbox_NombreSabor.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
                txtbox_costoUnitario_de_Elaboracion.Text = filaSeleccionada.Cells["CostoUnitario"].Value.ToString();
                txtbox_IngresarPrecioUnitarioEmpanadas.Text = filaSeleccionada.Cells["CostoUnitarioEmpanadas"].Value.ToString();
                txtboxCantidadStockSabor.Text = filaSeleccionada.Cells["Stock"].Value.ToString();
            }
        }
    }
    }

