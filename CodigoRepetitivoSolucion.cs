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

        public static bool MarcarPedidoComoEntregado(params DataGridView[] grillas)
        {
            DataGridView grillaSeleccionada = null;
            foreach (var g in grillas)
            {
                if (g != null && g.Focused && g.CurrentRow != null)
                {
                    grillaSeleccionada = g;
                    break;
                }
            }
            if (grillaSeleccionada == null)
            {
                foreach (var g in grillas)
                {
                    grillaSeleccionada = g;
                    break;


                }
            }
        
                if (grillaSeleccionada == null)
                {
                    MessageBox.Show("Selecciona un registro de la grilla para marcarlo como entregado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (!grillaSeleccionada.Columns.Contains("idPedido") || grillaSeleccionada.CurrentRow.Cells["idPedido"].Value == null)
                {
                    MessageBox.Show("La fila seleccionada no contine un numero de pedido valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;

                }
                int idPedido = Convert.ToInt32(grillaSeleccionada.CurrentRow.Cells["idPedido"].Value);
            try
            {
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consultaVenta = "SELECT COUNT (*) FROM Ventas WHERE idPedidos = @idPedido AND Estado = 1;";
                    using (SQLiteCommand comandoVerificar = new SQLiteCommand(consultaVenta, conexion))
                    {
                        comandoVerificar.Parameters.AddWithValue("@idPedido", idPedido);
                        int tieneVenta = Convert.ToInt32(comandoVerificar.ExecuteScalar());

                        if (tieneVenta == 0)
                        {
                            MessageBox.Show("Este pedido todavia no fue cobrado.Primero debes registrar el pago en el módulo de Ventas antes de marcarlo como entregado aqui en logistica", "Pago Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                return false;

            }
                string nombreCliente = grillaSeleccionada.Columns.Contains("Cliente") && grillaSeleccionada.CurrentRow.Cells["Cliente"].Value != null ? grillaSeleccionada.CurrentRow.Cells["Cliente"].Value.ToString() : "el cliente seleccionado";
                string direccion = grillaSeleccionada.Columns.Contains("Direccion") && grillaSeleccionada.CurrentRow.Cells["Direccion"].Value != null ? grillaSeleccionada.CurrentRow.Cells["Direccion"].Value.ToString() : "";
                string textoDestino = string.IsNullOrWhiteSpace(direccion) ? nombreCliente : $"{nombreCliente} (Dirección: {direccion})";

                DialogResult confirmacion = MessageBox.Show($"¿Confirmas que el pedido de {textoDestino} fue entregado?", "Confirmar Entrega", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmacion != DialogResult.Yes)
                {
                    return false;
                }

                try
                {
                    using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                    {
                        string consultaPedido = "UPDATE Pedidos SET Estado = 'Entregado' WHERE idPedido = @idPedido;";
                        using (SQLiteCommand comandoPedido = new SQLiteCommand(consultaPedido, conexion))
                        {
                            comandoPedido.Parameters.AddWithValue("@idPedido", idPedido);
                            comandoPedido.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show($"Pedido de {nombreCliente} marcado como entregado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                    return false;

                }
        }   
    }
}

