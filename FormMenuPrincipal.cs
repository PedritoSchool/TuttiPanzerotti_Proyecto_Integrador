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
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private Form formularioActivo = null;
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }
            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;
            panel_Libre.Controls.Add(formularioHijo);
            panel_Libre.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();
            //Tenes que hacer que se oculte la barra de desplazamiento del menu lateral cuando el usaurio quiera. 
        }

        private void button_Catalogo_Click(object sender, EventArgs e)
        {
            Form catalogo = new FormCatalogo();
            AbrirFormularioEnPanel(catalogo);
        }

        private void button_Pedidos_Click(object sender, EventArgs e)
        {
            Form pedidos = new FormPedidos();
            AbrirFormularioEnPanel(pedidos);
        }

        private void button_Ventas_Click(object sender, EventArgs e)
        {
            Form ventas = new FormVentas();
            AbrirFormularioEnPanel(ventas);
        }

        private void button_Clientes_Click(object sender, EventArgs e)
        {
            Form clientes  = new FormClientes();
            AbrirFormularioEnPanel(clientes);
        }

        private void button_Logistica_Click(object sender, EventArgs e)
        {
            Form logistica = new FormLogistica();
            AbrirFormularioEnPanel(logistica);
        }

        private void button_Reporte_Y_Estadisticas_Click(object sender, EventArgs e)
        {
            Form reporteEstadisticas = new FormReporte_Y_Estadistica();
            AbrirFormularioEnPanel(reporteEstadisticas);
        }

        private void button_Configuracion_Click(object sender, EventArgs e)
        {
            Form configuracion = new FormConfiguracion();
            configuracion.ShowDialog();

        }
    }
}
