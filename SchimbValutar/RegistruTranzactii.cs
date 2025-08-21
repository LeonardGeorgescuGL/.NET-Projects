using Microsoft.SqlServer.Server;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SchimbValutar
{
    public class RegistruTranzactii : ITranzactionabil, IComparable, IEnumerable<string>
    {
        public string _name;
        public string Name { get => _name; set => _name = value; }
        public DateTime dataInceput;
        private List<string> denumiriMonede  = new List<string>();
        public int nrMonede;
        private Moneda[] monede;
        public int nrZile;
        private float[,] cursuri;
        public double suma_convertita = 0;
        public string moneda_Conversie;

        public RegistruTranzactii()
        {
            this.monede = new Moneda[0];
            this.cursuri = new float[0,0];
        }

        public RegistruTranzactii(string name, DateTime dataInceput, 
            int nrMonede, Moneda[] monede, int nrZile, float[,] cursuri)
        {
            Name = name;
            this.dataInceput = dataInceput;
            this.denumiriMonede = new List<string>();
            for(int i =0;i< nrMonede;i++)
                this.denumiriMonede.Add(monede[i].denumire);
            this.nrMonede = nrMonede;
            this.monede = new Moneda[nrMonede];
            Array.Copy(monede, this.monede, this.monede.Length);
            this.nrZile = nrZile;
            this.cursuri = new float[nrMonede,nrZile];
            for(int i =0;i<nrMonede;i++)
               for(int j=0;j<nrZile;j++)
                    this.cursuri[i,j] = cursuri[i,j];
        }

        public void ProceseazaTranzactie(Moneda[] m, float[,] c)
        {
            if(m!=null && c!=null && m.Length>0 && c.GetLength(0)>0)
            {
                nrMonede = m.Length;
                monede = new Moneda[m.Length]; 
                for (int i = 0; i < nrMonede; i++)
                {// nrMonede++;
                 // Moneda[] copie = new Moneda[nrMonede];
                 // Array.Copy(monede,copie, nrMonede);
                 // copie[nrMonede-1] = m;
                 // monede =  copie;
                 //Array.Resize(ref monede, nrMonede);
                 //monede[nrMonede - 1] = m;
                    denumiriMonede.Add(m[i].denumire);
                    monede[i] = m[i];
                }
                nrZile = c.GetLength(1);
                cursuri = new float[nrMonede,nrZile];
                for(int i = 0;i<nrMonede;i++)
                    for(int j=0; j<nrZile;j++)
                        cursuri[i,j] = c[i,j];
            }
        }

        public Moneda[] getMonede()
        {
            Moneda[] m = new Moneda[nrMonede];
            Array.Copy(this.monede,m,nrMonede);
            return m;
        }

        public float[,] getCursuri()
        {
            float[,] copie = new float[nrMonede,nrZile];
            for (int i = 0; i < nrMonede; i++)
                for (int j = 0; j < nrZile; j++)
                    copie[i, j] = cursuri[i, j];
            return copie;
        }

        public void setMonede(Moneda[] m)
        {
            this.monede = new Moneda[m.Length];
            Array.Copy(m, this.monede,m.Length);
        }
        public void setCursuri(float[,] cursuri)
        {
            this.cursuri = new float[nrMonede,nrZile];
            for (int i = 0; i < nrMonede; i++)
                for (int j = 0; j < nrZile; j++)
                    this.cursuri[i, j] = cursuri[i, j];
        }

        public Moneda this[int index]
        {
            get => monede[index];
            set => monede[index] = value;
        }

        public float this[int moneda, int ziua]
        { 
            get => cursuri[moneda, ziua];
            set => cursuri[moneda, ziua] = value;
        }


        public IEnumerator<string> GetEnumerator()
        {
            foreach(String m in denumiriMonede)
                yield return m;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int CompareTo(object obj)
        {
            if(obj == null) throw new ArgumentNullException(nameof(obj));
            else
            {
                RegistruTranzactii RT = (RegistruTranzactii)obj;
                return this.dataInceput.CompareTo(RT.dataInceput);
            }
        }
        
        public static explicit operator Moneda(RegistruTranzactii RT)
        {
            return (Moneda)RT[0];
        }

        public static RegistruTranzactii operator+(RegistruTranzactii rt,int i)
        {
            Moneda[] m = new Moneda[rt.nrMonede];
            Array.Copy(rt.monede, m, rt.nrMonede);
            m[i]++;
            return new RegistruTranzactii(rt.Name, rt.dataInceput, rt.nrMonede, m, rt.nrZile, rt.cursuri);
        }

        public static bool operator>(RegistruTranzactii rt1,RegistruTranzactii rt2)
        {
            return rt1.dataInceput>rt2.dataInceput;
        }
        public static bool operator <(RegistruTranzactii rt1, RegistruTranzactii rt2)
        {
            return rt1.dataInceput < rt2.dataInceput;
        }

        public string afiseazaData()
        {
            return $"Anul: {this.dataInceput.Year}/Luna {dataInceput.Month}/Ziua {dataInceput.Day}";
        }

        public string schimbareCurs(Moneda m)
        {
            bool crestere = true;
            bool scadere = true;
            int i = m.indexMonedaTranzactii(this);
            if (i == -1)
                return "NU EXISTA";
            for(int j = 1;j<nrZile;j++)
            {
                if (cursuri[i, j] > cursuri[i, j - 1] )
                    scadere = false;
                else if(cursuri[i, j] < cursuri[i, j - 1])
                    crestere = false;
            }
            if (crestere)
                return "Curs in crestere";
            else if (scadere)
                return "Curs in scadere";
            else
                return "Curs cu fluctuatii";
        }

        public int monedeAsemenea(string simbol)
        {
            int nr = 0;
            for(int i=0;i<nrMonede; i++)
            {
                if (monede[i].verificaSimbol(simbol))
                    nr++;
            }
            return nr;
        }

        //public override string ToString()
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append($"{Name} la data {dataInceput.ToString()}, cu urmatoarele monede tranzactionate: [");
        //    int maxIndex = Math.Min(nrMonede, monede.Length);
        //    //MessageBox.Show(maxIndex.ToString());
        //    for (int i = 0; i < maxIndex; i++)
        //    {
        //        sb.Append(this.monede[i].getValoare() + " " + this.monede[i].simbol + "/");
        //    }
        //    sb.Append($"], convertite la suma de {suma_convertita} {moneda_Conversie}");
        //    return sb.ToString();
        //}


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{Name} la data {dataInceput.ToString()}, cu urmatoarele monede tranzactionate: [");

            int maxIndex = Math.Min(nrMonede, monede.Length);
            HashSet<string> monedeUnice = new HashSet<string>();
            Dictionary<string, float> totalValoriMonede = new Dictionary<string, float>();

            for (int i = 0; i < maxIndex; i++)
            {
                string simbol = monede[i].simbol;
                float valoare = monede[i].getValoare();

                monedeUnice.Add(simbol); 
                if (!totalValoriMonede.ContainsKey(simbol))
                {
                    totalValoriMonede[simbol] = 0; 
                }
                totalValoriMonede[simbol] += valoare; 
            }

            foreach (string simbol in monedeUnice)
            {
                sb.Append($"{totalValoriMonede[simbol]} {simbol}/");
            }
            sb.Append($"], convertite la suma de {suma_convertita} {moneda_Conversie}");
            return sb.ToString();
        }

    }
}
