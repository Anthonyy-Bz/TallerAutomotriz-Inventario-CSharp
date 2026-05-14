using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace Datos
{
    public class Conexion
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["Conexion-Anthony"].ConnectionString;

        public SqlConnection Cn { get; set; } 

        public string conectar() {
            string msj = " ";
            try
            {
                Cn = new SqlConnection();
                Cn.ConnectionString = cadena;
                Cn.Open();
                msj = "1";
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                msj = "0" + ex.Message;
            }
            return msj;
        }
        public string cerrar()
        {
            string msj = "";
            try
            {
                Cn.Close();
                msj = "1";
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                msj = "0" + ex.Message;
            }
            return msj;
        }
    } 
}

