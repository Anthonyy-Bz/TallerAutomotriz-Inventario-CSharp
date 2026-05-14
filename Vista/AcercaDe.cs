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
    public partial class AcercaDe : Form
    {
        private DataGridView dgy;
        private Label lblFilas;
        Controlntegrantes inf = new Controlntegrantes();

        public AcercaDe()
        {
            //InitializeComponent();
            MisComponentes();
            AjustarTabla(dgy);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(680,250);
            inf.LlenarTabla(dgy);
        }

        private void MisComponentes()
        {
            lblFilas = new Label();
            lblFilas.Text = "INTEGRANTES";
            lblFilas.Location = new System.Drawing.Point(20, 5);
            lblFilas.AutoSize = true;

            dgy = new DataGridView();
            dgy.Location = new System.Drawing.Point(40, 50);
            dgy.Size = new System.Drawing.Size(600, 135);
            dgy.AllowUserToAddRows = false;

            DataGridViewTextBoxColumn[] columns = new DataGridViewTextBoxColumn[5];
            string[] nombres = { "ID", "Nombre del sistema", "Programador", "Correo", "Celular" };
            for (int i = 0; i < nombres.Length; i++)
            {
                columns[i] = new DataGridViewTextBoxColumn();
                columns[i].HeaderText = nombres[i];
                dgy.Columns.Add(columns[i]);
            }

            DataGridViewImageColumn Imagen = new DataGridViewImageColumn
            {
                HeaderText = "Imagen",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };

            dgy.Columns.Add(Imagen);
            dgy.RowTemplate.Height = 100;
            Imagen.Width = 100;

            this.FormBorderStyle = FormBorderStyle.None;
            Controls.Add(lblFilas);
            Controls.Add(dgy);
        }

        private void AjustarTabla(DataGridView dgy)
        {
            dgy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    } 
}
