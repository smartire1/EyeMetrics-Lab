namespace TobiiForm
{
    partial class MaskEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            Hard_Exudate = new Label();
            Microaneurysm = new Label();
            Retinal_Hemorrhage = new Label();
            Neovascularization = new Label();
            Cotton_Wool_Spots = new Label();
            Salva = new Button();
            Annulla = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(504, 504);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.AllowDrop = true;
            button1.BackColor = Color.Yellow;
            button1.Location = new Point(12, 522);
            button1.Name = "button1";
            button1.Size = new Size(93, 42);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Green;
            button2.Location = new Point(214, 522);
            button2.Name = "button2";
            button2.Size = new Size(93, 42);
            button2.TabIndex = 2;
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Magenta;
            button3.Location = new Point(412, 522);
            button3.Name = "button3";
            button3.Size = new Size(93, 42);
            button3.TabIndex = 3;
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.Location = new Point(313, 522);
            button4.Name = "button4";
            button4.Size = new Size(93, 42);
            button4.TabIndex = 4;
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Red;
            button5.Location = new Point(115, 522);
            button5.Name = "button5";
            button5.Size = new Size(93, 42);
            button5.TabIndex = 5;
            button5.UseVisualStyleBackColor = false;
            // 
            // Hard_Exudate
            // 
            Hard_Exudate.AutoSize = true;
            Hard_Exudate.Location = new Point(12, 571);
            Hard_Exudate.Name = "Hard_Exudate";
            Hard_Exudate.Size = new Size(77, 15);
            Hard_Exudate.TabIndex = 6;
            Hard_Exudate.Text = "Hard Exudate";
            // 
            // Microaneurysm
            // 
            Microaneurysm.AutoSize = true;
            Microaneurysm.Location = new Point(118, 571);
            Microaneurysm.Name = "Microaneurysm";
            Microaneurysm.Size = new Size(90, 15);
            Microaneurysm.TabIndex = 7;
            Microaneurysm.Text = "Microaneurysm";
            // 
            // Retinal_Hemorrhage
            // 
            Retinal_Hemorrhage.AutoSize = true;
            Retinal_Hemorrhage.Location = new Point(224, 571);
            Retinal_Hemorrhage.Name = "Retinal_Hemorrhage";
            Retinal_Hemorrhage.Size = new Size(74, 30);
            Retinal_Hemorrhage.TabIndex = 8;
            Retinal_Hemorrhage.Text = "Retinal \r\nHemorrhage";
            Retinal_Hemorrhage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Neovascularization
            // 
            Neovascularization.AutoSize = true;
            Neovascularization.Location = new Point(409, 571);
            Neovascularization.Name = "Neovascularization";
            Neovascularization.Size = new Size(107, 15);
            Neovascularization.TabIndex = 9;
            Neovascularization.Text = "Neovascularization";
            // 
            // Cotton_Wool_Spots
            // 
            Cotton_Wool_Spots.AutoSize = true;
            Cotton_Wool_Spots.Location = new Point(337, 571);
            Cotton_Wool_Spots.Name = "Cotton_Wool_Spots";
            Cotton_Wool_Spots.Size = new Size(44, 45);
            Cotton_Wool_Spots.TabIndex = 10;
            Cotton_Wool_Spots.Text = "Cotton\r\n Wool\r\n Spots";
            Cotton_Wool_Spots.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Salva
            // 
            Salva.Location = new Point(533, 52);
            Salva.Name = "Salva";
            Salva.Size = new Size(75, 23);
            Salva.TabIndex = 11;
            Salva.Text = "Salva";
            Salva.UseVisualStyleBackColor = true;
            Salva.Click += Salva_Click;
            // 
            // Annulla
            // 
            Annulla.AllowDrop = true;
            Annulla.Location = new Point(533, 81);
            Annulla.Name = "Annulla";
            Annulla.Size = new Size(75, 23);
            Annulla.TabIndex = 12;
            Annulla.Text = "Annulla";
            Annulla.UseVisualStyleBackColor = true;
            // 
            // MaskEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 627);
            Controls.Add(Annulla);
            Controls.Add(Salva);
            Controls.Add(Cotton_Wool_Spots);
            Controls.Add(Neovascularization);
            Controls.Add(Retinal_Hemorrhage);
            Controls.Add(Microaneurysm);
            Controls.Add(Hard_Exudate);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Name = "MaskEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaskEditor";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label Hard_Exudate;
        private Label Microaneurysm;
        private Label Retinal_Hemorrhage;
        private Label Neovascularization;
        private Label Cotton_Wool_Spots;
        private Button Salva;
        private Button Annulla;
    }
}