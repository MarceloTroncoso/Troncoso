using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Troncoso
{
    public class Conexion
    {
        public static SqlConnection Conectar()
        {
            string cadena = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\marcelo\\Desktop\\Troncoso\\Troncoso\\App_Data\\PRUEBA4.mdf;Integrated Security=True";
            SqlConnection conectar = new SqlConnection(cadena);
            conectar.Open();
            return conectar;
        }
    }
}