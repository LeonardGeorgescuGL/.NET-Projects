using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SchimbValutar
{
    public abstract class EntitateFinanciara
    {
        public string name;
        protected char[] id;
        public static int nrCoduri = 5;

        protected EntitateFinanciara()
        {
            this.name = string.Empty;
            this.id = new char[nrCoduri];
        }

        protected EntitateFinanciara(string name, char[] id)
        {
            this.name = name;
            this.id = new char[nrCoduri];
            id.CopyTo(this.id, 0);
        }

        public abstract string AfiseazaDetalii();
        public abstract float CalculeazaCurs(float suma,Moneda m);
    }
}
