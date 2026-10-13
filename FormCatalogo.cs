using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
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

        #region RegistrarSabor
        private int idSaborSeleccionado = 0;
        private readonly CultureInfo cultura = new CultureInfo("es-AR"); // Defino  Argentina ya que aqui se usan las comas para decimales. 
        private void button_RegistrarSabor_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtbox_NombreSabor.Text) || string.IsNullOrWhiteSpace(txtboxCantidadStockSabor.Text) || string.IsNullOrWhiteSpace(txtbox_costoUnitario_de_Elaboracion.Text) || string.IsNullOrWhiteSpace(txtbox_IngresarPrecioUnitarioEmpanadas.Text))
            {
                MessageBox.Show("Por favor, ingrese todos los datos requeridos.");
                return;
            }
            if (!decimal.TryParse(txtbox_costoUnitario_de_Elaboracion.Text, NumberStyles.Any, cultura, out decimal costoUnitario))
            {
                MessageBox.Show("Por favor, ingrese un valor válido para el costo unitario de elaboración.");
                return;
            }
            if (!decimal.TryParse(txtbox_IngresarPrecioUnitarioEmpanadas.Text, NumberStyles.Any, cultura, out decimal precioUnitarioEmpanadas ) || !decimal.TryParse(txtboxCantidadStockSabor.Text, NumberStyles.Any, cultura, out decimal stock) || !decimal.TryParse(txtbox_costoUnitario_de_Elaboracion.Text, NumberStyles.Any, cultura, out decimal costoUnitarioDeElaboracion))
            {
                MessageBox.Show("Por favor, utilice la coma (,) como separador decimal.");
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
                    comando.Parameters.AddWithValue("@CostoUnitario", costoUnitario);
                    comando.Parameters.AddWithValue("@CostoUnitarioEmpanadas", precioUnitarioEmpanadas);
                    comando.Parameters.AddWithValue("@Stock", stock);
                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Sabor registrado correctamente.");
                        ReiniciarFormulario();
                    }
                    else
                    {
                        MessageBox.Show("Error al registrar el sabor.");
                    }
                }

            }
            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, "SELECT * FROM Sabores");
        }
        #endregion
        #region Validaciones - Eventos KeyPress
        private void txtbox_costoUnitario_de_Elaboracion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && ((TextBox)sender).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtbox_IngresarPrecioUnitarioEmpanadas_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && ((TextBox)sender).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtboxCantidadStockSabor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '-')
            {
                TextBox caja = (TextBox)sender;
                if (idSaborSeleccionado == 0 || caja.SelectionStart != 0 || caja.Text.Contains("-"))
                {
                    e.Handled = true;
                }
            }
        }

        private void txtbox_NombreSabor_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        #endregion
        #region Cancelar y Modificar
        private void button_CancelarSabor_Click(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        private void button_ModificarSabor_Click(object sender, EventArgs e)
        {   if(idSaborSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un sabor para modificar.");
                return;
            }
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
        #endregion
        #region Grilla 
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.Rows[e.RowIndex];
                idSaborSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["idSabor"].Value);
                txtbox_NombreSabor.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
                txtbox_costoUnitario_de_Elaboracion.Text = Convert.ToDecimal(filaSeleccionada.Cells["CostoUnitario"].Value).ToString(cultura);
                txtbox_IngresarPrecioUnitarioEmpanadas.Text = Convert.ToDecimal(filaSeleccionada.Cells["CostoUnitarioEmpanadas"].Value).ToString(cultura);
                txtboxCantidadStockSabor.Clear();
                ActualizarEtiqueta();
                radioButton_No_PrecioUnitario.Checked = true;
                txtbox_costoUnitario_de_Elaboracion.Enabled = false;
                txtbox_IngresarPrecioUnitarioEmpanadas.Enabled = false;
            }
        }
        #endregion

        private void ActualizarEtiqueta()
        {
            if (idSaborSeleccionado == 0)
            {
                cantidad_sabor_Estetico.Text = "Cantidad de stock del sabor:";
            }
            else
            {
                cantidad_sabor_Estetico.Text = "Cantidad a sumar (use - para restar):";
            }
        }

        private void ReiniciarFormulario()
        {
            CodigoRepetitivoSolucion.LimpiarCampos(this);
            radioButton_No_PrecioUnitario.Checked = false;
            radioButton_Si_PrecioUnitario.Checked = false;
            txtbox_costoUnitario_de_Elaboracion.Enabled = true;
            txtbox_IngresarPrecioUnitarioEmpanadas.Enabled = true;
            idSaborSeleccionado = 0;
            ActualizarEtiqueta();
        }

        private void radioButton_Si_PrecioUnitario_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton actual = (RadioButton)sender;


            if (!actual.Checked) return;
            
            if (actual == radioButton_Si_PrecioUnitario)
            {
                radioButton_No_PrecioUnitario.Checked = false;  
            }
            else 
            { 
                radioButton_Si_PrecioUnitario.Checked = false;
            }

            if (idSaborSeleccionado == 0) return;
           
            bool habilitar = radioButton_Si_PrecioUnitario.Checked;
            txtbox_costoUnitario_de_Elaboracion.Enabled = habilitar;
            txtbox_IngresarPrecioUnitarioEmpanadas.Enabled = habilitar;

        }
    }
}

