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
using System.Globalization;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormVentas : Form
    {
        public FormVentas()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            txtbox_PagoCombinado_Efectivo.TextChanged += (s, e) => ActualizaarFaltante();
            txtbox_PagoCombinado_Transferencia.TextChanged += (s, e) => ActualizaarFaltante();



        }

        private decimal totalActual = 0;
        private readonly CultureInfo culturaAR = new CultureInfo("es-AR");
        private bool modoModificacion = false;
        private int idVentaAModificar = 0;

        private void FormVentas_Load(object sender, EventArgs e)
        {

            radioButton_No_Metodo_Pago.Checked = true;
            EstadoRadioButton();
            CargarGrilla();

        }
        private void EstadoRadioButton()
        {
            if (radioButton_Si_Metodo_Pago.Checked)
            {
                txtbox_PagoCombinado_Efectivo.Enabled = true;
                txtbox_PagoCombinado_Transferencia.Enabled = true;
            }
            else if (radioButton_No_Metodo_Pago.Checked)
            {
                txtbox_PagoCombinado_Efectivo.Enabled = false;
                txtbox_PagoCombinado_Transferencia.Enabled = false;
                txtbox_PagoCombinado_Efectivo.Clear();
                txtbox_PagoCombinado_Transferencia.Clear();
            }
            ActualizaarFaltante();
        }

        private void radioButton_Si_Metodo_Pago_CheckedChanged(object sender, EventArgs e)
        {
            EstadoRadioButton();
        }

        private void radioButton_No_Metodo_Pago_CheckedChanged(object sender, EventArgs e)
        {
            EstadoRadioButton();
        }

        private void RegistrarVenta()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Por favor seleccione un pedido de la grilla");
                return;
            }
            string estado = dataGridView1.CurrentRow.Cells["Estado"].Value.ToString();
            if (estado == "Pagado")
            {

            }

            int idpedido = Convert.ToInt32(dataGridView1.CurrentRow.Cells["idPedido"].Value);
            int cantidad = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Cantidad"].Value);
            decimal total;

            try
            {
                total = CalcularTotal(idpedido);
            }

            catch (Exception ex)

            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                return;
            }

            if (total <= 0)
            {
                MessageBox.Show("El pedido no tiene un total valido para cobrar");
                return;
            }

            string metodo = "";
            decimal montoEfectivo = 0;
            decimal montoTransferencia = 0;
            int combinado = 0;

            if (radioButton_No_Metodo_Pago.Checked)
            {
                if (comboBox_Metodo_Pago.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione un metodo de pago.");
                    return;

                }
                metodo = comboBox_Metodo_Pago.Text;

                if (metodo == "Efectivo")
                {
                    montoEfectivo = total;
                }
                else if (metodo == "Transferencia")
                {
                    montoTransferencia = total;
                }
            }
            else
            {
                decimal efectivo;
                decimal transferencia;
                bool efectivoAsignado = decimal.TryParse(txtbox_PagoCombinado_Efectivo.Text, out efectivo);
                bool transferenciaAsignada = decimal.TryParse(txtbox_PagoCombinado_Transferencia.Text, out transferencia);

                if (!efectivoAsignado || !transferenciaAsignada)
                {
                    MessageBox.Show("Con pago combinado debe ingresar el monto de efectivo y el de transferencia");
                    return;
                }
                if (efectivo <= 0 || transferencia <= 0)
                {
                    MessageBox.Show("En un pago combinado, ambos montos deben ser mayores a cero");
                    return;
                }

                if (efectivo + transferencia != total)
                {
                    MessageBox.Show("Los montos ingresados deben sumar el total exacto de la venta calculada");
                    return;
                }

                metodo = "Combinado";
                combinado = 1;
                montoEfectivo = efectivo;
                montoTransferencia = transferencia;
            }

            try
            {
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consulta = @"INSERT INTO Ventas
                    (""Cantidad_(Stock)"", idPedidos, Metodo_De_Pago, Pago_Combinado, Estado,
                     FechaVenta, MontoEfectivo, MontoTransferencia, Ganancia)
                     VALUES
                     (@cantidad, @idPedido, @metodo, @combinado, 1,
                      @fecha, @efectivo, @transferencia, 0)";

                    using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@cantidad", cantidad);
                        comando.Parameters.AddWithValue("@idPedido", idpedido);
                        comando.Parameters.AddWithValue("@metodo", metodo);
                        comando.Parameters.AddWithValue("@combinado", combinado);
                        comando.Parameters.AddWithValue("@fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        comando.Parameters.AddWithValue("@efectivo", montoEfectivo);
                        comando.Parameters.AddWithValue("@transferencia", montoTransferencia);
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                return;
            }
            MessageBox.Show("Venta registrada correctamente");
            comboBox_Metodo_Pago.SelectedIndex = -1;
            txtbox_PagoCombinado_Efectivo.Clear();
            txtbox_PagoCombinado_Transferencia.Clear();
            radioButton_No_Metodo_Pago.Checked = true;
            CargarGrilla();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (modoModificacion)
            {
                return;
            }
            if (dataGridView1.CurrentRow == null)
            {
                return;

            }
            int idPedido = Convert.ToInt32(dataGridView1.CurrentRow.Cells["idPedido"].Value);
            try
            {
                totalActual = CalcularTotal(idPedido);
                txtbox_Total_Calculado.Text = totalActual.ToString("C0", culturaAR);
                ActualizaarFaltante();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
            
        }

        private decimal CalcularTotal(int idPedido)
        {
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"SELECT SUM (Cantidad * PrecioUnitario) FROM Detalle_Pedidos WHERE idPedido = @idPedido";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idPedido", idPedido);
                    object resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                    {
                        return 0;
                    }
                    return Convert.ToDecimal(resultado);
                }
            }
        }
        private void CargarGrilla()
        {
            try
            {
                string consulta = @"SELECT v.idVenta, p.idPedido, strftime('%d/%m/%Y %H:%M',v.FechaVenta) AS FechaVenta,
                                   c.Nombre || ' ' || c.Apellido AS Cliente,
                                   v.MontoEfectivo, v.MontoTransferencia,
                                   (v.MontoEfectivo + v.MontoTransferencia) AS Total,
                                   v.Metodo_De_Pago, v.Pago_Combinado
                                   FROM Ventas v
                                   JOIN Pedidos p ON v.idPedidos = p.idPedido
                                   JOIN Clientes c ON p.idCliente = c.idCliente WHERE v.Estado = 1 AND p.Estado <>'Entregado' ORDER BY v.FechaVenta DESC;";
                CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView2, consulta);
                dataGridView2.Columns["idVenta"].Visible = false;
                dataGridView2.Columns["idPedido"].Visible = false;
                dataGridView2.Columns["Pago_Combinado"].Visible = false; 
                dataGridView2.Columns["MontoEfectivo"].DefaultCellStyle.Format = "C0";
                dataGridView2.Columns["MontoTransferencia"].DefaultCellStyle.Format = "C0";
                dataGridView2.Columns["Total"].DefaultCellStyle.Format = "C0";
                dataGridView2.Columns["Metodo_De_Pago"].HeaderText = "Método de pago";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }

            try
            {
                string consulta = @"SELECT p.idPedido, 
                            c.Nombre || ' ' || c.Apellido AS Cliente,
                            p.CantidadTotal AS Cantidad, 
                            GROUP_CONCAT(s.Nombre || '(' || dp.Cantidad || ')', ',') AS DetalleSabores,
                            p.Fecha, 
                            p.Estado
                     FROM Pedidos p
                     INNER JOIN Clientes c ON p.idCliente = c.idCliente
                     LEFT JOIN(SELECT idPedido, idSabor, SUM(Cantidad) AS Cantidad
                     FROM Detalle_Pedidos
                     GROUP BY idPedido, idSabor) dp ON p.idPedido = dp.idPedido
                     LEFT JOIN Sabores s ON dp.idSabor = s.idSabor
                     WHERE p.Estado<> 'Cancelado' AND NOT EXISTS (SELECT 1 FROM Ventas v WHERE v.idPedidos = p.idPedido AND v.Estado = 1)
                     GROUP BY p.idPedido, c.Nombre, c.Apellido, c.NumeroDeTelefono, p.CantidadTotal, p.Fecha, p.Estado
                     ORDER BY p.Fecha DESC";
                CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, consulta);
                dataGridView1.Columns["idPedido"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (modoModificacion)
            {
                ConfirmarModificacion();
            }
            else
            {
                RegistrarVenta();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una venta del historial de ventas");
                return;
            }
            int idVenta = Convert.ToInt32(dataGridView2.CurrentRow.Cells["idVenta"].Value);

            DialogResult respuesta = MessageBox.Show("¿Esta seguro que desea eliminar esta venta?. Esta acción descontará el dinero de la caja", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consulta = "UPDATE Ventas SET Estado = 0 WHERE idVenta = @idVenta";

                    using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@idVenta", idVenta);
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)

            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
            MessageBox.Show("Venta eliminada correctamente");
            CargarGrilla();
        }

        private void button_ModificarVenta_Click(object sender, EventArgs e)
        {
            IniciarModificacion();
        }

        private void IniciarModificacion()
        {

            //Tenes que hacer que cargue los datos: si es combinado, en el apartado de pago combinado se cargue. Si pones que no haces el pago combiando se vacia el apartado de pago combinado (obvio pide que el combobx tenga algo seleccionado) y listo (se guarda).
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Por favor seleccione una venta del historial para modificar");
                return;
            }

            idVentaAModificar = Convert.ToInt32(dataGridView2.CurrentRow.Cells["idVenta"].Value);
            modoModificacion = true;
            button1.Text = "Confirmar Modificación";
            tabControl1.SelectedIndex = 0;
            dataGridView1.ClearSelection();
            int idPedido = Convert.ToInt32(dataGridView2.CurrentRow.Cells["idPedido"].Value);

            try
            {
                totalActual = CalcularTotal(idPedido);
                txtbox_Total_Calculado.Text = totalActual.ToString("C0");
                ActualizaarFaltante();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                return;
            }


        }
        private void ConfirmarModificacion()
        {
            string metodo = "";
            decimal montoEfectivo = 0;
            decimal montoTransferencia = 0;
            int combinado = 0;

            if (radioButton_No_Metodo_Pago.Checked)
            {
                if (comboBox_Metodo_Pago.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione un metodo de pago");
                    return;
                }
                metodo = comboBox_Metodo_Pago.Text;

                if (metodo == "Efectivo")
                {
                    montoEfectivo = totalActual;
                }
                else if (metodo == "Transferencia")
                {
                    montoTransferencia = totalActual;
                }
            }
            else
            {
                decimal efectivo;
                decimal transferencia;
                bool efectivoAsignado = decimal.TryParse(txtbox_PagoCombinado_Efectivo.Text, out efectivo);
                bool transferenciaAsignada = decimal.TryParse(txtbox_PagoCombinado_Transferencia.Text, out transferencia);
                if (!efectivoAsignado || !transferenciaAsignada)
                {
                    MessageBox.Show("Con pago combinado debe ingresarel monto de efectivo y el de trasnferencia.");
                    return;
                }
                if (efectivo <= 0 || transferencia <= 0)
                {
                    MessageBox.Show("En un pago combinado, ambos montos deben ser mayor a cero");
                    return;
                }
                if (efectivo + transferencia != totalActual)
                {
                    MessageBox.Show("Los montos ingresados deben sumar el total exacto de la venta calculada");
                    return;
                }
                metodo = "Combinado";
                combinado = 1;
                montoEfectivo = efectivo;
                montoTransferencia = transferencia;
            }
                DialogResult respuesta = MessageBox.Show("¿Esta seguro que desea modificar el metodo de pago de esta venta?", "Confirmar Modificación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes)
                {
                    return;
                }

                try
                {
                    using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                    {
                        string consulta = @"UPDATE Ventas SET 
                                Metodo_De_Pago = @metodo, 
                                Pago_Combinado = @combinado,
                                MontoEfectivo = @efectivo, 
                                MontoTransferencia = @transferencia
                                WHERE idVenta = @idVenta";

                        using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("@metodo", metodo);
                            comando.Parameters.AddWithValue("@combinado", combinado);
                            comando.Parameters.AddWithValue("@efectivo", montoEfectivo);
                            comando.Parameters.AddWithValue("@transferencia", montoTransferencia);
                            comando.Parameters.AddWithValue("@idVenta", idVentaAModificar);
                            comando.ExecuteNonQuery();
                        }

                    }
                    MessageBox.Show("Venta modificada correctamente");
                    modoModificacion = false;
                    button1.Text = "Confirmar Cobro";
                    idVentaAModificar = 0;
                    comboBox_Metodo_Pago.SelectedIndex = -1;
                    txtbox_PagoCombinado_Efectivo.Clear();
                    txtbox_PagoCombinado_Transferencia.Clear();
                    radioButton_No_Metodo_Pago.Checked = true;
                    CargarGrilla();
                    tabControl1.SelectedIndex = 1;

                }
                catch (Exception ex)

                {
                    MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
                }

            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            CodigoRepetitivoSolucion.LimpiarCampos(this);
            comboBox_Metodo_Pago.SelectedIndex = -1;
            radioButton_No_Metodo_Pago.Checked = true;
            if (modoModificacion)
            {
                modoModificacion = false;
                idVentaAModificar = 0;
                button1.Text = "Confirmar Cobro";
                tabControl1.SelectedIndex = 1;
                MessageBox.Show("Se cancelo la modificación de la venta");
            }
        }

        private void ActualizaarFaltante()  
        {
            if (!radioButton_Si_Metodo_Pago.Checked) 
            {
                lbl_EstadoCombinado.Text = "";
                return;
            }

            decimal.TryParse(txtbox_PagoCombinado_Efectivo.Text, NumberStyles.Number, culturaAR, out decimal efectivo);
            decimal.TryParse(txtbox_PagoCombinado_Transferencia.Text,NumberStyles.Number,culturaAR, out decimal transferencia);

            decimal diferencia = totalActual - (efectivo + transferencia);
            if (diferencia > 0)
            {
                lbl_EstadoCombinado.Text = $"Faltan {diferencia.ToString("C0", culturaAR)}";
            }
            else if (diferencia == 0)
            {
                lbl_EstadoCombinado.Text = $"Monto completo";
            }
            else 
            {
                lbl_EstadoCombinado.Text = $"Se pasó por {Math.Abs(diferencia).ToString("C0", culturaAR)}";
            }

        } 

        private void button6_Click(object sender, EventArgs e)
        {
            if (CodigoRepetitivoSolucion.MarcarPedidoComoEntregado(dataGridView2))
            {
                CargarGrilla();
            }
        }
    }

    
}

