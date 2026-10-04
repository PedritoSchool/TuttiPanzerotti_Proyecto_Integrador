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

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormCatalogo : Form
    {
        public FormCatalogo()
        {
            InitializeComponent();
            CodigoRepetitivoSolucion.AplicarTextoInvisible(txtbox_BuscarSabor, "Buscar sabor...", false);
        }

        private void button_RegistrarSabor_Click(object sender, EventArgs e)
        {
          using (SQLiteConnection conexion = ConexionBD.ObtenerConexion()) //Esta sintaxis es la que tengo que usar al principio de cada método que requiera conexión a la base de datos
            {
                // Aquí puedes agregar la lógica para registrar un nuevo sabor en la base de datos.|

            }
        }
    }
}
