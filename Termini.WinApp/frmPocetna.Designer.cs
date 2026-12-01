namespace Termini.WinApp
{
    partial class frmPocetna
    {
       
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
            pBorder = new Panel();
            btnDodajTermin = new Button();
            flpTermini = new FlowLayoutPanel();
            label2 = new Label();
            label1 = new Label();
            pBorder.SuspendLayout();
            SuspendLayout();
            // 
            // pBorder
            // 
            pBorder.BackColor = Color.FromArgb(37, 42, 64);
            pBorder.Controls.Add(btnDodajTermin);
            pBorder.Controls.Add(flpTermini);
            pBorder.Controls.Add(label2);
            pBorder.Controls.Add(label1);
            pBorder.Location = new Point(12, 22);
            pBorder.Name = "pBorder";
            pBorder.Size = new Size(760, 230);
            pBorder.TabIndex = 0;
            // 
            // btnDodajTermin
            // 
            btnDodajTermin.Location = new Point(680, 48);
            btnDodajTermin.Name = "btnDodajTermin";
            btnDodajTermin.Size = new Size(26, 27);
            btnDodajTermin.TabIndex = 4;
            btnDodajTermin.Text = "+";
            btnDodajTermin.UseVisualStyleBackColor = true;
            btnDodajTermin.Click += btnDodajTermin_Click;
            // 
            // flpTermini
            // 
            flpTermini.AutoScroll = true;
            flpTermini.FlowDirection = FlowDirection.TopDown;
            flpTermini.Location = new Point(17, 74);
            flpTermini.Name = "flpTermini";
            flpTermini.Size = new Size(740, 141);
            flpTermini.TabIndex = 3;
            flpTermini.WrapContents = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(17, 48);
            label2.Name = "label2";
            label2.Size = new Size(140, 23);
            label2.TabIndex = 1;
            label2.Text = "Zakazani termini:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(17, 10);
            label1.Name = "label1";
            label1.Size = new Size(95, 31);
            label1.TabIndex = 0;
            label1.Text = "Termini";
            // 
            // frmPocetna
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(792, 271);
            Controls.Add(pBorder);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmPocetna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pocetna";
            pBorder.ResumeLayout(false);
            pBorder.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pBorder;
        private Label label2;
        private Label label1;
        private FlowLayoutPanel flpTermini;
        private Button btnDodajTermin;
    }
}