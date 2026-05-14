using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using Modelo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Control
{
    public class ControlPDF
    {
        ControlPieza ctrPieza;

        public ControlPDF(ControlPieza ctrPieza)
        {
            this.ctrPieza = ctrPieza;
        }
        public void AbrirPDF()
        {
            if (File.Exists("resultados.pdf"))
            {
                System.Diagnostics.Process.Start("resultados.pdf");
            }
            else
            {
                MessageBox.Show("El archivo PDF no existe. Primero genera el PDF.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void GenerarPDF(string nombre, string marca, string proveedor, string tipo)
        {
            FileStream stream = null;
            Document document = null;
            PdfWriter pdf = null;

            List<Pieza> piezasFiltradas = ControlPieza.FiltrarPiezas(nombre, marca, proveedor, tipo);

            if (piezasFiltradas == null || piezasFiltradas.Count == 0)
            {
                MessageBox.Show("No se encontraron piezas que coincidan con los filtros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                stream = new FileStream("resultados.pdf", FileMode.Create);
                document = new Document(PageSize.A4, 5, 5, 7, 7);
                pdf = PdfWriter.GetInstance(document, stream);
                document.Open();

                Font Miletra = new Font(Font.NORMAL, 12, Font.NORMAL, BaseColor.RED);
                Font letra = new Font(Font.NORMAL, 12, Font.NORMAL, BaseColor.BLUE);

                document.Add(new Paragraph("Consulta de Datos en el Inventario Filtrado"));
                document.Add(Chunk.NEWLINE);

                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;

                PdfPCell colNombre = new PdfPCell(new Phrase("Nombre", Miletra));
                colNombre.BorderWidth = 0;
                colNombre.BorderWidthBottom = 0.25f;

                PdfPCell colMarca = new PdfPCell(new Phrase("Marca", Miletra));
                colMarca.BorderWidth = 0;
                colMarca.BorderWidthBottom = 0.25f;

                PdfPCell colProveedor = new PdfPCell(new Phrase("Proveedor", Miletra));
                colProveedor.BorderWidth = 0;
                colProveedor.BorderWidthBottom = 0.25f;

                PdfPCell colTipo = new PdfPCell(new Phrase("Tipo", Miletra));
                colTipo.BorderWidth = 0;
                colTipo.BorderWidthBottom = 0.25f;

                PdfPCell colStock = new PdfPCell(new Phrase("Stock Disponible", Miletra));
                colStock.BorderWidth = 0;
                colStock.BorderWidthBottom = 0.25f;

                table.AddCell(colNombre);
                table.AddCell(colMarca);
                table.AddCell(colProveedor);
                table.AddCell(colTipo);
                table.AddCell(colStock);

                foreach (Pieza pieza in piezasFiltradas)
                {
                    colNombre = new PdfPCell(new Phrase(pieza.Nombre, letra));
                    colNombre.BorderWidth = 0;
                    colMarca = new PdfPCell(new Phrase(pieza.Marca, letra));
                    colMarca.BorderWidth = 0;
                    colProveedor = new PdfPCell(new Phrase(pieza.Proveedor, letra));
                    colProveedor.BorderWidth = 0;
                    colTipo = new PdfPCell(new Phrase(pieza.Tipo, letra));
                    colTipo.BorderWidth = 0;
                    colStock = new PdfPCell(new Phrase(pieza.StockDisponible.ToString(), letra));
                    colStock.BorderWidth = 0;

                    table.AddCell(colNombre);
                    table.AddCell(colMarca);
                    table.AddCell(colProveedor);
                    table.AddCell(colTipo);
                    table.AddCell(colStock);
                }

                document.Add(table);
                document.Close();
                pdf.Close();
                MessageBox.Show("Documento PDF generado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                stream?.Close();
            }
        }


    }
}

