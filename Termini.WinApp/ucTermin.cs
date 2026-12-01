using Termini.Data.Modeli;
using Termini.Servisi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Termini.WinApp
{
    public partial class ucTermin : UserControl
    {
        private Termin _termin;

        public ucTermin(Termin termin)
        {
            InitializeComponent();
            _termin = termin;
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            var termin = _termin;
            if (termin == null)
                return;
            lblNazivLijeka.Text = termin.NazivLijeka;
            lblVrijemeUzimanja.Text = termin.VrijemeUzimanja;
        }

        private void btnBrisanje_Click(object sender, EventArgs e)
        {
            var terminServis = new TerminServis();
            terminServis.Remove(_termin);
            this.Parent.Controls.Remove(this);

        }

    

        private void btnUzeto_Click(object sender, EventArgs e)
        {
            var terminServis = new TerminServis();


            MessageBox.Show(
             "Terapija je uzeta",
             "Terapija uzeta",
             MessageBoxButtons.OK
            );
        }
    }
}
