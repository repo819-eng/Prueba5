using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamenPrueba4
{
    public partial class Form1 : Form
    {
        private Emgu.CV.Mat _imatgeActual = new Emgu.CV.Mat();
        private System.Collections.Generic.List<Peca> _llistaPeces = new System.Collections.Generic.List<Peca>();
        private string _ultimTipusDetectat = "Desconegut";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Esto abre una ventana para elegir una imagen al abrir el programa
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Cargamos la imagen en la variable global
                _imatgeActual = CvInvoke.Imread(ofd.FileName);

                // La mostramos en el PictureBox
                pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);
            }
        }

        private void btnGris1_Click(object sender, EventArgs e)
        {
            CvInvoke.CvtColor(_imatgeActual, _imatgeActual, ColorConversion.Bgr2Gray);
            pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);
        }

        private void btnSuavitzat1_Click(object sender, EventArgs e)
        {
            // El examen pide específicamente Size(5,5)
            CvInvoke.GaussianBlur(_imatgeActual, _imatgeActual, new Size(5, 5), 0);
            pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);
        }

        private void btnSegmentacio1_Click(object sender, EventArgs e)
        {
            // Binarización para separar las figuras del fondo
            CvInvoke.Threshold(_imatgeActual, _imatgeActual, 150, 255, ThresholdType.BinaryInv);
            pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);
        }

        private void tbCerca1_TextChanged(object sender, EventArgs e)
        {
            string filtro = tbCerca1.Text.ToLower();

            // LINQ para filtrar la lista global
            var filtrados = _llistaPeces
                .Where(p => p.Tipus.ToLower().Contains(filtro))
                .ToList();

            RefrescarGraella(filtrados);
        }
        // Función auxiliar que pide el examen
        private void RefrescarGraella(object lista)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista;
        }

        private void btnContorn1_Click(object sender, EventArgs e)
        {
            // Usamos una copia para dibujar el recuadro rojo
            Mat imatgeColor = new Mat();
            CvInvoke.CvtColor(_imatgeActual, imatgeColor, ColorConversion.Gray2Bgr);

            Emgu.CV.Util.VectorOfVectorOfPoint contorns = new Emgu.CV.Util.VectorOfVectorOfPoint();
            CvInvoke.FindContours(_imatgeActual, contorns, null, RetrType.External, ChainApproxMethod.ChainApproxSimple);

            for (int i = 0; i < contorns.Size; i++)
            {
                if (CvInvoke.ContourArea(contorns[i]) > 1000) // Filtro para ignorar manchas pequeñas
                {
                    Emgu.CV.Util.VectorOfPoint aprox = new Emgu.CV.Util.VectorOfPoint();
                    double peri = CvInvoke.ArcLength(contorns[i], true);
                    CvInvoke.ApproxPolyDP(contorns[i], aprox, 0.04 * peri, true);

                    // CLASIFICACIÓN (Requisito B del examen)
                    if (aprox.Size == 3) _ultimTipusDetectat = "Triangle";
                    else if (aprox.Size == 4) _ultimTipusDetectat = "Rectangle";
                    else if (aprox.Size >= 5) _ultimTipusDetectat = "Cercle";

                    // Dibujar rectángulo rojo alrededor de la pieza
                    Rectangle rect = CvInvoke.BoundingRectangle(contorns[i]);
                    CvInvoke.Rectangle(imatgeColor, rect, new MCvScalar(0, 0, 255), 2);
                }
            }
            label1.Text = "Detectat: " + _ultimTipusDetectat;
            pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(imatgeColor);
        }

        private void btnAfegir1_Click(object sender, EventArgs e)
        {
            // Creamos el objeto Peca y lo añadimos a la lista
            Peca novaPeca = new Peca(_ultimTipusDetectat);
            _llistaPeces.Add(novaPeca);

            // Refrescamos la tabla para que aparezca la fila
            RefrescarGraella(_llistaPeces);
        }

        private void btnInforme1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Graella buida!");
                return;
            }

            PdfSharp.Pdf.PdfDocument document = new PdfSharp.Pdf.PdfDocument();
            PdfSharp.Pdf.PdfPage page = document.AddPage();
            PdfSharp.Drawing.XGraphics gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page);
            PdfSharp.Drawing.XFont font = new PdfSharp.Drawing.XFont("Arial", 12);

            gfx.DrawString("Inventari de Peces Filtrades", new PdfSharp.Drawing.XFont("Arial", 20), PdfSharp.Drawing.XBrushes.Black, 40, 40);

            int y = 80;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    string texto = $"{row.Cells["Tipus"].Value} - {row.Cells["Data"].Value}";
                    gfx.DrawString(texto, font, PdfSharp.Drawing.XBrushes.Black, 40, y);
                    y += 20;
                }
            }
            document.Save("Resultats.pdf");
            System.Diagnostics.Process.Start("Resultats.pdf");
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Cargamos la nueva imagen (esto permite cambiar de imagen cuantas veces quieras)
                _imatgeActual = CvInvoke.Imread(ofd.FileName);
                pbVideo.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);

                // Opcional: Resetear la detección al cargar imagen nueva
                _ultimTipusDetectat = "Desconegut";
            }
        }
    }
    
    
}
