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
            if (idPedidoEnEdicion != 0)
            {
                GuardarModificacionPedido();
                return;
            }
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
                CargarPedidosEnGrilla();
                txtbox_Nombre.ReadOnly = false;
                txtbox_Apellido.ReadOnly = false;
                txtbox_Direccion.ReadOnly = false;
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

            int idSabor = Convert.ToInt32(comboBox_Sabores.SelectedValue);
            DataRowView filaseleccionada = (DataRowView)comboBox_Sabores.SelectedItem;
            decimal precioUnitario = Convert.ToDecimal(filaseleccionada["CostoUnitarioEmpanadas"]);
            DataGridViewRow filaExistente = null;

            foreach (DataGridViewRow fila in dataGridView_Carrito.Rows)
            {
                if (!fila.IsNewRow && Convert.ToInt32(fila.Cells[0].Value) == idSabor)
                {
                    filaExistente = fila;
                    break;
                }

            }
            int yaEnCarrito = filaExistente == null ? 0 : Convert.ToInt32(filaExistente.Cells[2].Value);
            if (idPedidoEnEdicion == 0 && yaEnCarrito + cantidad > ObtenerStock(idSabor))
            {
                MessageBox.Show("La cantidad solicitada excede el stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (filaExistente != null)
            {
                int nuevaCantidad = yaEnCarrito + cantidad;
                filaExistente.Cells[2].Value = nuevaCantidad;
                filaExistente.Cells[4].Value = (nuevaCantidad * precioUnitario).ToString("N2");
            }
            else
            {
                dataGridView_Carrito.Rows.Add(idSabor, filaseleccionada["Nombre"], cantidad, precioUnitario.ToString("N2"), (cantidad * precioUnitario).ToString("N2"));
            }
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
            //Cambiar, tenes que hacer la baja logica no una eliminación. 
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

            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())

            {
                string consulta = "SELECT Stock FROM Sabores WHERE idSabor = @idSabor";
                using (SQLiteCommand cmd = new SQLiteCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idSabor", comboBox_Sabores.SelectedValue);
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int stock))
                    {
                        // Actualizar la etiqueta con el stock disponible
                        lbl_EstadoActualCantidadEmpanada.Text = $"Stock disponible: {stock}";
                    }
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
                    string consulta = @"SELECT d.idSabor, s.Nombre, SUM(d.Cantidad) AS Cantidad, s.CostoUnitarioEmpanadas AS PrecioActual
                    FROM Detalle_Pedidos d
                    INNER JOIN Sabores s ON s.idSabor = d.idSabor
                    WHERE d.idPedido = @idPedido
                    GROUP BY d.idSabor, s.Nombre, s.CostoUnitarioEmpanadas
                    ORDER BY s.Nombre;";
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
                tabControl1.SelectedIndex = 0;
                MessageBox.Show("Pedido cargado. Se puede modificar sus sabores o la cantidad total");
            }

            catch (Exception ex)
            {
                cargandoPedidoParaEditar = false;
                MessageBox.Show($"No se pudo cargar el pedido: {ex.Message}");
            }

        }

        private void GuardarModificacionPedido()
        {
            if (numericUpDown_CantidadTotal.Value <= 0)
            {
                MessageBox.Show("La cantidad total del pedido debe ser mayor que cero.");
                return;
            }

            if (SumarCarrito() != numericUpDown_CantidadTotal.Value)
            {
                MessageBox.Show("La suma de las cantidades de los sabores no coincide con la cantidad total del pedido.");
                return;
            }

            try
            {

                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                using (SQLiteTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        string consultaDevolverStock = @"
                                                    UPDATE Sabores
                                                        SET Stock = Stock + (
                                                            SELECT SUM(dp.Cantidad)
                                                            FROM Detalle_Pedidos dp
                                                            WHERE dp.idPedido = @idPedido
                                                              AND dp.idSabor = Sabores.idSabor
                                                        )
                                                        WHERE idSabor IN (
                                                            SELECT idSabor
                                                            FROM Detalle_Pedidos
                                                            WHERE idPedido = @idPedido
                                                        );";
                        using (SQLiteCommand cmdDevolverStock = new SQLiteCommand(consultaDevolverStock, conexion, transaccion))
                        {
                            cmdDevolverStock.Parameters.AddWithValue("@idPedido", idPedidoEnEdicion);
                            cmdDevolverStock.ExecuteNonQuery();
                        }
                        string consultaactualizarPedido = "UPDATE Pedidos SET CantidadTotal = @cantidadTotal WHERE idPedido = @idPedido";
                        using (SQLiteCommand cmdActualizarPedido = new SQLiteCommand(consultaactualizarPedido, conexion, transaccion))
                        {
                            cmdActualizarPedido.Parameters.AddWithValue("@cantidadTotal", (int)numericUpDown_CantidadTotal.Value);
                            cmdActualizarPedido.Parameters.AddWithValue("@idPedido", idPedidoEnEdicion);
                            cmdActualizarPedido.ExecuteNonQuery();
                        }

                        string consultaEliminarDetalle = "DELETE FROM Detalle_Pedidos WHERE idPedido = @idPedido";
                        using (SQLiteCommand cmdEliminarDetalle = new SQLiteCommand(consultaEliminarDetalle, conexion, transaccion))
                        {
                            cmdEliminarDetalle.Parameters.AddWithValue("@idPedido", idPedidoEnEdicion);
                            cmdEliminarDetalle.ExecuteNonQuery();
                        }
                        foreach (DataGridViewRow row in dataGridView_Carrito.Rows)
                        {
                            if (row.IsNewRow) continue;
                            int idSabor = Convert.ToInt32(row.Cells[0].Value);
                            int cantidadSabor = Convert.ToInt32(row.Cells[2].Value);
                            decimal precioUnitario;
                            string consultaPrecio = "SELECT CostoUnitarioEmpanadas FROM Sabores WHERE idSabor = @idSabor";
                            using (SQLiteCommand cmdPrecio = new SQLiteCommand(consultaPrecio, conexion, transaccion))
                            {
                                cmdPrecio.Parameters.AddWithValue("@idSabor", idSabor);
                                object resultado = cmdPrecio.ExecuteScalar();
                                if (resultado != null && decimal.TryParse(resultado.ToString(), out decimal precio))
                                {
                                    precioUnitario = precio;
                                }
                                else
                                {
                                    throw new Exception("No se pudo obtener el precio unitario del sabor.");
                                }
                            }
                            string consultaStock = "UPDATE Sabores SET Stock = Stock - @cantidad WHERE idSabor = @idSabor AND Stock >= @cantidad";
                            using (SQLiteCommand cmdStock = new SQLiteCommand(consultaStock, conexion, transaccion))
                            {
                                cmdStock.Parameters.AddWithValue("@cantidad", cantidadSabor);
                                cmdStock.Parameters.AddWithValue("@idSabor", idSabor);
                                if (cmdStock.ExecuteNonQuery() == 0)
                                {
                                    throw new Exception("No hay suficiente stock para el sabor seleccionado.");
                                }


                                string consultaInsertarDetalle = "INSERT INTO Detalle_Pedidos (idPedido,idSabor,Cantidad,PrecioUnitario) VALUES(@idPedido,@idSabor,@cantidad,@precioUnitario)";
                                using (SQLiteCommand cmdInsertarDetalle = new SQLiteCommand(consultaInsertarDetalle, conexion, transaccion))
                                {
                                    cmdInsertarDetalle.Parameters.AddWithValue("@idPedido", idPedidoEnEdicion);
                                    cmdInsertarDetalle.Parameters.AddWithValue("@idSabor", idSabor);
                                    cmdInsertarDetalle.Parameters.AddWithValue("@cantidad", cantidadSabor);
                                    cmdInsertarDetalle.Parameters.AddWithValue("@precioUnitario", precioUnitario);
                                    cmdInsertarDetalle.ExecuteNonQuery();
                                }

                            }
                        }
                        transaccion.Commit();
                    }

                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }

                }

                idPedidoEnEdicion = 0;
                dataGridView_Carrito.Rows.Clear();
                numericUpDown_CantidadTotal.Enabled = true;
                button_1DocenaRapido.Enabled = true;
                button_MediaDocena.Enabled = true;
                numericUpDown_CantidadTotal.Value = 0;
                CargarPedidosEnGrilla();

                cargarSaboresEnComboBox();

                MessageBox.Show("Pedido modificado exitosamente.", "Modificación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarPedidosEnGrilla();

            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la modificación del pedido: {ex.Message}");
                return;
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
                     LEFT JOIN (SELECT idPedido, idSabor, SUM(Cantidad) AS Cantidad
                     FROM Detalle_Pedidos
                     GROUP BY idPedido, idSabor) dp ON p.idPedido = dp.idPedido
                     LEFT JOIN Sabores s ON dp.idSabor = s.idSabor 
                     WHERE p.Estado <> 'Cancelado'
                     GROUP BY p.idPedido, c.Nombre, c.Apellido, c.NumeroDeTelefono, p.CantidadTotal, p.Fecha, p.Estado 
                     ORDER BY p.Fecha DESC";
            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView_Pedidos, consulta);
            dataGridView_Pedidos.Columns["idPedido"].Visible = false;

        }

        private void button_CancelarPedido_Click(object sender, EventArgs e)
        {
            if (dataGridView_Pedidos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un pedido de la grilla.");
                return;
            }
            int idPedido = Convert.ToInt32(dataGridView_Pedidos.CurrentRow.Cells["idPedido"].Value);
            DialogResult result = MessageBox.Show("¿Está seguro de que desea cancelar este pedido?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                    using (SQLiteTransaction transaccion = conexion.BeginTransaction())
                    {
                        try
                        {
                            string consultaCancelar = @"UPDATE Pedidos SET Estado = 'Cancelado' WHERE idPedido = @idPedido AND Estado = 'Pendiente';";
                            using (SQLiteCommand cmdCancelar = new SQLiteCommand(consultaCancelar, conexion, transaccion))
                            {
                                cmdCancelar.Parameters.AddWithValue("@idPedido", idPedido);
                                int filasAfectadas = cmdCancelar.ExecuteNonQuery();
                                if (filasAfectadas == 0)
                                {
                                    throw new Exception("El pedido no se pudo cancelar. Puede que ya esté cancelado o entregado.");
                                }
                            }
                            string consultaDevolverStock = @"
                                                    UPDATE Sabores
                                                        SET Stock = Stock + (
                                                            SELECT SUM(dp.Cantidad)
                                                            FROM Detalle_Pedidos dp
                                                            WHERE dp.idPedido = @idPedido
                                                              AND dp.idSabor = Sabores.idSabor
                                                        )
                                                        WHERE idSabor IN (
                                                            SELECT idSabor
                                                            FROM Detalle_Pedidos
                                                            WHERE idPedido = @idPedido
                                                        );";
                            using (SQLiteCommand cmdDevolverStock = new SQLiteCommand(consultaDevolverStock, conexion, transaccion))
                            {
                                cmdDevolverStock.Parameters.AddWithValue("@idPedido", idPedido);
                                cmdDevolverStock.ExecuteNonQuery();
                            }
                            transaccion.Commit();

                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                    cargarSaboresEnComboBox();
                    CargarPedidosEnGrilla();
                    MessageBox.Show("Pedido cancelado exitosamente.", "Cancelación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cancelar el pedido: {ex.Message}");
                }
            }
        }

        private void button_BuscarGestionP_Click(object sender, EventArgs e)
        { 

            try
            {
                string sql = @"SELECT p.idPedido, 
                            c.Nombre || ' ' || c.Apellido AS Cliente, 
                            p.CantidadTotal AS Cantidad, 
                            GROUP_CONCAT(s.Nombre || '(' || dp.Cantidad || ')', ',') AS DetalleSabores, 
                            p.Fecha, 
                            p.Estado 
                     FROM Pedidos p 
                     INNER JOIN Clientes c ON p.idCliente = c.idCliente 
                     LEFT JOIN (SELECT idPedido, idSabor, SUM(Cantidad) AS Cantidad
                     FROM Detalle_Pedidos
                     GROUP BY idPedido, idSabor) dp ON p.idPedido = dp.idPedido
                     LEFT JOIN Sabores s ON dp.idSabor = s.idSabor 
                     WHERE (@telefono = '' OR c.NumeroDeTelefono LIKE '%' || @telefono || '%') AND p.Estado <> 'Cancelado'
                     GROUP BY p.idPedido, c.Nombre, c.Apellido, c.NumeroDeTelefono, p.CantidadTotal, p.Fecha, p.Estado 
                     ORDER BY p.Fecha DESC";
                string filtro = txtbox_FiltrarTelefonoPedidos.Text.Trim();
                if (filtro == "Buscar por Teléfono...")
                {
                    filtro = "";
                }
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@telefono", filtro);
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView_Pedidos.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar pedidos: {ex.Message}");
            }
        }

        private void button_Limpiar_Click(object sender, EventArgs e)
        {
            idPedidoEnEdicion = 0;
            idClienteEncontrado = 0;
            txtbox_Nombre.ReadOnly = false;
            txtbox_Apellido.ReadOnly = false;
            txtbox_Direccion.ReadOnly = false;
            numericUpDown_CantidadTotal.Value = 0;
            lbl_EstadoActualCantidadEmpanada.Text = "Seleccione cantidad total";
            CodigoRepetitivoSolucion.LimpiarCampos(this);
            dataGridView_Carrito.Rows.Clear();
            numericUpDown_CantidadTotal.Enabled = true;
            button_1DocenaRapido.Enabled = true;
            button_MediaDocena.Enabled = true;
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_NumeroTClienteRegistrarPedidos, "Numero de telefono", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Nombre, "Nombre", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Direccion, "Dirección", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_Apellido, "Apellido", false);
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_FiltrarTelefonoPedidos, "Buscar por Teléfono...", false);
        }
    }
}
    


