using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo;

namespace Datos
{
    public class DatosIntegrantes
    {
        SqlCommand cmd = null;

        public List<Integrantes> ListIntegrantes(SqlConnection cn)
        {
            List<Integrantes> Integ = new List<Integrantes>();

            string comandoSQL =
                "SELECT ID, Sistema, Programador, Correo, Celular, Imagen from Informacion";
            cmd = new SqlCommand(comandoSQL, cn);

            try
            {
                SqlDataReader tablaVirtual = cmd.ExecuteReader();
                while (tablaVirtual.Read())
                {
                    Integrantes integrantes = new Integrantes();
                    integrantes.ID = tablaVirtual.GetInt32(0);
                    integrantes.Nombre_Sistema = tablaVirtual.GetString(1);
                    integrantes.Programador = tablaVirtual.GetString(2);
                    integrantes.Correo = tablaVirtual.GetString(3);
                    integrantes.Numero = tablaVirtual.GetString(4);
                    integrantes.Imagen = tablaVirtual.IsDBNull(5) ? string.Empty : tablaVirtual.GetString(5);

                    Integ.Add(integrantes);
                }
                tablaVirtual.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

            return Integ;
        }
    }
}

