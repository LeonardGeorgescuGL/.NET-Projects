using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchimbValutar
{
    public partial class FormaAdaugaCursuri : Form
    {
        private DataGridView dgvCursuri;
        private int nrZile;
        private int nrMon;
        public float[,] cursuriSalvate;
        public float[,] cursRef;

        public FormaAdaugaCursuri(int nrMon,int nrZile,ref float[,] cursuri)
        {
            InitializeComponent();
            this.nrZile = nrZile;
            this.nrMon = nrMon;
            cursuriSalvate = new float[nrMon, nrZile];
            cursRef = cursuri;
            if (cursuri != null) 
            {
                for (int i = 0; i < nrMon; i++)
                {
                    for (int j = 0; j < nrZile; j++)
                    {
                        cursuriSalvate[i, j] = cursuri[i, j];
                    }
                }
            }

            dgvCursuri = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvCursuri.Columns.Add("Ziua", "Ziua");
            dgvCursuri.Columns.Add("CursValutar", "Curs Valutar");
            dgvCursuri.Columns.Add("Moneda","Moneda");

            for (int j = 0; j < nrMon; j++)
            {
                for (int i = 1; i <= nrZile; i++)
                {
                    dgvCursuri.Rows.Add($"Ziua {i}", "", $"Moneda {j+1}");
                }
            }

            Button btnSalveaza = new Button
            {
                Text = "Salvează Cursurile",
                Dock = DockStyle.Bottom
            };
            btnSalveaza.Click += BtnSalveaza_Click;

            this.Controls.Add(dgvCursuri);
            this.Controls.Add(btnSalveaza);
        }

        private void BtnSalveaza_Click(object sender, EventArgs e)
        {
            int j = 0;
            for (int k = 0; k < nrMon && j < nrZile*nrMon; k++)
            {
                for (int i = 0; i < nrZile; i++)
                {
                    if (float.TryParse(dgvCursuri.Rows[j++].Cells[1].Value?.ToString(), out float valoareCurs))
                    {
                        cursuriSalvate[k, i] = valoareCurs;
                    }
                    else
                    {
                        MessageBox.Show($"Cursul valutar introdus pentru Ziua {i + 1} nu este valid!");
                        return;
                    }
                }
            }
            this.DialogResult = DialogResult.OK;
            for (int i = 0; i < nrMon; i++)
            {
                for (int k = 0; k < nrZile; k++)
                {
                    cursRef[i, k] = cursuriSalvate[i, k]; 
                }
            }
            this.Close();
        }
    }
}
