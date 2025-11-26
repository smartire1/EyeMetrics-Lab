using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json; // Ricorda di aggiungere il pacchetto Newtonsoft.Json
using System.Drawing.Drawing2D;

namespace TobiiForm
{
    public partial class MaskEditor : Form
    {
        private List<List<Point>> _polygons;
        private string _imagePath;
        private Color _selectedColor = Color.White;
        private Bitmap _baseImage;
        private Bitmap _maskImage;
        private string _ImageID;

        // Costruttore principale
        public MaskEditor(string jsonPath, string imagePath, string imageID)
        {
            InitializeComponent();
            _imagePath = imagePath;
            _ImageID = imageID;

            // 512x512 richiesto
            _baseImage = new Bitmap(512, 512);
            _maskImage = new Bitmap(512, 512);

            // Importa poligoni da JSON
            _polygons = LoadPolygonsFromJson(jsonPath);

            pictureBox1.MouseClick += PictureBoxEditor_MouseClick;
            Annulla.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            SetupColorButtons();
            CreaBaseImage();
        }

        // Caricamento dati poligono da file json
        private List<List<Point>> LoadPolygonsFromJson(string jsonPath)
        {
            var json = File.ReadAllText(jsonPath);

            // Esempio json: [[[x1, y1], [x2, y2], ...], ...]
            var polygonsRaw = JsonConvert.DeserializeObject<List<List<List<int>>>>(json);

            var polygons = new List<List<Point>>();
            foreach (var poly in polygonsRaw)
                polygons.Add(poly.Select(pair => new Point(pair[0], pair[1])).ToList());
            return polygons;
        }

        private void CreaBaseImage()
        {
            using (Graphics g = Graphics.FromImage(_baseImage))
            {
                if (File.Exists(_imagePath))
                    using (var original = Image.FromFile(_imagePath))
                    using (var resized = new Bitmap(original, new Size(512, 512)))
                        g.DrawImage(resized, 0, 0);
                else
                    g.Clear(Color.Gray);

                // Aree dei poligoni come overlay trasparente
                using (Brush overlay = new SolidBrush(Color.FromArgb(100, Color.White)))
                {
                    foreach (var polygon in _polygons)
                    {
                        int width = 512, height = 512;
                        var correctedPoly = polygon.Select(pt => new Point(pt.X, pt.Y)).ToArray(); // flip y
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddPolygon(polygon.ToArray());
                            g.FillPath(overlay, path);
                        }
                    }
                }
            }

            pictureBox1.Image = (Bitmap)_baseImage.Clone();
        }

        private void PictureBoxEditor_MouseClick(object sender, MouseEventArgs e)
        {
            // Mapping click → coordinate dell'immagine a 512x512
            var pictureBox = sender as PictureBox;
            Point imagePoint = new Point(
                (int)(e.X * (512f / pictureBox.Width)),
                (int)(e.Y * (512f / pictureBox.Height))
            );

            foreach (var polygon in _polygons)
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(polygon.ToArray());
                    if (path.IsVisible(imagePoint))
                    {
                        // Disegna la maschera colorata su _maskImage
                        using (Graphics g = Graphics.FromImage(_maskImage))
                        using (Brush brush = new SolidBrush(_selectedColor))
                        {
                            g.FillPath(brush, path);
                        }
                        AggiornaAnteprima();
                        break;
                    }
                }
            }
        }

        private void AggiornaAnteprima()
        {
            using (Graphics g = Graphics.FromImage(_baseImage))
            {
                // Ridisegna base
                if (File.Exists(_imagePath))
                    using (var original = Image.FromFile(_imagePath))
                    using (var resized = new Bitmap(original, new Size(512, 512)))
                        g.DrawImage(resized, 0, 0);
                else
                    g.Clear(Color.Gray);

                // Raffigura overlay aree neutre
                using (Brush overlay = new SolidBrush(Color.FromArgb(100, Color.White)))
                {
                    foreach (var polygon in _polygons)
                    {
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddPolygon(polygon.ToArray());
                            g.FillPath(overlay, path);
                        }
                    }
                }

                // Disegna la maschera colorata dall'utente
                using (Image maskCopy = _maskImage.Clone() as Image)
                {
                    g.DrawImage(maskCopy, 0, 0);
                }
            }

            pictureBox1.Image = (Bitmap)_baseImage.Clone();
            pictureBox1.Invalidate();
        }

        private void Salva_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                sfd.FileName = $"{_ImageID}_maschera_512x512.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap finalMask = new Bitmap(512, 512))
                    using (Graphics g = Graphics.FromImage(finalMask))
                    {
                        g.Clear(Color.Black);
                        g.DrawImage(_maskImage, 0, 0);
                        finalMask.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    MessageBox.Show("Maschera salvata con successo!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void SetupColorButtons()
        {
            Color[] colors =
            {
                Color.FromArgb(0, 255, 255),
                Color.FromArgb(0, 0, 255),
                Color.FromArgb(0, 255, 0),
                Color.FromArgb(255, 0, 0),
                Color.FromArgb(255, 0, 255)
            };

            for (int i = 0; i < 5; i++)
            {
                var btn = this.Controls.Find($"button{i + 1}", true).First() as Button;
                btn.ForeColor = Color.White;
                btn.Tag = colors[i];
                btn.Click += ColorButton_Click;
            }
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            _selectedColor = (Color)button.Tag;

            foreach (var ctrl in this.Controls)
            {
                if (ctrl is Button btn && btn.Name.StartsWith("button"))
                {
                    btn.Text = "";
                    btn.FlatStyle = FlatStyle.Standard;
                    btn.Font = new Font(btn.Font, FontStyle.Regular);
                }
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 3;
            button.FlatAppearance.BorderColor = Color.White;
            button.Text = "✓ " + button.Text.Replace("✓ ", "");
            button.ForeColor = Color.Black;
        }
    }
}
