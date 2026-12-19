using System.Drawing;
using System.Windows.Forms;

namespace TobiiForm
{
    // Layout "medical workstation" (v1.3), applicato a runtime sopra il layout del Designer:
    // i controlli esistenti vengono spostati in tre pannelli (output a sinistra, immagine al centro, sessione a destra).
    // Nessuna logica: solo posizioni, colori e font.
    public partial class Form1
    {
        private void ApplyMedicalTheme()
        {
            Color background = Color.FromArgb(241, 245, 249);
            Color surface = Color.White;
            Color primary = Color.FromArgb(14, 116, 144);
            Color primaryDark = Color.FromArgb(15, 82, 100);
            Color textPrimary = Color.FromArgb(30, 41, 59);
            Color textSecondary = Color.FromArgb(100, 116, 139);
            Color border = Color.FromArgb(203, 213, 225);
            Color imageBackground = Color.FromArgb(15, 23, 42);

            Font titleFont = new Font("Segoe UI Semibold", 14f, FontStyle.Bold);
            Font sectionFont = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Font metricFont = new Font("Segoe UI", 10f, FontStyle.Regular);

            BackColor = background;
            Font = bodyFont;
            MinimumSize = new Size(1486, 905);
            StartPosition = FormStartPosition.CenterScreen;

            menuStrip1.BackColor = Color.White;
            menuStrip1.ForeColor = textPrimary;
            menuStrip1.Font = new Font("Segoe UI", 9f, FontStyle.Regular);

            // i pannelli del Designer vengono sostituiti dai tre pannelli del tema
            panel1.Visible = false;
            panel2.Visible = false;

            Panel leftPanel = CreateSurfacePanel("leftClinicalPanel", new Point(18, 60), new Size(420, 792), surface, border);
            Panel centerPanel = CreateSurfacePanel("centerImagePanel", new Point(458, 60), new Size(790, 792), surface, border);
            Panel rightPanel = CreateSurfacePanel("rightControlPanel", new Point(1268, 60), new Size(184, 792), surface, border);
            Controls.Add(leftPanel);
            Controls.Add(centerPanel);
            Controls.Add(rightPanel);

            // intestazione
            Controls.Add(CreateUiLabel("EyeMetrics Lab", titleFont, textPrimary, new Point(18, 30), new Size(260, 28)));
            Controls.Add(CreateUiLabel("Retinal attention analysis workstation", new Font("Segoe UI", 9f), textSecondary, new Point(285, 34), new Size(360, 22)));

            // pannello sinistro: miniature, avanzamento, maschera, metriche
            leftPanel.Controls.Add(CreateUiLabel("Analysis Outputs", sectionFont, textPrimary, new Point(18, 18), new Size(220, 24)));
            leftPanel.Controls.Add(CreateUiLabel("Eye Tracking Heatmap", bodyFont, textSecondary, new Point(18, 58), new Size(180, 20)));
            leftPanel.Controls.Add(CreateUiLabel("XAI Saliency", bodyFont, textSecondary, new Point(222, 58), new Size(160, 20)));

            MoveIntoPanel(pictureBox2, leftPanel, new Point(18, 84), new Size(180, 180));
            MoveIntoPanel(pictureBox3, leftPanel, new Point(222, 84), new Size(180, 180));
            StylePreviewBox(pictureBox2, imageBackground);
            StylePreviewBox(pictureBox3, imageBackground);

            MoveIntoPanel(progressBar2, leftPanel, new Point(18, 280), new Size(180, 8));
            MoveIntoPanel(progressBar1, leftPanel, new Point(222, 280), new Size(180, 8));
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar2.Style = ProgressBarStyle.Continuous;

            MoveIntoPanel(btnCreaMaschera, leftPanel, new Point(18, 314), new Size(180, 42));
            StyleSecondaryButton(btnCreaMaschera, primaryDark);

            MoveIntoPanel(groupBoxMetrics, leftPanel, new Point(18, 386), new Size(384, 370));
            groupBoxMetrics.Text = "Model Metrics";
            groupBoxMetrics.Font = sectionFont;
            groupBoxMetrics.ForeColor = textPrimary;
            groupBoxMetrics.BackColor = surface;
            StyleMetricLabel(Predizione, new Point(18, 46), metricFont, textPrimary);
            StyleMetricLabel(Confidence, new Point(18, 112), metricFont, textPrimary);
            StyleMetricLabel(Precision, new Point(18, 178), metricFont, textPrimary);
            StyleMetricLabel(Recall, new Point(18, 244), metricFont, textPrimary);
            StyleMetricLabel(F1, new Point(18, 310), metricFont, textPrimary);

            // pannello centrale: immagine principale
            centerPanel.Controls.Add(CreateUiLabel("Retinal Image View", sectionFont, textPrimary, new Point(20, 18), new Size(240, 24)));
            centerPanel.Controls.Add(CreateUiLabel("Click thumbnails to switch overlays in the main viewport", new Font("Segoe UI", 9f), textSecondary, new Point(20, 42), new Size(420, 20)));
            MoveIntoPanel(pictureBox1, centerPanel, new Point(35, 72), new Size(720, 720));
            pictureBox1.BorderStyle = BorderStyle.None;
            pictureBox1.BackColor = imageBackground;
            pictureBox1.Padding = new Padding(8);

            // pannello destro: sessione e comandi
            rightPanel.Controls.Add(CreateUiLabel("Session", sectionFont, textPrimary, new Point(16, 18), new Size(150, 24)));
            rightPanel.Controls.Add(CreateUiLabel("Analysis mode", new Font("Segoe UI", 9f), textSecondary, new Point(16, 146), new Size(150, 20)));

            MoveIntoPanel(buttonStartStop, rightPanel, new Point(16, 58), new Size(152, 46));
            StylePrimaryButton(buttonStartStop, primary);

            MoveIntoPanel(comboBox1, rightPanel, new Point(16, 170), new Size(152, 26));
            comboBox1.Font = bodyFont;
            comboBox1.BackColor = Color.White;
            comboBox1.ForeColor = textPrimary;

            MoveIntoPanel(button1, rightPanel, new Point(16, 224), new Size(152, 42));
            StyleSecondaryButton(button1, primaryDark);

            MoveIntoPanel(button2, rightPanel, new Point(16, 716), new Size(152, 42));
            StyleDangerButton(button2);

            MoveIntoPanel(NSSLabel, rightPanel, new Point(16, 306), new Size(152, 66));
            NSSLabel.AutoSize = false;
            NSSLabel.TextAlign = ContentAlignment.MiddleCenter;
            NSSLabel.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
            NSSLabel.ForeColor = primaryDark;
            NSSLabel.BackColor = Color.FromArgb(236, 253, 245);
            NSSLabel.BorderStyle = BorderStyle.FixedSingle;

            rightPanel.Controls.Add(CreateUiLabel("Demo-ready layout\nLive tracking and precomputed XAI outputs remain unchanged.",
                new Font("Segoe UI", 8.5f), textSecondary, new Point(16, 400), new Size(152, 90)));

            leftPanel.BringToFront();
            centerPanel.BringToFront();
            rightPanel.BringToFront();
            menuStrip1.BringToFront();
        }

