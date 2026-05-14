using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo; 
namespace Datos
{

    public class DatosPieza
    {
        SqlCommand cmd = null;

        public  string RegistrarPieza(global::Modelo.Pieza pieza, SqlConnection cn)
        {
            string msj = "";
            string comandoSQL = "INSERT INTO pieza(nombre, marca, proveedor, tipo, stockDisponible) VALUES (@Nombre, @Marca, @Proveedor, @Tipo, @StockDisponible)";
            cmd = new SqlCommand(comandoSQL, cn);

            cmd.Parameters.AddWithValue("@Nombre", pieza.Nombre);
            cmd.Parameters.AddWithValue("@Marca", pieza.Marca);
            cmd.Parameters.AddWithValue("@Proveedor", pieza.Proveedor);
            cmd.Parameters.AddWithValue("@Tipo", pieza.Tipo);
            cmd.Parameters.AddWithValue("@StockDisponible", pieza.StockDisponible);

            try
            {
                cmd.ExecuteNonQuery();
                msj = "1";
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                msj = "0" + ex.Message;
            }
            return msj;
        }

        public List<Pieza> SeleccionarDatosPieza(SqlConnection cn)
        {

            List<Pieza> lista = new List<Pieza>();
            Pieza pieza = null;
            SqlDataReader tablaVirtual = null;
            string comandoSQL = "SELECT  nombre, marca, proveedor, tipo, stockDisponible FROM pieza";
            cmd = new SqlCommand(comandoSQL, cn);
            try
            {
                tablaVirtual = cmd.ExecuteReader();
                while (tablaVirtual.Read())
                {
                    pieza = new Pieza("","", "", "", 0);
                    pieza.Nombre = tablaVirtual["nombre"].ToString();
                    pieza.Marca = tablaVirtual["marca"].ToString();
                    pieza.Proveedor = tablaVirtual["proveedor"].ToString();
                    pieza.Tipo = tablaVirtual["tipo"].ToString();
                    pieza.StockDisponible = Convert.ToInt32(tablaVirtual["stockDisponible"]);
                    lista.Add(pieza);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            return lista;
        }

        public string EliminarPieza(Pieza pieza, SqlConnection cn)
        {
            string msj = "";
            string comandoSQL = "DELETE FROM pieza WHERE Nombre = @Nombre AND Marca = @Marca AND Proveedor = @Proveedor AND Tipo = @Tipo";
            cmd = new SqlCommand(comandoSQL, cn);


            cmd.Parameters.AddWithValue("@Nombre", pieza.Nombre);
            cmd.Parameters.AddWithValue("@Marca", pieza.Marca);
            cmd.Parameters.AddWithValue("@Proveedor", pieza.Proveedor);
            cmd.Parameters.AddWithValue("@Tipo", pieza.Tipo);

            try
            {
                cmd.ExecuteNonQuery();
                msj = "1";
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                msj = "0" + ex.Message;
            }
            return msj;
        }

        public string EditarPieza(Pieza pieza, SqlConnection cn)
        {
            string msj = "";
            string comandoSQL = "UPDATE pieza  SET Marca = @Marca,  Proveedor = @Proveedor,  Tipo = @Tipo, StockDisponible = @StockDisponible  WHERE  Nombre = @Nombre";

            SqlCommand cmd = new SqlCommand(comandoSQL, cn);

            cmd.Parameters.AddWithValue("@Nombre", pieza.Nombre);
            cmd.Parameters.AddWithValue("@Marca", pieza.Marca);
            cmd.Parameters.AddWithValue("@Proveedor", pieza.Proveedor);
            cmd.Parameters.AddWithValue("@Tipo", pieza.Tipo);
            cmd.Parameters.AddWithValue("@StockDisponible", pieza.StockDisponible);

            try
            {
                cmd.ExecuteNonQuery();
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
