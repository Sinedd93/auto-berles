using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public class BerlesIdoszak
    {
        public DateTime Kezdet { get; }
        public DateTime Vege { get; }

        public BerlesIdoszak(DateTime kezdet, DateTime vege)
        {
            if (kezdet < DateTime.Now)
                throw new ArgumentException("Nem lehet múlt");

            if (vege <= kezdet)
                throw new ArgumentException("Vége hibás");

            Kezdet = kezdet;
            Vege = vege;
        }
    }
}
