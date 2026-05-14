using Datos;
using Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control
{
    public class Controlntegrantes
    {
        Conexion conn = new Conexion();
        DatosIntegrantes datosInteg = new DatosIntegrantes();

        public void LlenarTabla(DataGridView dataGridView)
        {
            int contador = 0;
            if (LlenarTablaD().Count == 0)
            {
                MessageBox.Show("No existen integrantes", "Error");
            }
            else
            {
                dataGridView.Rows.Clear();

                foreach (Integrantes f in LlenarTablaD())
                {
                    try
                    {
                        dataGridView.Rows.Add();
                        dataGridView.Rows[contador].Cells[0].Value = f.ID;
                        dataGridView.Rows[contador].Cells[1].Value = f.Nombre_Sistema;
                        dataGridView.Rows[contador].Cells[2].Value = f.Programador;
                        dataGridView.Rows[contador].Cells[3].Value = f.Correo;
                        dataGridView.Rows[contador].Cells[4].Value = f.Numero;

                        string ruta = Path.Combine(Application.StartupPath, f.Imagen + ".png");
                        dataGridView.Rows[contador].Cells[5].Value = System.Drawing.Image.FromFile(ruta);
                        contador++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private List<Integrantes> LlenarTablaD()
        {
            List<Integrantes> Integrantes = new List<Integrantes>();

            if ((conn.conectar().ToLower() == "1"))
            {
                Integrantes = datosInteg.ListIntegrantes(conn.Cn);
                conn.cerrar();
            }
            else
            {
                MessageBox.Show("Error: Hubo un error al conectarse", "Error");
            }

            return Integrantes;
        }
    }
}

