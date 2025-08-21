using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchimbValutar
{
    public partial class BazaDeDate : Form
    {
        SqlConnection connection = new SqlConnection("Data Source = (localdb)\\ProjectModels; Initial Catalog = BD_TRANZACTII;" +
                "Integrated Security = True; Connect Timeout = 30;Encrypt = False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;" +
                "MultiSubnetFailover=False");
        SqlDataAdapter adapter= new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        List<RegistruTranzactii> repo = new List<RegistruTranzactii>();
        RegistruTranzactii reg;
        public BazaDeDate()
        {
            InitializeComponent();
            toolTip1.AutoPopDelay = 3000;
            toolTip1.InitialDelay = 500;
            toolTip1.ReshowDelay = 200;
            toolTip1.SetToolTip(btnUpdate, "Selectati o tranzactie din tabel pe care sa o actualizati!");
            toolTip1.SetToolTip(btnDelete, "Selectati o tranzactie din tabel pe care sa o stergeti!");
        }

        private void BazaDeDate_Load(object sender, EventArgs e)
        {
            incarcaDate();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            connection.Open();
            cmd = new SqlCommand("INSERT INTO Tranzactii(IdTranzactie,[Nume Registru],[Numar monede],[Valoare Conversie]," +
                    "[Data Tranzactie],[Moneda Ceruta])" +
                    "VALUES(@IdTranzactie,@NumeRegistru,@Numarmonede,@ValoareConversie,@DataTranzactie,@MonedaCeruta)", connection);
            cmd.Parameters.AddWithValue("@IdTranzactie", Convert.ToInt32(tbID.Text));
            cmd.Parameters.AddWithValue("@NumeRegistru", tbNume.Text);
            cmd.Parameters.AddWithValue("@Numarmonede", decimal.Parse(tbNrMon.Text));
            cmd.Parameters.AddWithValue("@ValoareConversie", float.Parse(tbVal.Text));
            cmd.Parameters.AddWithValue("@DataTranzactie",DateTime.Parse(tbData.Text));
            cmd.Parameters.AddWithValue("@MonedaCeruta",tbMoneda.Text);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show($"Tranzactia {tbID.Text} a fost introdusa in DB!");
            this.Close();
        }

        private void incarcaDate()
        {
            connection.Open();
            adapter = new SqlDataAdapter("SELECT * FROM Tranzactii", connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.ReadOnly = true;
            connection.Close();
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                tbID.Text = row.Cells["IdTranzactie"].Value.ToString();
                tbNume.Text = row.Cells["Nume Registru"].Value.ToString();
                tbNrMon.Text = row.Cells["Numar monede"].Value.ToString();
                tbVal.Text = row.Cells["Valoare Conversie"].Value.ToString();
                tbData.Text = row.Cells["Data Tranzactie"].Value.ToString();
                tbMoneda.Text = row.Cells["Moneda Ceruta"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            connection.Open();
            cmd = new SqlCommand("UPDATE Tranzactii SET [Nume Registru] = @NumeRegistru,[Numar monede] = @Numarmonede," +
                                 "[Valoare Conversie] = @ValoareConversie,[Data Tranzactie] = @DataTranzactie, [Moneda Ceruta] = @MonedaCeruta " +
                            "WHERE IdTranzactie = @IdTranzactie", connection);
            cmd.Parameters.AddWithValue("@IdTranzactie", Convert.ToInt32(tbID.Text));
            cmd.Parameters.AddWithValue("@NumeRegistru", tbNume.Text);
            cmd.Parameters.AddWithValue("@Numarmonede", decimal.Parse(tbNrMon.Text));
            cmd.Parameters.AddWithValue("@ValoareConversie", float.Parse(tbVal.Text));
            cmd.Parameters.AddWithValue("@DataTranzactie", DateTime.Parse(tbData.Text));
            cmd.Parameters.AddWithValue("@MonedaCeruta", tbMoneda.Text);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show($"Tranzactia {tbID.Text} a fost actualizata!");
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Sunteti sigur ca vreti sa stergeti tranzactia {tbID}",
                "Sterge tranzactia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                connection.Open();
                reg = new RegistruTranzactii();
                reg.Name=tbNume.Text;
                reg.moneda_Conversie = tbMoneda.Text;
                reg.suma_convertita = double.Parse(tbVal.Text);
                reg.dataInceput = DateTime.Parse(tbData.Text);
                reg.nrMonede = Convert.ToInt32(tbNrMon.Text);
                repo.Add(reg);
                cmd = new SqlCommand("DELETE FROM Tranzactii WHERE IdTranzactie = @IdTranzactie");
                cmd.Connection = connection;
                cmd.Parameters.AddWithValue("@IdTranzactie",tbID);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Tranzactia a fost stearsa si salvata in repository!");
                connection.Close();
            }
        }
    }
}
