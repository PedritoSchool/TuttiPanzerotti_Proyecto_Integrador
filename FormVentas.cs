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
    public partial class FormVentas : Form
    {
        public FormVentas()
        {
            InitializeComponent();
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {
            try
            {
                string consulta = @"
                SELECT idVenta,idPedidos,Cantidad_(Stock),Metodo_De_Pago,Pago_Combinado
                FROM Venta
                WHERE Estado <> 'Inactivo'";
                CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, consulta);
                dataGridView1.Columns["idVenta"].Visible = false;
            }
            catch(Exception ex) 
            {
                MessageBox.Show($"Error interno en la base de datos: {ex.Message}");
            }
        }
    }
}
