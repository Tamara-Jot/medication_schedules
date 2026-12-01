using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Termini.Data.Modeli
{
    public class Termin
    {
      public int Id { get; set; }
        public string NazivLijeka { get; set; } = "";
        public string VrijemeUzimanja { get; set; } = "";
    }
}
