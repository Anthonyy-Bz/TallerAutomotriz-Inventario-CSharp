using Control;
using Modelo;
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
    public partial class Listar : Form
    {
        ControlPieza ctrPieza = new ControlPieza();

   

        public Listar()
        {
            InitializeComponent();
            CargarInventarioCompleto();
        }
        private void CargarInventarioCompleto()
        {
            ctrPieza.EditarPieza(dvgPieza);
        }
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarNombre.Text) &&
                string.IsNullOrWhiteSpace(txtBuscarMarca.Text) &&
                string.IsNullOrWhiteSpace(txtBuscarProv.Text) &&
                string.IsNullOrWhiteSpace(txtBuscarTipo.Text))
            {
                MessageBox.Show("Por favor, ingrese al menos un criterio para filtrar.",
                                "Campos Vacíos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtBuscarNombre.Text.Trim();
            string marca = txtBuscarMarca.Text.Trim();
            string proveedor = txtBuscarProv.Text.Trim();
            string tipo = txtBuscarTipo.Text.Trim();

            var resultados = ControlPieza.FiltrarPiezas(nombre, marca, proveedor, tipo);

            if (resultados == null)
            {
                MessageBox.Show("Algunos de los filtros contienen caracteres inválidos.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dvgPieza.Rows.Clear();
            foreach (var pieza in resultados)
            {
                int indice = dvgPieza.Rows.Add();
                dvgPieza.Rows[indice].Cells["colNum"].Value = indice + 1;
                dvgPieza.Rows[indice].Cells["colNom"].Value = pieza.Nombre;
                dvgPieza.Rows[indice].Cells["colMarca"].Value = pieza.Marca;
                dvgPieza.Rows[indice].Cells["colProv"].Value = pieza.Proveedor;
                dvgPieza.Rows[indice].Cells["colTipo"].Value = pieza.Tipo;
                dvgPieza.Rows[indice].Cells["colStock"].Value = pieza.StockDisponible;
            }
            if (resultados.Count == 0)
            {
                MessageBox.Show("No se encontraron piezas con los criterios especificados.",
                                "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            txtBuscarNombre.Clear();
            txtBuscarMarca.Clear();
            txtBuscarProv.Clear();
            txtBuscarTipo.Clear();

            CargarInventarioCompleto();
        }

        private void Listar_Load(object sender, EventArgs e)
        {

        }

        public void btnEditar_Click(object sender, EventArgs e)
        {
            if (dvgPieza.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nombreSeleccionado = dvgPieza.SelectedRows[0].Cells["colNom"].Value.ToString();

            Pieza piezaAEditar = ControlPieza.ObtenerPiezaPorNombre(nombreSeleccionado);
            if (piezaAEditar == null)
            {
                MessageBox.Show("No se encontró la pieza seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (Editar editarForm = new Editar(piezaAEditar))
            {
                if (editarForm.ShowDialog() == DialogResult.OK)
                {
                    ctrPieza.ActualizarPieza(editarForm.PiezaEditada);
                    CargarInventarioCompleto();

                    MessageBox.Show("Pieza actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int indice = 0;
            if (dvgPieza.Rows.Count > 0)
            {
                indice = dvgPieza.SelectedRows[0].Index;
                ctrPieza.EliminarPieza(dvgPieza, indice);
            }
        }

        private void btnImpr_Click(object sender, EventArgs e)
        {
            ControlPDF ctrPDF = new ControlPDF(ctrPieza);
            string nombreFiltro=txtBuscarNombre.Text.Trim();
            string marcaFiltro = txtBuscarMarca.Text.Trim();
            string proveedorFiltro = txtBuscarProv.Text.Trim();
            string tipoFiltro = txtBuscarTipo.Text.Trim();

            ctrPDF.GenerarPDF(nombreFiltro, marcaFiltro, proveedorFiltro, tipoFiltro);
            ctrPDF.AbrirPDF();
        }
    }
}
