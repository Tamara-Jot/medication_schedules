namespace Termini.WinApp
{
    partial class frmDodajTermin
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
            lblNazivLijeka = new Label();
            txtLijek = new TextBox();
            lblVrijemeUzimanja = new Label();
            dtPVrijemeUzimanja = new DateTimePicker();
            btnDodaj = new Button();
            btnOtkazi = new Button();
            SuspendLayout();
            // 
            // lblNazivLijeka
            // 
            lblNazivLijeka.AutoSize = true;
            lblNazivLijeka.Font = new Font("Nirmala UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNazivLijeka.ForeColor = Color.White;
            lblNazivLijeka.Location = new Point(27, 27);
            lblNazivLijeka.Name = "lblNazivLijeka";
            lblNazivLijeka.Size = new Size(88, 20);
            lblNazivLijeka.TabIndex = 0;
            lblNazivLijeka.Text = "Naziv lijeka:";
            // 
            // txtLijek
            // 
            txtLijek.Location = new Point(27, 65);
            txtLijek.Name = "txtLijek";
            txtLijek.Size = new Size(296, 27);
            txtLijek.TabIndex = 1;
            // 
            // lblVrijemeUzimanja
            // 
            lblVrijemeUzimanja.AutoSize = true;
            lblVrijemeUzimanja.Font = new Font("Nirmala UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVrijemeUzimanja.ForeColor = Color.White;
            lblVrijemeUzimanja.Location = new Point(27, 129);
            lblVrijemeUzimanja.Name = "lblVrijemeUzimanja";
            lblVrijemeUzimanja.Size = new Size(126, 20);
            lblVrijemeUzimanja.TabIndex = 0;
            lblVrijemeUzimanja.Text = "Vrijeme uzimanja:";
            // 
            // dtPVrijemeUzimanja
            // 
            dtPVrijemeUzimanja.CustomFormat = "HH:mm";
            dtPVrijemeUzimanja.Format = DateTimePickerFormat.Custom;
            dtPVrijemeUzimanja.Location = new Point(27, 165);
            dtPVrijemeUzimanja.Name = "dtPVrijemeUzimanja";
            dtPVrijemeUzimanja.ShowUpDown = true;
            dtPVrijemeUzimanja.Size = new Size(139, 27);
            dtPVrijemeUzimanja.TabIndex = 2;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(169, 252);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(74, 36);
            btnDodaj.TabIndex = 3;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.Location = new Point(249, 252);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(74, 36);
            btnOtkazi.TabIndex = 3;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = true;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // frmDodajTermin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(341, 297);
            ControlBox = false;
            Controls.Add(btnOtkazi);
            Controls.Add(btnDodaj);
            Controls.Add(dtPVrijemeUzimanja);
            Controls.Add(txtLijek);
            Controls.Add(lblVrijemeUzimanja);
            Controls.Add(lblNazivLijeka);
            Name = "frmDodajTermin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dodaj termin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNazivLijeka;
        private TextBox txtLijek;
        private Label lblVrijemeUzimanja;
        private DateTimePicker dtPVrijemeUzimanja;
        private Button btnDodaj;
        private Button btnOtkazi;
    }
}