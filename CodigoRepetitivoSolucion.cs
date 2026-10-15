using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Data;
using System.Data.SQLite;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public static class CodigoRepetitivoSolucion
    {
        public static void AplicarTextoInvisible(TextBox cajadetexto, string textoInvisible, bool esContraseña)
        {
            cajadetexto.Text = textoInvisible;
            cajadetexto.ForeColor = System.Drawing.Color.Gray;
            if (esContraseña)
            {
                cajadetexto.UseSystemPasswordChar = true;
            }

            cajadetexto.Enter += (sender, e) =>
            {
                if (cajadetexto.Text == textoInvisible)
                {
                    cajadetexto.Text = "";
                    cajadetexto.ForeColor = System.Drawing.Color.Black;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = true;
                    }
                }
            };

            cajadetexto.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(cajadetexto.Text))
                {
                    cajadetexto.Text = textoInvisible;
                    cajadetexto.ForeColor = System.Drawing.Color.Gray;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = false;
                    }
                }
            };

            cajadetexto.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(cajadetexto.Text))
                {
                    cajadetexto.Text = textoInvisible;
                    cajadetexto.ForeColor = System.Drawing.Color.Gray;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = false;
                    }
                }
            };


        }
        public static void LimpiarCampos(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is TextBox textBox && (textBox.Tag as string) != "NoLimpiar")
                {
                    textBox.Clear();
                }
                else if (c.HasChildren)
                {
                    LimpiarCampos(c);
                }
            }
        }

        public static string normalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }
            // Normalizar el texto a FormD para separar los caracteres acentuados
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            // Filtrar solo los caracteres que no son marcas de acento
            var caracteresFiltrados = textoNormalizado.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
            // Reconstruir el texto sin acentos y normalizarlo a FormC
            string resultado = new string(caracteresFiltrados.ToArray()).Normalize(NormalizationForm.FormC);
            return resultado.Trim().ToLowerInvariant();
        }

        public static void CargarDatosGrilla(DataGridView dataGridView, string consultaSQL,params SQLiteParameter[] parametros)
        {
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
            {
                using (SQLiteCommand comando = new SQLiteCommand(consultaSQL, conexion))
                { comando.Parameters.AddRange(parametros);
                    using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(comando))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        dataGridView.DataSource = tabla;
                    }
                }
            }
        }

        public static void DeshabilitarControles(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker || c is CheckBox || c is RadioButton)
                {
                    c.Enabled = false;

                }
                else if (c.HasChildren)
                {
                    DeshabilitarControles(c);
                }
            }
        }

    
        public static void HabilitarControles(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker || c is CheckBox || c is RadioButton)
                {
                    c.Enabled = true;
                }
                else if (c.HasChildren)
                {
                    HabilitarControles(c);
                }
            }
        }
    }
}