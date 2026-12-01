using Termini.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Termini.Servisi
{
    public class TerminServis : BaseServis<Termin>
    {

        public void Remove(Termin termin)
        {
            _dbContext.Remove(termin);
            _dbContext.SaveChanges();
        }

    }
}
