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
using System.Net.Http;

namespace Termini.WinApp
{
    public partial class frmDodajTermin : Form
    {
        public frmDodajTermin()
        {
            InitializeComponent();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidirajPolja()
        {
            string nazivLijeka = txtLijek.Text;

            if (nazivLijeka.Length == 0)
            {
                MessageBox.Show(
                    "Naziv lijeka je obavezan",
                    "Nevalidan unos",
                    MessageBoxButtons.OK
                    );
                return false;
            }


            return true;
        }
        
        private Termin getTermin()
        {
            var termin = new Termin
            {
                NazivLijeka = txtLijek.Text,
                VrijemeUzimanja = dtPVrijemeUzimanja.Text
            };
            return termin;
        }

        private async void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidirajPolja())
                return;

            var termin = getTermin();
            var termiServis = new TerminServis();
            termiServis.Add(termin);
            Close();
        }

       
    }
}
