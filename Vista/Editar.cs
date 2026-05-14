using Modelo;
using Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class Editar : Form
    {
        public Pieza PiezaEditada { get; set; }
        public Editar(Pieza pieza)
        {
            InitializeComponent();

           PiezaEditada= pieza; 
  
            txtENombre.Text = pieza.Nombre;
            txtENombre.Enabled = false;
            txtEMarca.Text = pieza.Marca;
            txtEProvedor.Text = pieza.Proveedor;
            cmbETipo.SelectedItem = pieza.Tipo;
            udECantidad.Value = pieza.StockDisponible;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEMarca.Text) ||
            string.IsNullOrWhiteSpace(txtEProvedor.Text) ||
            cmbETipo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, completa todos los campos requeridos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PiezaEditada = new Pieza(
                txtENombre.Text, 
                txtEMarca.Text.Trim(),
                txtEProvedor.Text.Trim(),
                cmbETipo.SelectedItem.ToString(),
                Convert.ToInt32(udECantidad.Value)
            );

            DialogResult = DialogResult.OK;
            Close();
        }
 
    }
}