        private static Panel CreateSurfacePanel(string name, Point location, Size size, Color backColor, Color borderColor)
        {
            // borderColor non è usato: con BorderStyle.FixedSingle WinForms disegna il bordo di sistema
            return new Panel
            {
                Name = name,
                Location = location,
                Size = size,
                BackColor = backColor,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private static Label CreateUiLabel(string text, Font font, Color color, Point location, Size size)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                Location = location,
                Size = size,
                AutoSize = false
            };
        }

        private static void MoveIntoPanel(Control control, Panel panel, Point location, Size size)
        {
            control.Parent?.Controls.Remove(control);
            panel.Controls.Add(control);
            control.Location = location;
            control.Size = size;
        }

        private static void StylePreviewBox(PictureBox pictureBox, Color background)
        {
            pictureBox.BorderStyle = BorderStyle.None;
            pictureBox.BackColor = background;
            pictureBox.Padding = new Padding(6);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private static void StyleMetricLabel(Label label, Point location, Font font, Color color)
        {
            label.AutoSize = false;
            label.Location = location;
            label.Size = new Size(340, 40);
            label.Font = font;
            label.ForeColor = color;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void StylePrimaryButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleSecondaryButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = color;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Color.White;
            button.ForeColor = color;
            button.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleDangerButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(185, 28, 28);
            button.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
        }
    }
}
