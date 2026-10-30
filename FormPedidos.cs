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
            dataGridView_Carrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_Pedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



        }
        private ClientesModulo clientes = new ClientesModulo();
        private int idPedidoEnEdicion = 0;
        private bool cargandoPedidoParaEditar = false;
        private void FormPedidos_Load(object sender, EventArgs e)
        {
            cargarSaboresEnComboBox();
            CargarPedidosEnGrilla();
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
            if (dataGridView_Carrito.Rows.Count == 0 || (dataGridView_Carrito.Rows.Count == 1 && dataGridView_Carrito.Rows[0].IsNewRow))
            {
                MessageBox.Show("El carrito de compras esta vacio. Debe agregar al menos un sabor", "Carrito Vacio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SumarCarrito() != numericUpDown_CantidadTotal.Value)
            {
                MessageBox.Show("El carrito debe tener la cantidad correspondiente al stock general");
                return;
            }
            try
            {
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                using (SQLiteTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int idCliente = idClienteEncontrado;
                        if (idCliente == 0)
                        {
                            idCliente = clientes.RegistrarYObtenerId(txtbox_Nombre.Text, txtbox_Apellido.Text, txtbox_NumeroTClienteRegistrarPedidos.Text, txtbox_Direccion.Text, conexion, transaccion);
                        }

                        string consultapedido = "INSERT INTO Pedidos (idCliente,CantidadTotal,Fecha, Estado) VALUES (@idCliente, @cantidadTotal,datetime ('now','localtime'), 'Pendiente'); SELECT last_insert_rowid();";
                        long idpedido;
                        using (SQLiteCommand cmdPedido = new SQLiteCommand(consultapedido, conexion, transaccion))
                        {
                            cmdPedido.Parameters.AddWithValue("@idCliente", idCliente);
                            cmdPedido.Parameters.AddWithValue("@cantidadTotal", (int)numericUpDown_CantidadTotal.Value);
                            cmdPedido.Parameters.AddWithValue("@totalGeneral", CalcularTotalGeneral());
                            idpedido = (long)cmdPedido.ExecuteScalar();
                        }

                        foreach (DataGridViewRow row in dataGridView_Carrito.Rows)
                        {
                            if (row.IsNewRow) continue;
                            int idSabor = Convert.ToInt32(row.Cells[0].Value);
                            int cantidadSabor = Convert.ToInt32(row.Cells[2].Value);
                            decimal precioUnitario = Convert.ToDecimal(row.Cells[3].Value);

                            string consultadetalle = "INSERT INTO Detalle_Pedidos (idPedido,idSabor,Cantidad,PrecioUnitario) VALUES(@idPedido,@idSabor,@cantidad,@precioUnitario)";
                            using (SQLiteCommand cmdDetalle = new SQLiteCommand(consultadetalle, conexion, transaccion))
                            {
                                cmdDetalle.Parameters.AddWithValue("@idPedido", idpedido);
                                cmdDetalle.Parameters.AddWithValue("@idSabor", idSabor);
                                cmdDetalle.Parameters.AddWithValue("@cantidad", cantidadSabor);
                                cmdDetalle.Parameters.AddWithValue("@precioUnitario", precioUnitario);
                                cmdDetalle.ExecuteNonQuery();
                            }
                            string consultaStock = "UPDATE Sabores SET Stock = Stock - @cantidad WHERE idSabor = @idSabor";
                            using (SQLiteCommand cmdStock = new SQLiteCommand(consultaStock, conexion, transaccion))
                            {
                                cmdStock.Parameters.AddWithValue("@cantidad", cantidadSabor);
                                cmdStock.Parameters.AddWithValue("@idSabor", idSabor);
                                cmdStock.ExecuteNonQuery();
                            }

                        }
                        transaccion.Commit();

                        dataGridView_Carrito.Rows.Clear();
                        numericUpDown_CantidadTotal.Value = 0;

                        numericUpDown_CantidadTotal.Enabled = true;
                        button_1DocenaRapido.Enabled = true;
                        button_MediaDocena.Enabled = true;
                        lbl_EstadoActualCantidadEmpanada.Text = "Seleccione cantidad total";
                        idClienteEncontrado = 0;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
                MessageBox.Show("Pedido registrado exitosamente", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CodigoRepetitivoSolucion.LimpiarCampos(this);
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_NumeroTClienteRegistrarPedidos, "Numero de telefono", false);
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Nombre, "Nombre", false);
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Direccion, "Dirección", false);
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Apellido, "Apellido", false);
                CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_FiltrarTelefonoPedidos, "Buscar por Teléfono...", false);
                dataGridView_Carrito.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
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

        }

        private void cargarSaboresEnComboBox()
        {
            using (SQLiteConnection sqlcon = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT idSabor, Nombre,CostoUnitarioEmpanadas FROM Sabores WHERE Stock > 0 ORDER BY Nombre";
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
            if (comboBox_Sabores.SelectedValue != null && int.TryParse(comboBox_Sabores.SelectedValue.ToString(), out int idSabor))
            {

                if (ObtenerStockGeneral(int.Parse(comboBox_Sabores.SelectedValue.ToString())) < 0)
                {
                    MessageBox.Show("La cantidad solicitada excede el stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
            if (comboBox_Sabores.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione un sabor antes de agregarlo a la lista.", "Sabor no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)numericUpDown_CantidadSabores.Value;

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
            if (numericUpDown_CantidadTotal.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que cero.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SumarCarrito() + cantidad > numericUpDown_CantidadTotal.Value)
            {
                MessageBox.Show("La cantidad solicitada excede el límite total.", "Límite excedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rowSelected = (DataRowView)comboBox_Sabores.SelectedItem;
            decimal precioUnitario = Convert.ToDecimal(rowSelected["CostoUnitarioEmpanadas"]);
            decimal subtotal = cantidad * precioUnitario;


            dataGridView_Carrito.Rows.Add(comboBox_Sabores.SelectedValue, comboBox_Sabores.Text, cantidad, precioUnitario.ToString("N2"), subtotal.ToString("N2"));
            numericUpDown_CantidadTotal.Enabled = SumarCarrito() == 0;
            button_1DocenaRapido.Enabled = SumarCarrito() == 0;
            button_MediaDocena.Enabled = SumarCarrito() == 0;
            lbl_EstadoActualCantidadEmpanada.Text = $"Faltan {numericUpDown_CantidadTotal.Value - SumarCarrito()} empanadas";

        }
        private int SumarCarrito()
        {
            int total = 0;
            foreach (DataGridViewRow row in dataGridView_Carrito.Rows)
            {
                if (row.Cells[2].Value != null && int.TryParse(row.Cells[2].Value.ToString(), out int cantidad))
                {
                    total += cantidad;
                }
            }
            return total;
        }
        private int idClienteEncontrado = 0;
        private void txtbox_NumeroTClienteRegistrarPedidos_Leave(object sender, EventArgs e)
        {
            string telefono = txtbox_NumeroTClienteRegistrarPedidos.Text.Trim();
            if (telefono == "")
            {
                return;
            }
            if (string.IsNullOrEmpty(telefono) || telefono == "Numero de telefono")
            {
                return;

            }
            try
            {
                DataRow cliente = clientes.BuscarPorTelefono(telefono);
                if (cliente != null)
                {
                    idClienteEncontrado = Convert.ToInt32(cliente[0]);
                    txtbox_Nombre.ForeColor = Color.Black;
                    txtbox_Nombre.Text = cliente[1].ToString();
                    txtbox_Apellido.ForeColor = Color.Black;
                    txtbox_Apellido.Text = cliente[2].ToString();
                    txtbox_Direccion.ForeColor = Color.Black;
                    txtbox_Direccion.Text = cliente[3].ToString();


                    txtbox_Nombre.ReadOnly = true;
                    txtbox_Apellido.ReadOnly = true;
                    txtbox_Direccion.ReadOnly = true;

                    this.BeginInvoke((Action)(() =>
                    {
                        numericUpDown_CantidadTotal.Focus();
                    }));
                }
                else
                {
                    idClienteEncontrado = 0;
                    txtbox_Nombre.ReadOnly = false;
                    txtbox_Apellido.ReadOnly = false;
                    txtbox_Direccion.ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message} ");
            }
        }

        private decimal CalcularTotalGeneral()
        {
            decimal totalPlata = 0;
            foreach (DataGridViewRow row in dataGridView_Carrito.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[4].Value != null && decimal.TryParse(row.Cells[4].Value.ToString(), out decimal subtotal))
                {
                    totalPlata += subtotal;
                }
            }
            return totalPlata;
        }

        private void button_BorrarFila_Click(object sender, EventArgs e)
        {
            if (dataGridView_Carrito.SelectedRows.Count > 0)
            {
                DataGridViewRow filaseleccionada = dataGridView_Carrito.SelectedRows[0];
                if (!filaseleccionada.IsNewRow)
                {
                    dataGridView_Carrito.Rows.Remove(filaseleccionada);

                    numericUpDown_CantidadTotal.Enabled = SumarCarrito() == 0;
                    button_1DocenaRapido.Enabled = SumarCarrito() == 0;
                    button_MediaDocena.Enabled = SumarCarrito() == 0;

                    if (numericUpDown_CantidadTotal.Value > 0)
                    {
                        lbl_EstadoActualCantidadEmpanada.Text = $"Faltan {numericUpDown_CantidadTotal.Value - SumarCarrito()}";
                    }

                    else
                    {
                        lbl_EstadoActualCantidadEmpanada.Text = "Seleccione cantidad total";
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, seleccione una fila del carrito para eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void button_ModificarPedido_Click(object sender, EventArgs e)
        {
            if (dataGridView_Pedidos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un pedido de la grilla.");
                return;
            }
            int idPedido = Convert.ToInt32(dataGridView_Pedidos.CurrentRow.Cells["idPedido"].Value);

            try
            {
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consulta = @"SELECT d.idSabor,s.Nombre,d.Cantidad,s.CostoUnitarioEmpanadas AS PrecioActual 
                                      FROM Detalle_Pedidos d INNER JOIN Sabores s ON s.idSabor = d.idSabor WHERE d.idPedido = @idPedido ORDER BY s.Nombre;";
                    using (SQLiteCommand cmd = new SQLiteCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idPedido", idPedido);

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            dataGridView_Carrito.Rows.Clear();
                            cargandoPedidoParaEditar = true;

                            numericUpDown_CantidadTotal.Value = Convert.ToDecimal(dataGridView_Pedidos.CurrentRow.Cells["Cantidad"].Value);

                            while (reader.Read())
                            {
                                int idSabor = Convert.ToInt32(reader["idSabor"]);
                                string nombre = reader["Nombre"].ToString();
                                int cantidad = Convert.ToInt32(reader["Cantidad"]);
                                decimal precio = Convert.ToDecimal(reader["PrecioActual"]);
                                decimal subtotal = cantidad * precio;

                                dataGridView_Carrito.Rows.Add(idSabor, nombre, cantidad, precio.ToString("N2"), subtotal.ToString("N2"));

                            }
                        }
                    }
                }
                idPedidoEnEdicion = idPedido;
                cargandoPedidoParaEditar = false;

                bool carritoVacio = SumarCarrito() == 0;
                numericUpDown_CantidadTotal.Enabled = carritoVacio;
                button_1DocenaRapido.Enabled = carritoVacio;
                button_MediaDocena.Enabled = carritoVacio;
                lbl_EstadoActualCantidadEmpanada.Text = $"Faltan {numericUpDown_CantidadTotal.Value - SumarCarrito()} empanadas";

                MessageBox.Show("Pedido cargado. Se puede modificar sus sabores o la cantidad total");
            }

            catch(Exception ex)
            {
                cargandoPedidoParaEditar = false;
                MessageBox.Show($"No se pudo cargar el pedido: {ex.Message}");
            }

        }
    


        private void CargarPedidosEnGrilla() 
        {
            string consulta = @"SELECT p.idPedido, 
                            c.Nombre || ' ' || c.Apellido AS Cliente, 
                            p.CantidadTotal AS Cantidad, 
                            GROUP_CONCAT(s.Nombre || '(' || dp.Cantidad || ')', ',') AS DetalleSabores, 
                            p.Fecha, 
                            p.Estado 
                     FROM Pedidos p 
                     INNER JOIN Clientes c ON p.idCliente = c.idCliente 
                     LEFT JOIN Detalle_Pedidos dp ON p.idPedido = dp.idPedido 
                     LEFT JOIN Sabores s ON dp.idSabor = s.idSabor 
                     GROUP BY p.idPedido, c.Nombre, c.Apellido, c.NumeroDeTelefono, p.CantidadTotal, p.Fecha, p.Estado 
                     ORDER BY p.Fecha DESC";
            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView_Pedidos, consulta);
            dataGridView_Pedidos.Columns["idPedido"].Visible = false;

        }
    }
}


