using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using Datos;
using System.Collections;

namespace Control
{
    public class ControlPieza
    {
        Pieza piezaAEditar = null;
        Conexion conex = new Conexion();
        DatosPieza datosPieza = new Datos.DatosPieza();

        static List<Pieza> inventario = new List<Pieza>();


        public List<Pieza> GetInventario()
        {
            return inventario;
        }

        public int sizeInventario()
        {
            return inventario.Count;
        }


        public static bool ValidarEntradaGeneral(string texto)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(texto, @"^[a-zA-Z0-9\s\-]*$");
        }

        public static List<Pieza> FiltrarPiezas(string nombre, string marca, string proveedor, string tipo)
        {
            if (!string.IsNullOrWhiteSpace(nombre) && !ValidarEntradaGeneral(nombre))
                return null;
            if (!string.IsNullOrWhiteSpace(marca) && !ValidarEntradaGeneral(marca))
                return null;
            if (!string.IsNullOrWhiteSpace(proveedor) && !ValidarEntradaGeneral(proveedor))
                return null;
            if (!string.IsNullOrWhiteSpace(tipo) && !ValidarEntradaGeneral(tipo))
                return null;
            return inventario.Where(p =>
                (string.IsNullOrEmpty(nombre) || p.Nombre.ToLower().Contains(nombre.ToLower())) &&
                (string.IsNullOrEmpty(marca) || p.Marca.ToLower().Contains(marca.ToLower())) &&
                (string.IsNullOrEmpty(proveedor) || p.Proveedor.ToLower().Contains(proveedor.ToLower())) &&
                (string.IsNullOrEmpty(tipo) || p.Tipo.ToLower().Contains(tipo.ToLower()))
            ).ToList();
        }


        public string RegistrarPieza(string nombre, string marca, string provedor, string sTipo, decimal dstockDisponible)
        {
            int stockDisponible = Convert.ToInt32(dstockDisponible);
            string tipo = sTipo;

            if (stockDisponible <= 0)
            {
                return "El stock debe ser mayor a 0.";
            }

            if (!ValidarEntradaGeneral(nombre) || nombre.Length > 30)
            {
                return "El nombre de la pieza no debe contener caracteres inválidos ni exceder los 30 caracteres.";
            }
            if (!ValidarEntradaGeneral(marca) || marca.Length > 30)
            {
                return "La marca no debe contener caracteres inválidos ni exceder los 30 caracteres.";
            }
            if (!ValidarEntradaGeneral(provedor) || provedor.Length > 30)
            {
                return "El proveedor no debe contener caracteres inválidos ni exceder los 30 caracteres.";
            }
            if (!ValidarEntradaGeneral(tipo) || tipo.Length > 30)
            {
                return "El tipo no debe contener caracteres inválidos ni exceder los 30 caracteres.";
            }


            Pieza piezaExistente = inventario.FirstOrDefault(p =>
            p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
             p.Marca.Equals(marca, StringComparison.OrdinalIgnoreCase) &&
            p.Proveedor.Equals(provedor, StringComparison.OrdinalIgnoreCase) &&
            p.Tipo.Equals(tipo, StringComparison.OrdinalIgnoreCase));

            if (piezaExistente != null)
            {

                piezaExistente.StockDisponible += stockDisponible;
                return $"Se actualizó el stock a {piezaExistente.StockDisponible}.";
            }
            else
            {

                piezaAEditar = new Pieza(nombre, marca, provedor, tipo, stockDisponible);
                inventario.Add(piezaAEditar);
                IngresarPieza(piezaAEditar);
                return "Se registraron los datos con éxito:\n" + piezaAEditar.ToString();
            }
        }

        public static List<Pieza> BuscarPiezas(string nombre = "", string marca = "", string proveedor = "", string tipo = "")
        {
            return inventario.Where(p =>
                (string.IsNullOrEmpty(nombre) || p.Nombre.ToLower().Contains(nombre.ToLower())) &&
                (string.IsNullOrEmpty(marca) || p.Marca.ToLower().Contains(marca.ToLower())) &&
                (string.IsNullOrEmpty(proveedor) || p.Proveedor.ToLower().Contains(proveedor.ToLower())) &&
                (string.IsNullOrEmpty(tipo) || p.Tipo.ToLower().Contains(tipo.ToLower()))
            ).ToList();
        }

