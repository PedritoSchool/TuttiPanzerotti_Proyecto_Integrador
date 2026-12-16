using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public static class ConexionBD
    {
        private static string rutaBD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BaseDatos.db;");

        private static string cadenaConexion = $"Data Source = {rutaBD};Version =3;";

        public static SQLiteConnection ObtenerConexion()
        {
            SQLiteConnection conexion = new SQLiteConnection(cadenaConexion);
            try
            {
                conexion.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al abrir la conexión: " + ex.Message);
            }
            return conexion;
        }
    }
}
