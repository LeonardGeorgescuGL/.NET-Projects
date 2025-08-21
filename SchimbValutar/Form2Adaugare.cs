using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchimbValutar
{
    public partial class Form2Adaugare : Form
    {
        public List<TextBox> listTB = new List<TextBox>();
        public RegistruTranzactii rt1;
        public RegistruTranzactii TranzactiiSalvate { get; private set; }
        public List<Moneda> lisM = new List<Moneda>();
        float[,] cursuri;
        int count,ramase,z;
        public Form2Adaugare(ref RegistruTranzactii rti)
        {
            InitializeComponent();
            count = 0;
            ramase = 0;
            this.rt1 = new RegistruTranzactii();
            rt1 = rti;
            ModificarePanel();
            listTB.Add(tbDen);
            listTB.Add(tbSimbol);
            listTB.Add(tbValoare);
            tbValoare.KeyPress += new KeyPressEventHandler(tbCifre_Key_Press);
        }

        private void ModificarePanel()
        {
            List<Control> listaControale = new List<Control>();

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox || ctrl is Button || ctrl is Label || ctrl is DateTimePicker)
                {
                    listaControale.Add(ctrl);  
                }
            }

            foreach (Control ctrl in listaControale)
            {
                this.Controls.Remove(ctrl);
                panel1.Controls.Add(ctrl);  
            }
        }

        private void tbCifre_Key_Press(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void btnAdaugaLinie_Click_1(object sender, EventArgs e)
        {
            z = Convert.ToInt32(tbNrMon.Text);
            if (count < (z-1))
            {
                int X = listTB[0].Location.X;
                int Y = listTB[listTB.Count - 1].Location.Y;
                int distantaTB = listTB[1].Location.X - listTB[0].Location.X;

                for (int i = 0; i < 3; i++)
                {
                    TextBox tb = new TextBox();
                    tb.Location = new Point(X, Y + 40);
                    X += distantaTB;
                    tb.Width = tbDen.Width;
                    if(i==3)
                        tb.KeyPress += new KeyPressEventHandler(tbCifre_Key_Press);
                    listTB.Add(tb);
                    panel1.Controls.Add(tb);
                }
                this.Refresh();
                count++;
            }
        }

        private void salveazaTranzactie()
        {
            z = Convert.ToInt32(tbNrMon.Text);
            ramase = (z-1) - count;
            if (ramase <= 0)
            {
                rt1.Name = tb1.Text;
                rt1.dataInceput = dateTimePicker1.Value;
                MessageBox.Show(rt1.afiseazaData());
                rt1.nrMonede = Convert.ToInt32(tbNrMon.Text);
                rt1.nrZile = Convert.ToInt32(tbNrZile.Text);
                rt1.moneda_Conversie = tbMonDorita.Text;
                errorProvider1.Clear();
                for (int i = 0; i < listTB.Count; i += 3)
                {
                    if (listTB[i].Text == "")
                        errorProvider1.SetError(listTB[i], "Introduceti denumirea!");
                    else if (listTB[i + 1].Text == "")
                        errorProvider1.SetError(listTB[i + 1], "Introduceti simbol corect!");
                    else if (listTB[i + 2].Text == "")
                        errorProvider1.SetError(listTB[i + 2], "Introduceti valoarea!");
                    else
                    {
                        string denumire = listTB[i].Text;
                        string simbol = listTB[i + 1].Text;
                        string valoareText = listTB[i + 2].Text.Replace(",", ".");
                        double valoare;
                        if (!double.TryParse(valoareText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valoare))
                        {
                            MessageBox.Show($"Valoarea '{listTB[i + 2].Text}' nu este validă!");
                            return;
                        }
                        Moneda mon = new Moneda((float)valoare, denumire, simbol);
                        lisM.Add(mon);
                    }
                }
                Moneda[] m = new Moneda[lisM.Count];
                //MessageBox.Show(lisM.Count.ToString());
                for (int i = 0; i < lisM.Count; i++)
                {
                    m[i] = (Moneda)lisM[i].Clone();
                    //MessageBox.Show(m[i].ToString());
                }
                rt1.ProceseazaTranzactie(m, cursuri);
            } else
            {
                MessageBox.Show("Mai aveti monede de introdus: " + ramase);
                return;
            }
        }

        private void btnCursuri_Click(object sender, EventArgs e)
        {
            int nrMon = Convert.ToInt32(tbNrMon.Text);
            int nrZile = Convert.ToInt32(tbNrZile.Text);
            cursuri = new float[nrMon,nrZile];
            FormaAdaugaCursuri fac = new FormaAdaugaCursuri(nrMon,nrZile,ref cursuri); 
            fac.ShowDialog();
            btnCursuri.Enabled = false;
        }

        private void btnConversie_Click(object sender, EventArgs e)
        {
            float sumaConv = 0;
            Moneda[] m = lisM.ToArray();
            for (int j = 0; j < m.Length; j++)
            {
                if (m[j].simbol == "RON")
                {
                    if (tbMonDorita.Text.Equals("USD"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.22f);
                    }
                    else if (tbMonDorita.Text.Equals("EUR"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.20f);
                    }
                    else if (tbMonDorita.Text.Equals("GBP"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.17f);
                    }
                }
                else if (m[j].simbol == "EUR")
                {
                    if (tbMonDorita.Text.Equals("USD"))
                    {
                        sumaConv += m[j].ConvertToMoneda(1.12f);
                    }
                    else if (tbMonDorita.Text.Equals("RON"))
                    {
                        sumaConv += m[j].ConvertToMoneda(5.12f);
                    }
                    else if (tbMonDorita.Text.Equals("GBP"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.85f);
                    }
                }
                else if (m[j].simbol == "USD")
                {
                    if (tbMonDorita.Text.Equals("EUR"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.89f);
                    }
                    else if (tbMonDorita.Text.Equals("RON"))
                    {
                        sumaConv += m[j].ConvertToMoneda(4.55f);
                    }
                    else if (tbMonDorita.Text.Equals("GBP"))
                    {
                        sumaConv += m[j].ConvertToMoneda(0.75f);
                    }
                }
                else
                {
                    if (tbMonDorita.Text.Equals("USD"))
                    {
                        sumaConv += m[j].ConvertToMoneda(1.33f);
                    }
                    else if (tbMonDorita.Text.Equals("RON"))
                    {
                        sumaConv += m[j].ConvertToMoneda(6.04f);
                    }
                    else if (tbMonDorita.Text.Equals("EUR"))
                    {
                        sumaConv += m[j].ConvertToMoneda(1.18f);
                    }
                }
                tbConversie.Text = sumaConv.ToString()+" "+tbMonDorita.Text.ToString();
                string valoareText = tbConversie.Text.Split(' ')[0];
                if (!double.TryParse(valoareText.Replace(',','.'),System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out rt1.suma_convertita))
                {
                    MessageBox.Show($"Valoarea '{tbConversie.Text}' nu este validă!");
                    return;
                }
                btnConversie.Enabled = false;
            }
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            salveazaTranzactie();
            this.TranzactiiSalvate = rt1;
            if (ramase <= 0)
            {
                btnSalveaza.Enabled = false;
            }
        }
    }
}