        public static Pieza ObtenerPiezaPorNombre(string nombre)
        {
            return inventario.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public bool ActualizarPieza(Pieza piezaEditada)
        {
            Pieza piezaOriginal = ObtenerPiezaPorNombre(piezaEditada.Nombre);
            if (piezaOriginal != null)
            {
                piezaOriginal.Marca = piezaEditada.Marca;
                piezaOriginal.Proveedor = piezaEditada.Proveedor;
                piezaOriginal.Tipo = piezaEditada.Tipo;
                piezaOriginal.StockDisponible = piezaEditada.StockDisponible;
                return true;
            }
            return false;
        }

        public void EditarPieza(DataGridView dvgPieza)
        {
            Pieza pieza = null;
            int indice = 0;
            if (inventario.Count == 0)
            {
                inventario = SeleccionarPieza();
            }
            if (inventario.Count > 0)
            {
                dvgPieza.Rows.Clear();
                foreach (Pieza x in inventario)
                {
                    pieza = (Pieza)x;

                    indice = dvgPieza.Rows.Add();
                    dvgPieza.Rows[indice].Cells["colNum"].Value = indice + 1;
                    dvgPieza.Rows[indice].Cells["colNom"].Value = pieza.Nombre;
                    dvgPieza.Rows[indice].Cells["colProv"].Value = pieza.Proveedor;
                    dvgPieza.Rows[indice].Cells["colTipo"].Value = pieza.Tipo;
                    dvgPieza.Rows[indice].Cells["colStock"].Value = pieza.StockDisponible;
                    dvgPieza.Rows[indice].Cells["colMarca"].Value = pieza.Marca;
                    indice++;
                    EditarPieza(pieza);
                }

            }
        }

       
        public void Conectar()
            {
                string msj = conex.conectar();
                if (msj[0] == '1')
                {
                    MessageBox.Show("La conexion se realizo correctamente");
                    conex.cerrar();
                }
                else if (msj[0] == '0')
                {
                    MessageBox.Show("Error" + msj);
                }
            }

           
        
        private void IngresarPieza(Pieza pieza)
        {
            string msj = conex.conectar();
            string salida = "";
            if (msj[0] == '1')
            {
                salida = datosPieza.RegistrarPieza(pieza, conex.Cn);
                conex.cerrar();
            }
            else if (msj[0] == '0')
            {
                MessageBox.Show("Error" + msj);
            }
        }

        private List<Pieza> SeleccionarPieza()
           {
                List<Pieza> lista = null;
                string msj = conex.conectar();
                if (msj[0] == '1')
                {
                    lista = datosPieza.SeleccionarDatosPieza(conex.Cn);
                    conex.cerrar();
                }
                else if (msj[0] == '0')
                {
                    MessageBox.Show("Error: " + msj);
                }
                return lista;
           }

        public void EliminarPieza(DataGridView dvgPieza, int indice)
        { 
            string nombre = dvgPieza.Rows[indice].Cells["colNom"].Value.ToString();

            Pieza pieza = (Pieza)inventario.Find(p => p.Nombre == nombre);

            int i = 0; 
            if (pieza != null)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar el registro de la pieza seleccionada?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    dvgPieza.Rows.RemoveAt(indice);
                    i = inventario.IndexOf(pieza);
                    inventario.RemoveAt(i);

                    MessageBox.Show("Registro eliminado exitosamente.");
                    EliminarPieza(pieza);

                }
            }
        }

        private void EliminarPieza(Pieza pieza)
        {
            string msj = conex.conectar();
            string salida = "";
            if (msj[0] == '1')
            {
                salida = datosPieza.EliminarPieza(pieza, conex.Cn);
                conex.cerrar();
            }
            else if (msj[0] == '0')
            {
                MessageBox.Show("Error: " + msj);
            }
        }

        private void EditarPieza(Pieza pieza)
        {
            string msj = conex.conectar();
            string salida = "";
            if (msj[0] == '1')
            {
                salida = datosPieza.EditarPieza(pieza, conex.Cn);
                conex.cerrar();
            }
            else if (msj[0] == '0')
            {
                MessageBox.Show("Error: " + msj);
            }
        }




    }

}


