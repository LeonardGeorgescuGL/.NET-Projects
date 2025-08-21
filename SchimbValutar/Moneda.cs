using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace SchimbValutar
{
    public class Moneda : IMonetizabil,ICloneable,IComparable<Moneda>
    {
        private float valoare;
        public string denumire { get; set; }
        public string simbol { get; set; }
        public Moneda()
        {
            valoare = 0;
            denumire = "";
            simbol = "";
        }
        public Moneda(float valoare, string denumire, string simbol)
        {
            this.valoare = valoare;
            this.denumire = denumire;
            this.simbol = simbol;
        }
        public float getValoare() => valoare;
        public void setValoare (float valoare) => this.valoare = valoare;

        public object Clone()
        {
            Moneda m = new Moneda(this.valoare,this.denumire,this.simbol);
            return m;
            throw new NotImplementedException();
        }

        public int CompareTo(Moneda otherM)
        {
            return this.valoare.CompareTo(otherM.valoare);
            throw new NotImplementedException();
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;
            else
            {
                if (obj is Moneda)
                {
                    Moneda m = (Moneda)obj;
                    return this.denumire.Equals(m.denumire) && this.valoare == m.valoare &&
                           this.simbol.Equals(m.simbol);
                }
                else return false;
            }
        }

        public override string ToString()
        {
           return $"{valoare} {simbol}";
        }

        public float ConvertToMoneda(float suma)
        {
            return this.valoare * suma;
        }

        public float getValoareActuala(DateTime dateTime, float suma)
        {
            if (dateTime == null)
                return 0;
            else
            {
                DateTime dateTime2 = DateTime.Now;
                if (dateTime2.Equals(dateTime))
                    return this.valoare;
                else return this.valoare * suma;
            }
        }

        public int indexMonedaTranzactii(RegistruTranzactii rt)
        {
            for(int i =0;i<rt.nrMonede;i++)
            {
                if (rt.getMonede()[i].Equals(this))
                    return i;
            }
            return -1;
        }

        public static float sumaTotala(Moneda[] mo)
        {
            float valoareT = mo.Sum(x => x.valoare);
            return valoareT;
        }

        public bool verificaSimbol(string simbol)
        {
            return this.simbol.Equals(simbol);
        }
        public static Moneda operator+(Moneda m1,Moneda m2)
        {
            Moneda m =  new Moneda(m1.valoare+m2.valoare,m1.denumire,m2.simbol);
            return m;
        }
        public static Moneda operator-(Moneda m1, Moneda m2)
        {
            float v = 0F;
            if (m1.valoare > m2.valoare)
                v = m1.valoare - m2.valoare;
            else
                v= m2.valoare- m1.valoare;
            Moneda m = new Moneda(v, m1.denumire, m2.simbol);
            return m;
        }
        public static bool operator <(Moneda m1, Moneda m2)
            => m1.valoare < m2.valoare;
        public static bool operator>(Moneda m1, Moneda m2)
            => m1.valoare > m2.valoare;
        public static Moneda operator++(Moneda m)
            => new Moneda(m.valoare++, m.denumire, m.simbol);
        public static Moneda operator--(Moneda m)
          => new Moneda(m.valoare--, m.denumire, m.simbol);
        public static Moneda operator*(Moneda m, float procent)
            => new Moneda(m.valoare += m.valoare * procent, m.denumire, m.simbol);
        public static Moneda operator/(float procent, Moneda m)
            => new Moneda(m.valoare-=m.valoare * procent,m.denumire,m.simbol);
        public static implicit operator float(Moneda m) => m.valoare;
    }
}
