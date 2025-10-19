using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistemaa
{
    internal class conexion
    {
        public static MySqlConnection getConexion()
        {
            string servidor = "localhost";
            string puerto = "3306";
            string usuario = "root";
            string password = "270805";
            string bd = "sistema_usuarios";

            string cadenaConexion = "server=" + servidor +
                                    "; port=" + puerto +
                                    "; user id=" + usuario +
                                    "; password=" + password +
                                    "; database=" + bd + ";";

            MySqlConnection conexionBD = new MySqlConnection(cadenaConexion);
            return conexionBD;
        }
    }
}