using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchimbValutar
{
    public class CasaSchimbValutar : EntitateFinanciara, ICloneable
    {
        private RegistruTranzactii regT;

        public RegistruTranzactii RegT { get => regT; set => regT = value; }

        public CasaSchimbValutar(string name,char[] id) : base(name, id)
        {
            regT = null;
        }

        public override string AfiseazaDetalii()
        {
            string mesaj = string.Empty;
            mesaj+= $"Casa de schimb valutar {this.name} are codul de verificare {this.id.ToString()} " +
                $" si prezinta urmatorul registru de tranzactii: \n";
            mesaj += regT.ToString();
            return mesaj;
        }

        public override float CalculeazaCurs(float suma, Moneda m)
        {
            return suma * m.ConvertToMoneda(1);
        }
        public bool isCasaId(string id)
        {
            return this.id.ToString().Equals(id);
        }

        public string concatenareIdNume()
        {
            return this.name+" "+this.id.ToString();
        }

        public object Clone()
        {
            CasaSchimbValutar csv = new CasaSchimbValutar(this.name,this.id);
            return csv;
        }
    }

}
