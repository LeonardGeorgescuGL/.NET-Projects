using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace SchimbValutar
{
    public partial class Form1 : Form
    {
        List<RegistruTranzactii> rt1 = new List<RegistruTranzactii>();
        CasaSchimbValutar csv;
        Grafic grafic = new Grafic();
        SqlConnection connection = new SqlConnection("Data Source = (localdb)\\ProjectModels; Initial Catalog = BD_TRANZACTII;" +
                "Integrated Security = True; Connect Timeout = 30;Encrypt = False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;" +
                "MultiSubnetFailover=False");
        SqlDataAdapter adapter = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        BazaDeDate bd;
        int nextId;
        public Form1()
        {
            InitializeComponent();
            toolTip1.AutoPopDelay = 3000;
            toolTip1.InitialDelay = 500;
            toolTip1.ReshowDelay = 200;
            toolTip1.IsBalloon = true;
            fisiereToolStripMenuItem.ToolTipText = "Optiuni pentru fisiere binar si text!";
            textToolStripMenuItem.ToolTipText = "Salvare date tranzactii text.";
            textToolStripMenuItem1.ToolTipText = "Citire in textbox date tranzactii.";
            binarToolStripMenuItem.ToolTipText = "Salvare date Casa Valutara in binar.";
            binarToolStripMenuItem1.ToolTipText = "Citire din binar in text box data Casa.";
            toolTip1.SetToolTip(btnPopulare, "Afiseaza detalii cu privire la monedele tranzactionate.");
            toolTip1.SetToolTip(btnTV, "Afiseaza ierarhic monedele dupa cursuri.");
            csv = new CasaSchimbValutar("Casa de AUR","2198A".ToCharArray());
            tvTranzactii.Visible = false;
            gbGr.Visible = false;
            label3.Visible = false;
            tbDenReg.Visible = false;
            grafic.Location = new Point(50, 50);
            grafic.Size = new Size(400, 250);
            grafic.Visible = false;
            grafic.BringToFront();
            splitContainer1.Panel2.Controls.Add(grafic);
            bd = new BazaDeDate();
        }
        private void btnAdaugaTr_Click(object sender, EventArgs e)
        {
            RegistruTranzactii rt = new RegistruTranzactii();
            Form2Adaugare form2 = new Form2Adaugare(ref rt);
            form2.ShowDialog();
            if (rt != null)
            {
                rt1.Add(rt);
                //for (int i = 0; i < rt1.Count; i++)
                //{
                //    MessageBox.Show(rt.ToString(),"Info",MessageBoxButtons.
                //        OKCancel,MessageBoxIcon.Information);
                //}
                csv.RegT = rt;
                tvTranzactii.Visible = false;
                //connection.Open();
                //cmd = new SqlCommand("SELECT MAX(IdTranzactie) FROM Tranzactii", connection);
                //object result = cmd.ExecuteScalar();
                //connection.Close();

                //if (result != DBNull.Value)
                //{
                //    nextId = Convert.ToInt32(result) + 1;
                //}
                //cmd = new SqlCommand("INSERT INTO Tranzactii(IdTranzactie,[Nume Registru],[Numar monede],[Valoare Conversie]," +
                //    "[Data Tranzactie],[Moneda Ceruta])" +
                //    "VALUES(@IdTranzactie,@NumeRegistru,@Numarmonede,@ValoareConversie,@DataTranzactie,@MonedaCeruta)",connection);
                //cmd.Parameters.AddWithValue("@IdTranzactie",nextId);
                //cmd.Parameters.AddWithValue("@NumeRegistru", rt._name);
                //cmd.Parameters.AddWithValue("@Numarmonede", rt.nrMonede);
                //cmd.Parameters.AddWithValue("@ValoareConversie",rt.suma_convertita);
                //cmd.Parameters.AddWithValue("@DataTranzactie", rt.dataInceput);
                //cmd.Parameters.AddWithValue("@MonedaCeruta", rt.moneda_Conversie);
                //cmd.ExecuteNonQuery();
                //connection.Close();
            }
            else MessageBox.Show("Nu se salveaza corect!");
        }

        private void btnAfiseazaTr_Click(object sender, EventArgs e)
        {
            tvTranzactii.Visible=false;
            tbAfisare.Clear();
            foreach(RegistruTranzactii rt in rt1)
            {
                tbAfisare.Text += rt.ToString();
                tbAfisare.Text += Environment.NewLine;
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (tbIndexTranzactie.Text.Length > 0)
            {
                if (int.TryParse(tbIndexTranzactie.Text, out int index))
                {
                    if (index > 0 && index <= rt1.Count)
                    {
                        if (rt1[index - 1] != null)
                        {
                            MessageBox.Show($"Se va șterge tranzacția #{index}: {rt1[index - 1].ToString()}");
                            rt1.RemoveAt(index - 1);
                        }
                        else
                        {
                            MessageBox.Show("Nu exista tranzactii de sters!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Index invalid! Introdu un număr corect.");
                    }
                }
                else
                {
                    MessageBox.Show("Te rog să introduci un număr valid.");
                }
            }
            else
            {
                MessageBox.Show("Introduceti indexul tranzactiei care vreti sa fie eliminata in casuta din stanga butonului!");
            }
        }

        private void textToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "(*.txt)|*.txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(saveFileDialog1.FileName);
                foreach (RegistruTranzactii rt in rt1)
                {
                    sw.WriteLine(rt.ToString());
                }
                sw.Close();
                MessageBox.Show("Fisier salvat cu succes!");
            }
        }

        private void textToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            tvTranzactii.Visible = false;
            openFileDialog1.Filter = "(*.txt)|*.txt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(openFileDialog1.FileName);
                tbAfisare.Clear();
                tbAfisare.Text = sr.ReadToEnd();
                sr.Close();
            }
        }

        private void binarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "(*.dat)|*.dat";
            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(saveFileDialog1.FileName,FileMode.Create,FileAccess.Write);
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, csv);
                fs.Close();
            }
        }

        private void binarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "(*.dat)|*.dat";
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                CasaSchimbValutar csv1 = (CasaSchimbValutar)bf.Deserialize(fs);
                tbAfisare.Clear();
                tbAfisare.Text = csv1.AfiseazaDetalii();
            }
        }

        private void btnPopulare_Click(object sender, EventArgs e)
        {
            foreach(RegistruTranzactii rT in rt1)
            {
                Moneda[] m = rT.getMonede();
                foreach(Moneda m2 in m)
                {
                    ListViewItem item = new ListViewItem(m2.denumire);
                    item.SubItems.Add(m2.simbol);
                    item.SubItems.Add(m2.getValoare().ToString());
                    item.SubItems.Add(rT.monedeAsemenea(m2.simbol).ToString());
                    lvAfisare.Items.Add(item);
                }
            }
        }

        private void stergereLVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(ListViewItem it in lvAfisare.Items)
                if(it.Checked) 
                    it.Remove();
        }

        private void lvAfisare_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if(e.Item.Checked)
                e.Item.BackColor=Color.Purple;
        }

        private void btnTV_Click(object sender, EventArgs e)
        {
            tvTranzactii.Visible = true;
            int i = 0;
            foreach (RegistruTranzactii rt in rt1)
            {
                Moneda[] m = rt.getMonede();
                foreach (Moneda m2 in m)
                {
                    TreeNode parinte = new TreeNode($"Moneda {i + 1}");
                    tvTranzactii.Nodes.Add(parinte);
                    TreeNode copil = new TreeNode(m2.simbol + "=>" + m2.getValoare().ToString());
                    parinte.Nodes.Add(copil);
                    TreeNode copil2 = new TreeNode(rt.schimbareCurs(m2));
                    parinte.Nodes.Add(copil2);
                }
            }
            tvTranzactii.ExpandAll();
        }

        private void stergereTVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode nodSelectat = tvTranzactii.SelectedNode;
            if (nodSelectat != null)
            {
                nodSelectat = tvTranzactii.SelectedNode.NextNode;
            }
            else
            {
                if(nodSelectat.PrevNode != null)
                {
                    nodSelectat = tvTranzactii.SelectedNode.PrevNode;
                }
            }
            tvTranzactii.SelectedNode.Remove();
            tvTranzactii.SelectedNode = nodSelectat;
        }

        private void alegereGraficDeAfisatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gbGr.Visible = true;
            label3.Visible = true;
            tbDenReg.Visible = true;
            tbDenReg.Focus();
        }
        private RegistruTranzactii GasesteRegistru()
        {
            string numeRegistru = tbDenReg.Text.Trim();

            if (string.IsNullOrEmpty(numeRegistru))
            {
                MessageBox.Show("Introduceți un nume de registru înainte de a selecta un tip de grafic!");
                return null;
            }

            foreach (var r in rt1)
            {
                if (r.Name == numeRegistru)
                {
                    return r;
                }
            }
            MessageBox.Show($"Registrul '{numeRegistru}' nu a fost găsit!");
            return null;
        }
        
        private void ActualizeazaGrafic()
        {
            RegistruTranzactii reg = GasesteRegistru();
            if (reg == null || reg.getMonede().Length == 0 || reg.getCursuri().Length == 0)
            {
                grafic.Visible = true; 
                grafic.BringToFront();
                return;
            }
            Moneda[] mon = reg.getMonede();
            grafic.SetMonede(mon);
            grafic.SetData(reg);
            grafic.Invalidate();
            grafic.Visible = true;
            grafic.BringToFront();
        }


        private void tbDenReg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ActualizeazaGrafic();
            }
        }

        private void rbH_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbH.Checked) return;
            grafic.tipGrafic = Grafic.TipGrafic.Histograma;
            ActualizeazaGrafic();
        }

        private void rbP_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbP.Checked) return;
            grafic.tipGrafic = Grafic.TipGrafic.PieChart;
            ActualizeazaGrafic();
        }

        private void rbL_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbL.Checked) return;
            grafic.tipGrafic = Grafic.TipGrafic.Linie;
            ActualizeazaGrafic();
        }

        private void splitContainer1_Panel2_Resize(object sender, EventArgs e)
        {
            if(grafic==null) return;
            grafic.Size = new Size(splitContainer1.Panel2.Width - 100,
                splitContainer1.Panel2.Height - 100);
            grafic.BringToFront();
        }
        private void salvare_bmp(Control c,string nume_fisier)
        {
            grafic.BringToFront();
            splitContainer1.Panel2.Refresh();
            splitContainer1.Panel2.Invalidate();

            Bitmap img = new Bitmap(c.Width,c.Height);
            c.DrawToBitmap(img,new Rectangle(c.ClientRectangle.X,c.ClientRectangle.Y,
                c.ClientRectangle.Width,c.ClientRectangle.Height));
            img.Save(nume_fisier);
            img.Dispose();
        }
        private void salvareGraficBMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            salvare_bmp(splitContainer1.Panel2, "Grafic_" + DateTime.Now.ToString("dd-MM-yyyy") + ".bmp");
            MessageBox.Show("Imaginea graficului s-a salvat");
        }
        private void pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            grafic.BringToFront();
            splitContainer1.Panel2.Refresh();
            splitContainer1.Panel2.Invalidate();

            Bitmap img = new Bitmap(splitContainer1.Panel2.Width, splitContainer1.Panel2.Height);
            splitContainer1.Panel2.DrawToBitmap(img, new Rectangle(0, 0, img.Width, img.Height));

            float scaleFactor = 0.8f; 
            int printWidth = (int)(img.Width * scaleFactor);
            int printHeight = (int)(img.Height * scaleFactor);

            e.Graphics.DrawImage(img, new Rectangle(50, 50, printWidth, printHeight));
        }
        private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(pd_PrintPage);
            PrintPreviewDialog pdlg = new PrintPreviewDialog
            {
                Document = pd
            };
            pdlg.ShowDialog();
        }

        private void creazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bd == null || bd.IsDisposed)
            {
                bd = new BazaDeDate();
            }
            if (!bd.Visible) bd.Show();
            bd.BringToFront();
            bd.btnDelete.Hide();
            bd.btnUpdate.Hide();
        }

        private void readToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bd == null || bd.IsDisposed)
            {
                bd = new BazaDeDate();
            }
            if (!bd.Visible) bd.Show();
            bd.BringToFront();
            bd.btnCreate.Hide();
            bd.btnDelete.Hide();
            bd.btnUpdate.Hide();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bd == null || bd.IsDisposed)
            {
                bd = new BazaDeDate();
            }
            if (!bd.Visible) bd.Show();
            bd.BringToFront();
            bd.btnCreate.Hide();
            bd.btnDelete.Hide();
            bd.tbID.ReadOnly = true;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bd == null || bd.IsDisposed)
            {
                bd = new BazaDeDate();
            }
            if (!bd.Visible) bd.Show();
            bd.BringToFront();
            bd.btnCreate.Hide();
            bd.btnUpdate.Hide();
        }
    }
}
