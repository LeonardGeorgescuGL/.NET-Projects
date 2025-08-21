using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchimbValutar
{
    public class Grafic : Control
    {
        public RegistruTranzactii regT;
        public enum TipGrafic { Histograma, PieChart, Linie }
        public TipGrafic tipGrafic = TipGrafic.Histograma;
        private float[,] cursuri = { { 1.2f,2.3f},{ 1.3f,1.0f} };
        private Moneda[] monede = { new Moneda(250,"USD","USD"),new Moneda(100,"RON","RON")};
        private Color culoareGrafic = Color.Blue;
        private Color[] culoriMonede = { Color.Red, Color.Green, Color.Blue, Color.Orange, Color.Purple, Color.Brown };
        public Grafic()
        {
            this.Size = new Size(100, 90);
        }

        public void SetData(RegistruTranzactii regT)
        {
            this.regT = regT;
            monede = regT.getMonede();  
            cursuri = regT.getCursuri();
            Invalidate();
        }
        public void SetMonede(Moneda[] monede)
        {
            this.monede = monede;
        }
        public void SchimbaCuloare(Color nouaCuloare)
        {
            culoareGrafic = nouaCuloare;
            Invalidate();
        }
        private void DeseneazaTitlu(Graphics g, string titlu, Rectangle zona)
        {
            Font fontTitlu = new Font("Arial", 16, FontStyle.Bold);
            Brush brTitlu = new SolidBrush(Color.Black);
            SizeF sizeTitlu = g.MeasureString(titlu, fontTitlu);

            g.DrawString(titlu, fontTitlu, brTitlu, zona.X + (zona.Width - sizeTitlu.Width) / 2, zona.Y - sizeTitlu.Height - 10);
        }
        private void DeseneazaLegenda(Graphics g, string[] monede, Rectangle zona)
        {
            Font fontLegenda = new Font("Arial", 12);
            Brush brText = new SolidBrush(Color.Black);
            int spatiu = 20;

            for (int i = 0; i < monede.Length; i++)
            {
                Brush brMoneda = new SolidBrush(culoriMonede[i%culoriMonede.Length]);
                Rectangle rectColor = new Rectangle(zona.X + zona.Width + 10, zona.Y + i * spatiu, 15, 15);

                g.FillRectangle(brMoneda, rectColor);
                g.DrawRectangle(Pens.Black, rectColor);
                g.DrawString(monede[i], fontLegenda, brText, zona.X + zona.Width + 30, zona.Y + i * spatiu);
            }
        }
        
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Rectangle zonaGrafic = new Rectangle(ClientRectangle.X + 20, ClientRectangle.Y + 60,
                                                 ClientRectangle.Width - 120, ClientRectangle.Height - 100);
            Pen pen = new Pen(Color.Blue, 2);
            g.DrawRectangle(pen, zonaGrafic);
            DeseneazaTitlu(g,"Cursurile Valutare",zonaGrafic);
            string[] monede = this.monede.Select(moneda => moneda.simbol).ToArray();
            DeseneazaLegenda(g, monede, zonaGrafic);

            if (cursuri == null || monede == null) return;

            switch (tipGrafic)
            {
                case TipGrafic.Histograma:
                    DeseneazaHistograma(g, zonaGrafic);
                    break;
                case TipGrafic.PieChart:
                    DeseneazaPieChart(g, zonaGrafic);
                    break;
                case TipGrafic.Linie:
                    DeseneazaLinie(g, zonaGrafic);
                    break;
            }
        }
        private void DeseneazaHistograma(Graphics g, Rectangle zona)
        {
            int nrMonede = cursuri.GetLength(0);
            int nrZile = cursuri.GetLength(1);
            float vMax = cursuri.Cast<float>().Max();

            float latimeBara = zona.Width / (nrMonede * nrZile) * 0.4f;
            float spatiuIntreMonede = zona.Width / nrMonede * 0.7f;
            float spatiuIntreZile = latimeBara * 0.9f;
            Font fontText = new Font("Arial", 10, FontStyle.Bold);
            Brush brFont = new SolidBrush(Color.Black);

            List<(int x, int y, string text)> etichete = new List<(int, int, string)>(); // 🔹 Stocăm temporar etichetele

            for (int i = 0; i < nrMonede; i++)
            {
                Brush brMoneda = new SolidBrush(culoriMonede[i % culoriMonede.Length]);

                for (int j = 0; j < nrZile; j++)
                {
                    int inaltime = (int)((cursuri[i, j] / vMax) * zona.Height);
                    Rectangle rect = new Rectangle(
                        (int)(zona.X + i * spatiuIntreMonede + j * (latimeBara + spatiuIntreZile)),
                        zona.Y + zona.Height - inaltime,
                        (int)latimeBara,
                        inaltime
                    );
                    g.FillRectangle(brMoneda, rect);
                    int yText = (j % 2 == 0) ? rect.Y - fontText.Height : rect.Y + rect.Height / 2 - fontText.Height / 2;
                    etichete.Add((rect.X + rect.Width / 4, yText, $"{cursuri[i, j]:F2} ({monede[i]}, Ziua {j + 1})"));
                }
            }
            foreach (var (x, y, text) in etichete)
            {
                g.DrawString(text, fontText, brFont, x, y);
            }
        }

        private void DeseneazaPieChart(Graphics g, Rectangle zona)
        {
            int nrMonede = cursuri.GetLength(0);
            int nrZile = cursuri.GetLength(1);
            float total = cursuri.Cast<float>().Sum();
            Font fontPie = new Font("Arial", 10, FontStyle.Bold);
            Brush brText = new SolidBrush(Color.Black);
            Pen penContur = new Pen(Color.Black, 2);

            if (total == 0) return;

            float startAngle = 0;
            for (int i = 0; i < nrMonede; i++)
            {
                for (int j = 0; j < nrZile; j++)
                {
                    float valoare = (cursuri[i, j] / total) * 360;
                    Brush brMoneda = new SolidBrush(culoriMonede[i % culoriMonede.Length]);

                    g.FillPie(brMoneda, zona, startAngle, valoare);
                    g.DrawPie(penContur, zona, startAngle, valoare); 

                    PointF center = new PointF(zona.X + zona.Width / 2, zona.Y + zona.Height / 2);
                    float textAngle = startAngle + valoare / 2;

                    float textX = center.X + (float)(Math.Cos(textAngle * Math.PI / 180) * zona.Width / 3);
                    float textY = center.Y + (float)(Math.Sin(textAngle * Math.PI / 180) * zona.Height / 3);

                    g.DrawString($"{monede[i]} Ziua {j + 1} ({cursuri[i, j]:F2})", fontPie, brText, textX, textY);
                    startAngle += valoare;
                }
            }
        }
        private void DeseneazaLinie(Graphics g, Rectangle zona)
        {
            int nrMonede = cursuri.GetLength(0);
            int nrZile = cursuri.GetLength(1);
            float vMax = cursuri.Cast<float>().Max();
            float spatiu = zona.Width / (nrZile + 1); 
            float offsetVertical = zona.Height * 0.05f; 

            Font fontText = new Font("Arial", 10);
            Brush brFont = new SolidBrush(Color.Black);

            for (int i = 0; i < nrMonede; i++)
            {
                Pen penMoneda = new Pen(culoriMonede[i % culoriMonede.Length], 2);
                Brush brPunct = new SolidBrush(culoriMonede[i%culoriMonede.Length]);
                Point[] puncte = new Point[nrZile];

                for (int j = 0; j < nrZile; j++)
                {
                    int x = zona.X + j * (int)spatiu;
                    int y = zona.Y + zona.Height - (int)((cursuri[i, j] / vMax) * (zona.Height * 0.85f)) - (i * (int)offsetVertical);

                    puncte[j] = new Point(x, y);

                }

                if (puncte.Length > 1)
                    g.DrawLines(penMoneda, puncte);
                for(int j =0;j<nrZile; j++)
                {
                    g.FillEllipse(brPunct, puncte[j].X - 4, puncte[j].Y - 4, 8, 8);
                    g.DrawEllipse(Pens.BlueViolet, puncte[j].X -4, puncte[j].Y -4, 8, 8);
                    g.DrawString($"{cursuri[i, j]:F2} ({monede[i]}, Ziua {j + 1})", fontText, brFont, puncte[j].X + 5, puncte[j].Y - 20);
                }
            }
        }
        public void ClearData()
        {
            this.cursuri = new float[0, 0];
            this.monede = new Moneda[0];
            Invalidate();
        }
    }
}
