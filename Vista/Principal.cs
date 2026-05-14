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
    public partial class Principal : Form
    {
        ControlPieza ctrPieza = new ControlPieza();
        public Principal()
        {
            InitializeComponent();
        }

        private void registrarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void opRegistrar_Click(object sender, EventArgs e)
        {
            Registrar registrar = new Registrar();
            registrar.ShowDialog();

        }

        private void opListar_Click(object sender, EventArgs e)
        {
            Listar listar = new Listar(); 
            
            if (ctrPieza.sizeInventario() > 0)
            {
                listar.ShowDialog();
            }
            else
            {
                MessageBox.Show("No existen piezas registrados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void opConexion_Click(object sender, EventArgs e)
        {
            ctrPieza.Conectar();
        }

        private void opInfo_Click(object sender, EventArgs e)
        {
            AcercaDe acercade = new AcercaDe();
            acercade.ShowDialog();

        }
    }
    }

