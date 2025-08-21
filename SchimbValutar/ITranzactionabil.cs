using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchimbValutar
{
    public interface ITranzactionabil
    {
        string Name { get; set; }
        void ProceseazaTranzactie(Moneda[] m, float[,] cursuri);
    }
}
