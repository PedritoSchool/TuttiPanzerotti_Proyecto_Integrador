using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Data.SQLite;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormReporte_Y_Estadistica : Form
    {
        public FormReporte_Y_Estadistica()
        {
            InitializeComponent();
            dataGridView_FechaHisVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridView_FechaHisVenta.DefaultCellStyle.Font = new Font("Segoe IU", 8.5f);
            dataGridView_FechaHisVenta.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe IU", 8.5f, FontStyle.Bold);
            dataGridView_FechaHisVenta.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView_FechaHisVenta.RowHeadersVisible = false;
            dataGridView_FechaHisVenta.AllowUserToAddRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.ScrollBars = ScrollBars.None;
            dataGridView2.DefaultCellStyle.Font = new Font("Segoe UI", 15f, FontStyle.Regular);
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dataGridView2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            this.Shown += (s, ev) => GrillaRankings();



        }

        private void button_Reporte_PDF_Click(object sender, EventArgs e)
        {
            try
            {
                int mes = dateTimePicker_PDF_Fecha.Value.Month;
                int anio = dateTimePicker_PDF_Fecha.Value.Year;

                decimal[] efectivoSemanal = new decimal[6];
                decimal[] transferenciaSemanal = new decimal[6];

                int offset = ((int)new DateTime(anio, mes, 1).DayOfWeek + 6) % 7;

                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consultaDiaria = @"
                                             SELECT CAST(strftime('%d', FechaVenta) AS INTEGER) AS Dia,
                                               IFNULL(SUM(MontoEfectivo), 0)      AS Efectivo,
                                               IFNULL(SUM(MontoTransferencia), 0) AS Transferencia
                                                FROM Ventas
                                                WHERE strftime('%m', FechaVenta) = @mes
                                                AND strftime('%Y', FechaVenta) = @anio
                                                AND Estado = 1
                                                GROUP BY Dia;";

                    using (SQLiteCommand cmd = new SQLiteCommand(consultaDiaria, conexion))
                    {
                        cmd.Parameters.AddWithValue("@mes", mes.ToString("00"));
                        cmd.Parameters.AddWithValue("@anio", anio.ToString());

                        using (SQLiteDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                int dia = Convert.ToInt32(rd["Dia"]);
                                int semana = (dia - 1 + offset) / 7;
                                efectivoSemanal[semana] += Convert.ToDecimal(rd["Efectivo"]);
                                transferenciaSemanal[semana] += Convert.ToDecimal(rd["Transferencia"]);
                            }
                        }
                    }



                }
                if (efectivoSemanal.Sum() == 0 && transferenciaSemanal.Sum() == 0) 
                {
                    MessageBox.Show($"No hay ventas registradas activas para el período {mes:00}/{anio}","Sin Datos",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    return;
                }
                string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string nombreBase = $"Reporte_Mensual_{mes:00}_{anio}";
                string rutaArchivo = System.IO.Path.Combine(escritorio, $"{nombreBase}.pdf");
                int contador = 1;
                while (System.IO.File.Exists(rutaArchivo)) 
                {
                    rutaArchivo = System.IO.Path.Combine(escritorio, $"{nombreBase} ({contador}).pdf");
                    contador++;
                }
                var reporte = new ReporteMensual(efectivoSemanal,transferenciaSemanal,mes,anio);

                reporte.GeneratePdf(rutaArchivo);
                MessageBox.Show($"Reporte mensual ({mes:00}/{anio}) generado con éxito en el escritorio", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(rutaArchivo);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error al guardar el reporte: {ex.Message}","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
                
            }

        private void button_ConsultarHistorialF_Click(object sender, EventArgs e)
        {
            try
            {
                string fechaBuscada = dateTimePicker_FechaVenta.Value.ToString("yyyy-MM-dd");

                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    string consultaVentaFecha = @"
                                                SELECT 
                                                v.idVenta AS 'N°',
                                                strftime('%H:%M', v.FechaVenta) AS 'Hora',
                                                c.Nombre || ' ' || c.Apellido AS 'Cliente',
                                                p.Estado AS 'Estado',
                                                v.Metodo_De_Pago AS 'Pago',
                                                v.MontoEfectivo AS 'Efectivo',
                                                v.MontoTransferencia AS 'Transf.',
                                                (v.MontoEfectivo + v.MontoTransferencia) AS 'Total'
                                                FROM Ventas v
                                                INNER JOIN Pedidos p ON v.idPedidos = p.idPedido
                                                INNER JOIN Clientes c ON p.idCliente = c.idCliente
                                                WHERE date(v.FechaVenta) = @fecha AND v.Estado = 1
                                                ORDER BY v.idVenta DESC;";


                    using (SQLiteCommand comando = new SQLiteCommand(consultaVentaFecha, conexion))
                    {
                        comando.Parameters.AddWithValue("@fecha", fechaBuscada);
                        SQLiteDataAdapter adaptador = new SQLiteDataAdapter(comando);
                        DataTable tablaventas = new DataTable();
                        adaptador.Fill(tablaventas);
                        if (tablaventas.Rows.Count == 0)
                        {
                            dataGridView_FechaHisVenta.DataSource = null;
                            MessageBox.Show("No hay ventas registradas para la fecha seleccionada", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        dataGridView_FechaHisVenta.DataSource = tablaventas;
                        MessageBox.Show("Consulta de dia realizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message} ");

            }
        }
        private void GrillaRankings() 
        {
            string consultaRankings = @"SELECT * FROM (
        SELECT 
            'Sabor más vendido' AS 'Ranking',
            s.Nombre AS 'Detalle',
            SUM(dp.Cantidad) || ' unid.' AS 'Cantidad / Frecuencia',
            '$ ' || printf('%.2f', SUM(dp.Cantidad * s.CostoUnitarioEmpanadas)) AS 'Monto Total'
        FROM Detalle_Pedidos dp
        INNER JOIN Sabores s ON dp.idSabor = s.idSabor
        INNER JOIN Pedidos p ON dp.idPedido = p.idPedido
        INNER JOIN Ventas v ON p.idPedido = v.idPedidos
        WHERE v.Estado = 1
        GROUP BY s.idSabor, s.Nombre
        ORDER BY SUM(dp.Cantidad) DESC
        LIMIT 1
    )

    UNION ALL

    SELECT * FROM (
        SELECT 
            'Cliente frecuente' AS 'Ranking',
            c.Apellido || ', ' || c.Nombre AS 'Detalle',
            COUNT(v.idVenta) || ' compras' AS 'Cantidad / Frecuencia',
            '$ ' || printf('%.2f', SUM(v.MontoEfectivo + v.MontoTransferencia)) AS 'Monto Total'
        FROM Ventas v
        INNER JOIN Pedidos p ON v.idPedidos = p.idPedido
        INNER JOIN Clientes c ON p.idCliente = c.idCliente
        WHERE c.Estado <> 'Inactivo' AND v.Estado = 1
        GROUP BY c.idCliente, c.Nombre, c.Apellido
        ORDER BY COUNT(v.idVenta) DESC, SUM(v.MontoEfectivo + v.MontoTransferencia) DESC
        LIMIT 1
    )

    UNION ALL

    SELECT * FROM (
        SELECT 
            'Volumen de ventas' AS 'Ranking',
            strftime('%d/%m/%Y', v.FechaVenta) AS 'Detalle',
            COUNT(v.idVenta) || ' ventas' AS 'Cantidad / Frecuencia',
            '$ ' || printf('%.2f', SUM(v.MontoEfectivo + v.MontoTransferencia)) AS 'Monto Total'
        FROM Ventas v
        WHERE v.Estado = 1
        GROUP BY date(v.FechaVenta)
        ORDER BY SUM(v.MontoEfectivo + v.MontoTransferencia) DESC
        LIMIT 1
    );";

            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView2, consultaRankings);
            if (dataGridView2.Rows.Count > 0) 
            {
                int altoDisponible = dataGridView2.ClientSize.Height - dataGridView2.ColumnHeadersHeight;
                int altoPorFila = Math.Max(25,altoDisponible / dataGridView2.Rows.Count);

                foreach (DataGridViewRow fila in dataGridView2.Rows) 
                {
                    fila.Height = altoPorFila;
                }
                dataGridView2.ClearSelection();
            }
        }

        private void FormReporte_Y_Estadistica_Load(object sender, EventArgs e)
        {
            GrillaRankings();
        }
    }
}
