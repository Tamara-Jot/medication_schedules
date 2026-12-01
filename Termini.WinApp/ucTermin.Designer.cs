namespace Termini.WinApp
{
    partial class ucTermin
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox2 = new PictureBox();
            lblNazivLijeka = new Label();
            lblVrijemeUzimanja = new Label();
            btnBrisanje = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.icons8_alarm_clock_48;
            pictureBox2.Location = new Point(598, 1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(48, 48);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // lblNazivLijeka
            // 
            lblNazivLijeka.AutoSize = true;
            lblNazivLijeka.Font = new Font("Nirmala UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNazivLijeka.ForeColor = Color.White;
            lblNazivLijeka.Location = new Point(57, 16);
            lblNazivLijeka.Name = "lblNazivLijeka";
            lblNazivLijeka.Size = new Size(56, 20);
            lblNazivLijeka.TabIndex = 6;
            lblNazivLijeka.Text = "Doza 1";
            // 
            // lblVrijemeUzimanja
            // 
            lblVrijemeUzimanja.AutoSize = true;
            lblVrijemeUzimanja.Font = new Font("Nirmala UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVrijemeUzimanja.ForeColor = Color.White;
            lblVrijemeUzimanja.Location = new Point(539, 16);
            lblVrijemeUzimanja.Name = "lblVrijemeUzimanja";
            lblVrijemeUzimanja.Size = new Size(53, 20);
            lblVrijemeUzimanja.TabIndex = 7;
            lblVrijemeUzimanja.Text = "Termin";
            // 
            // btnBrisanje
            // 
            btnBrisanje.Location = new Point(660, 13);
            btnBrisanje.Name = "btnBrisanje";
            btnBrisanje.Size = new Size(26, 27);
            btnBrisanje.TabIndex = 8;
            btnBrisanje.Text = "-";
            btnBrisanje.UseVisualStyleBackColor = true;
            btnBrisanje.Click += btnBrisanje_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_pill_48;
            pictureBox1.Location = new Point(3, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // ucTermin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(37, 42, 64);
            Controls.Add(btnBrisanje);
            Controls.Add(lblVrijemeUzimanja);
            Controls.Add(lblNazivLijeka);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Name = "ucTermin";
            Size = new Size(693, 50);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox2;
        private Label lblNazivLijeka;
        private Label lblVrijemeUzimanja;
        private Button btnBrisanje;
        private PictureBox pictureBox1;
    }
}
