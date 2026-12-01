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
    public partial class frmPocetna : Form
    {
        public frmPocetna()
        {
            InitializeComponent();
            UcitajTermine();
        }

        private void UcitajTermine()
        {
            flpTermini.Controls.Clear();
            var terminSevis = new TerminServis();
            var termini = terminSevis.GetAll();

            for (int i = 0; i < termini.Count; i++)
            {
                flpTermini.Controls.Add(new ucTermin(termini[i]));
            }
          
        }
        private void btnDodajTermin_Click(object sender, EventArgs e)
        {
            var frmDodajT = new frmDodajTermin();
            frmDodajT.ShowDialog();
            UcitajTermine();
        }
    }
}
