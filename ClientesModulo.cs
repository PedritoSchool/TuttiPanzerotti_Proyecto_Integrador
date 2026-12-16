using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public class ClientesModulo
    {
        public bool ExisteCliente(string numerotelefono, int idexcluir = 0)
        {
            string sql = "SELECT COUNT (*) FROM CLIENTES WHERE NumeroDeTelefono = @Telefono AND Estado = 'Activo' AND idCliente <> @idExcluir";
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
            {

                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Telefono", numerotelefono);
                    comando.Parameters.AddWithValue("@idExcluir", idexcluir);
                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        public bool RegistrarCliente(string nombre, string apellido, string telefono, string direccion)
        {
            string sql = "INSERT INTO Clientes (Nombre,Apellido,NumeroDeTelefono,Direccion,Estado) VALUES (@Nombre,@Apellido,@Telefono,@Direccion,'Activo')";
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
            {
                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", nombre);
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    comando.Parameters.AddWithValue("@Direccion", direccion);
                    comando.Parameters.AddWithValue("@Apellido", apellido);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataRow BuscarPorTelefono(string telefono)
        {
            string sql = "SELECT idCLiente, Nombre,Apellido,Direccion FROM Clientes WHERE NumeroDeTelefono = @Telefono AND Estado ='Activo'";
            using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
            {
                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(comando))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        return tabla.Rows.Count > 0 ? tabla.Rows[0] : null;
                    }
                }
            }
        }


        public int RegistrarYObtenerId(string nombre, string apellido, string telefono, string direccion, SQLiteConnection conexion, SQLiteTransaction transaccion)
        {
            string sql = "INSERT INTO Clientes (Nombre,Apellido,NumeroDeTelefono,Direccion,Estado)" +
                 "VALUES (@Nombre,@Apellido,@Telefono,@Direccion,'Activo');" +
                 "SELECT last_insert_rowid();";
            using (SQLiteCommand comando = new SQLiteCommand(sql, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@Nombre", nombre);
                comando.Parameters.AddWithValue("@Apellido", apellido);
                comando.Parameters.AddWithValue("@Telefono", telefono);
                comando.Parameters.AddWithValue("@Direccion", direccion);
                return Convert.ToInt32(comando.ExecuteScalar());
            }

        }
        public bool ModificarCliente(string nombre, string apellido, string telefono, string direccion, int idcliente)
        {

            try
            {
                string sql = "UPDATE Clientes SET Nombre = @Nombre,Apellido = @Apellido, NumeroDeTelefono = @Telefono,Direccion = @Direccion WHERE idCliente = @idCliente";
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                {
                    using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", nombre);
                        comando.Parameters.AddWithValue("@Telefono", telefono);
                        comando.Parameters.AddWithValue("@Direccion", direccion);
                        comando.Parameters.AddWithValue("@Apellido", apellido);
                        comando.Parameters.AddWithValue("@idCliente", idcliente);
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error intwrno en la base de datos: {ex}");
                return false;
            }
        }

        public int EliminarCliente( int idCliente)
        {
            try
            {
                string sql = "UPDATE Clientes SET Estado = 'Inactivo' WHERE idCliente = @idCliente";
                using (SQLiteConnection conexion = ConexionBD.ObtenerConexion())
                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                { 
                    {
                        comando.Parameters.AddWithValue("@idCliente", idCliente);
                        return comando.ExecuteNonQuery();
                       
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error interno en la base de datos:Error {ex.Message}");
                return 0;
            }
        }
    }
}
    
    
