using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistemaa
{
    internal class modelo
    {
        public int registro(usuarios usuario)
        {
            int resultado = 0;

            try
            {
                // Obtener la conexión
                MySqlConnection conexionBD = conexion.getConexion();
                conexionBD.Open();

                // Consulta SQL para insertar el usuario
                string sql = "INSERT INTO usuarios (nombre, usuario, password) VALUES (@nombre, @usuario, @password)";

                MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
                cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@usuario", usuario.Usuario);
                cmd.Parameters.AddWithValue("@password", usuario.Password);
                cmd.Parameters.AddWithValue("id_tipo", 1);
                resultado = cmd.ExecuteNonQuery(); // Devuelve 1 si se insertó correctamente

                conexionBD.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar usuario: " + ex.Message);
            }

            return resultado;
        }
        public Boolean existe(String usuario)
        {
            MySqlDataReader reader;
            MySqlConnection conexionBD = conexion.getConexion();
            conexionBD.Open();

            // Consulta SQL para insertar el usuario
            string sql = "SELECT id FROM usuarios WHERE usuario LIKE @usuario";

            MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
            cmd.Parameters.AddWithValue("@nombre", usuario);
            reader = cmd.ExecuteReader();

            if(reader.HasRows)
            {
                return true;
            } else
            {
                return false;
            }
        }
    }
}
