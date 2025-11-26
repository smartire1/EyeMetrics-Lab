namespace TobiiForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonStartStop = new Button();
            labelX = new Label();
            labelY = new Label();
            X = new Label();
            Y = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            button2 = new Button();
            comboBox1 = new ComboBox();
            progressBar1 = new ProgressBar();
            pictureBox3 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            groupBoxMetrics = new GroupBox();
            F1 = new Label();
            Recall = new Label();
            Precision = new Label();
            Confidence = new Label();
            Predizione = new Label();
            btnCreaMaschera = new Button();
            progressBar2 = new ProgressBar();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exportHeatMapToolStripMenuItem = new ToolStripMenuItem();
            heatMapToolStripMenuItem = new ToolStripMenuItem();
            xaiAnalysisToolStripMenuItem = new ToolStripMenuItem();
            xaiMetricsToolStripMenuItem = new ToolStripMenuItem();
            mergedResultsToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBoxMetrics.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonStartStop
            // 
            buttonStartStop.Location = new Point(1326, 72);
            buttonStartStop.Name = "buttonStartStop";
            buttonStartStop.Size = new Size(101, 44);
            buttonStartStop.TabIndex = 0;
            buttonStartStop.Text = "Start";
            buttonStartStop.UseVisualStyleBackColor = true;
            buttonStartStop.Click += buttonStartStop_Click;
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(310, 328);
            labelX.Name = "labelX";
            labelX.Size = new Size(22, 15);
            labelX.TabIndex = 1;
            labelX.Text = "0.0";
            // 
            // labelY
            // 
            labelY.AutoSize = true;
            labelY.Location = new Point(403, 328);
            labelY.Name = "labelY";
            labelY.Size = new Size(22, 15);
            labelY.TabIndex = 2;
            labelY.Text = "0.0";
            // 
            // X
            // 
            X.AutoSize = true;
            X.Location = new Point(290, 328);
            X.Name = "X";
            X.Size = new Size(14, 15);
            X.TabIndex = 3;
            X.Text = "X";
            // 
            // Y
            // 
            Y.AutoSize = true;
            Y.Location = new Point(383, 328);
            Y.Name = "Y";
            Y.Size = new Size(14, 15);
            Y.TabIndex = 4;
            Y.Text = "Y";
            // 
            // button1
            // 
            button1.Location = new Point(1326, 151);
            button1.Name = "button1";
            button1.Size = new Size(101, 44);
            button1.TabIndex = 5;
            button1.Text = "Carica";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(479, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 800);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.Fixed3D;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Location = new Point(22, 39);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(200, 200);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            pictureBox2.Paint += pictureBox2_Paint;
            // 
            // button2
            // 
            button2.Location = new Point(1326, 762);
            button2.Name = "button2";
            button2.Size = new Size(101, 44);
            button2.TabIndex = 8;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Tracker", "XAI-VIS", "Tracker + XAI-VIS" });
            comboBox1.Location = new Point(1326, 233);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(101, 23);
            comboBox1.TabIndex = 9;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(247, 265);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(200, 23);
            progressBar1.TabIndex = 10;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.Fixed3D;
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Location = new Point(247, 39);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(200, 200);
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            pictureBox3.Paint += pictureBox3_Paint;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(462, 35);
            panel1.Name = "panel1";
            panel1.Size = new Size(2, 820);
            panel1.TabIndex = 12;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Location = new Point(1302, 35);
            panel2.Name = "panel2";
            panel2.Size = new Size(2, 820);
            panel2.TabIndex = 13;
            // 
            // groupBoxMetrics
            // 
            groupBoxMetrics.Controls.Add(F1);
            groupBoxMetrics.Controls.Add(Recall);
            groupBoxMetrics.Controls.Add(Precision);
            groupBoxMetrics.Controls.Add(Confidence);
            groupBoxMetrics.Controls.Add(Predizione);
            groupBoxMetrics.Location = new Point(12, 407);
            groupBoxMetrics.Name = "groupBoxMetrics";
            groupBoxMetrics.Size = new Size(425, 338);
            groupBoxMetrics.TabIndex = 14;
            groupBoxMetrics.TabStop = false;
            groupBoxMetrics.Text = "Metrics";
            // 
            // F1
            // 
            F1.AutoSize = true;
            F1.Location = new Point(18, 304);
            F1.Name = "F1";
            F1.Size = new Size(52, 15);
            F1.TabIndex = 4;
            F1.Text = "F1-score";
            // 
            // Recall
            // 
            Recall.AutoSize = true;
            Recall.Location = new Point(18, 234);
            Recall.Name = "Recall";
            Recall.Size = new Size(38, 15);
            Recall.TabIndex = 3;
            Recall.Text = "Recall";
            // 
            // Precision
            // 
            Precision.AutoSize = true;
            Precision.Location = new Point(18, 169);
            Precision.Name = "Precision";
            Precision.Size = new Size(55, 15);
            Precision.TabIndex = 2;
            Precision.Text = "Precision";
            // 
            // Confidence
            // 
            Confidence.AutoSize = true;
            Confidence.Location = new Point(18, 107);
            Confidence.Name = "Confidence";
            Confidence.Size = new Size(68, 15);
            Confidence.TabIndex = 1;
            Confidence.Text = "Confidence";
            // 
            // Predizione
            // 
            Predizione.AutoSize = true;
            Predizione.Location = new Point(18, 48);
            Predizione.Name = "Predizione";
            Predizione.Size = new Size(87, 15);
            Predizione.TabIndex = 0;
            Predizione.Text = "Classe predetta";
            // 
            // btnCreaMaschera
            // 
            btnCreaMaschera.Location = new Point(54, 313);
            btnCreaMaschera.Name = "btnCreaMaschera";
            btnCreaMaschera.Size = new Size(135, 44);
            btnCreaMaschera.TabIndex = 15;
            btnCreaMaschera.Text = "Nuova Maschera";
            btnCreaMaschera.UseVisualStyleBackColor = true;
            btnCreaMaschera.Click += btnCreaMaschera_Click;
            // 
            // progressBar2
            // 
            progressBar2.Location = new Point(22, 265);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(200, 23);
            progressBar2.TabIndex = 10;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1470, 24);
            menuStrip1.TabIndex = 16;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exportHeatMapToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exportHeatMapToolStripMenuItem
            // 
            exportHeatMapToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { heatMapToolStripMenuItem, xaiAnalysisToolStripMenuItem, xaiMetricsToolStripMenuItem, mergedResultsToolStripMenuItem });
            exportHeatMapToolStripMenuItem.Name = "exportHeatMapToolStripMenuItem";
            exportHeatMapToolStripMenuItem.Size = new Size(180, 22);
            exportHeatMapToolStripMenuItem.Text = "Export ";
            exportHeatMapToolStripMenuItem.Click += exportHeatMapToolStripMenuItem_Click;
            // 
            // heatMapToolStripMenuItem
            // 
            heatMapToolStripMenuItem.Name = "heatMapToolStripMenuItem";
            heatMapToolStripMenuItem.Size = new Size(180, 22);
            heatMapToolStripMenuItem.Text = "HeatMap";
            heatMapToolStripMenuItem.Click += heatMapToolStripMenuItem_Click;
            // 
            // xaiAnalysisToolStripMenuItem
            // 
            xaiAnalysisToolStripMenuItem.Name = "xaiAnalysisToolStripMenuItem";
            xaiAnalysisToolStripMenuItem.Size = new Size(180, 22);
            xaiAnalysisToolStripMenuItem.Text = "Xai Analysis";
            xaiAnalysisToolStripMenuItem.Click += xaiAnalysisToolStripMenuItem_Click;
            // 
            // xaiMetricsToolStripMenuItem
            // 
            xaiMetricsToolStripMenuItem.Name = "xaiMetricsToolStripMenuItem";
            xaiMetricsToolStripMenuItem.Size = new Size(180, 22);
            xaiMetricsToolStripMenuItem.Text = "Xai Metrics";
            xaiMetricsToolStripMenuItem.Click += xaiMetricsToolStripMenuItem_Click;
            // 
            // mergedResultsToolStripMenuItem
            // 
            mergedResultsToolStripMenuItem.Name = "mergedResultsToolStripMenuItem";
            mergedResultsToolStripMenuItem.Size = new Size(180, 22);
            mergedResultsToolStripMenuItem.Text = "Merged results";
            mergedResultsToolStripMenuItem.Click += mergedResultsToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1470, 866);
            Controls.Add(progressBar2);
            Controls.Add(btnCreaMaschera);
            Controls.Add(groupBoxMetrics);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox3);
            Controls.Add(progressBar1);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(Y);
            Controls.Add(X);
            Controls.Add(labelY);
            Controls.Add(labelX);
            Controls.Add(buttonStartStop);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBoxMetrics.ResumeLayout(false);
            groupBoxMetrics.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonStartStop;
        private Label labelX;
        private Label labelY;
        private Label X;
        private Label Y;
        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button button2;
        private ComboBox comboBox1;
        private ProgressBar progressBar1;
        private PictureBox pictureBox3;
        private Panel panel1;
        private Panel panel2;
        private GroupBox groupBoxMetrics;
        private Label Predizione;
        private Label F1;
        private Label Recall;
        private Label Precision;
        private Label Confidence;
        private Button btnCreaMaschera;
        private ProgressBar progressBar2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exportHeatMapToolStripMenuItem;
        private ToolStripMenuItem heatMapToolStripMenuItem;
        private ToolStripMenuItem xaiAnalysisToolStripMenuItem;
        private ToolStripMenuItem xaiMetricsToolStripMenuItem;
        private ToolStripMenuItem mergedResultsToolStripMenuItem;
    }
}
