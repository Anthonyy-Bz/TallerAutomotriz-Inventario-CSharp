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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vista
{
    public partial class Registrar : Form
    {
        public Registrar()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtRNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ' ')
            {
                e.Handled = true; 
            }

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRNombre.Text) ||
        string.IsNullOrWhiteSpace(txtRProvedor.Text) ||
        string.IsNullOrWhiteSpace(txtRMarca.Text) ||
        cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, completa todos los campos requeridos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ControlPieza ctrPieza = new ControlPieza();

           
            string nombre = txtRNombre.Text.Trim();
            txtRNombre.Clear();
            decimal stockDisponible = udRCantidad.Value;
            udRCantidad.Value = udRCantidad.Minimum;
            string provedor = txtRProvedor.Text.Trim();
            txtRProvedor.Clear();
            string sTipo = (string)cmbTipo.SelectedItem;
            cmbTipo.SelectedIndex = -1;
            string marca = txtRMarca.Text.Trim();
            txtRMarca.Clear();

            
            string msj = ctrPieza.RegistrarPieza(nombre, marca, provedor, sTipo, stockDisponible);
            MessageBox.Show(msj);
            

        }

        private void txtRMarca_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}

