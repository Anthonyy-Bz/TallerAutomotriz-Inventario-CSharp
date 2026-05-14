using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class Pieza
    {
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Proveedor { get; set; }
        public string Tipo { get; set; }
        public int StockDisponible { get; set; }

        public Pieza(string nombre, string marca, string proveedor, string tipo, int stockDisponible)
        {
            Nombre = nombre;
            Marca = marca;
            Proveedor = proveedor;
            Tipo = tipo;
            StockDisponible = stockDisponible;
        }
        public override string ToString()
        {
            return 
                "\nNombre: " + Nombre+
               "\nMarca: " + Marca+
               "\nProvedor: " + Proveedor+
               "\nTipo: " + Tipo +
               "\nStock: " + StockDisponible;
        }
    }
}
