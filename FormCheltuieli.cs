
using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Windows.Forms;

namespace CheltuieliZilnice
{
    public partial class FormCheltuieli : Form
    {
        private string conexiune =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
            Application.StartupPath + @"\CheltuieliZilnice.accdb";

        private DataTable tabelProduse = new DataTable();

        public FormCheltuieli()
        {
            InitializeComponent();
            InitializeazaTabel();
        }

        private void InitializeazaTabel()
        {
            tabelProduse.Columns.Add("IdProdus", typeof(int));
            tabelProduse.Columns.Add("DenumireProdus", typeof(string));
            tabelProduse.Columns.Add("Pret", typeof(decimal));
            tabelProduse.Columns.Add("Cantitate", typeof(decimal));
            tabelProduse.Columns.Add("Total", typeof(decimal));

            dgvProduseCheltuiala.DataSource = tabelProduse;

            dgvProduseCheltuiala.Columns["IdProdus"].Visible = false;
            dgvProduseCheltuiala.Columns["DenumireProdus"].HeaderText = "Produs";
            dgvProduseCheltuiala.Columns["Pret"].HeaderText = "Pret unitar";
            dgvProduseCheltuiala.Columns["Cantitate"].HeaderText = "Cantitate";
            dgvProduseCheltuiala.Columns["Total"].HeaderText = "Total";

            dgvProduseCheltuiala.Columns["Pret"].DefaultCellStyle.Format = "0.00";
            dgvProduseCheltuiala.Columns["Cantitate"].DefaultCellStyle.Format = "0.00";
            dgvProduseCheltuiala.Columns["Total"].DefaultCellStyle.Format = "0.00";

            dgvProduseCheltuiala.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProduseCheltuiala.MultiSelect = false;
            dgvProduseCheltuiala.ReadOnly = true;
            dgvProduseCheltuiala.AllowUserToAddRows = false;

            CalculeazaTotal();
        }

        private void FormCheltuieli_Load(object sender, EventArgs e)
        {
            produseTableAdapter.Fill(cheltuieliZilniceDataSet.Produse);

            bsProduse.DataSource = cheltuieliZilniceDataSet;
            bsProduse.DataMember = "Produse";

            cmbProdus.DataSource = bsProduse;
            cmbProdus.DisplayMember = "DenumireProdus";
            cmbProdus.ValueMember = "IdProdus";
        }

        private void btnAdaugaProdus_Click(object sender, EventArgs e)
        {
            if (cmbProdus.SelectedItem == null)
            {
                MessageBox.Show("Nu exista produse disponibile!");
                return;
            }

            decimal cantitate;
            string textCantitate = txtCantitate.Text.Trim();

            bool cantitateValida =
                decimal.TryParse(textCantitate,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out cantitate);

            if (!cantitateValida)
            {
                cantitateValida =
                    decimal.TryParse(textCantitate,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out cantitate);
            }

            if (!cantitateValida || cantitate <= 0)
            {
                MessageBox.Show("Introduceti o cantitate valida!");
                return;
            }

            DataRowView produsSelectat =
                (DataRowView)cmbProdus.SelectedItem;

            int idProdus =
                Convert.ToInt32(produsSelectat["IdProdus"]);

            string denumire =
                produsSelectat["DenumireProdus"].ToString();

            decimal pret =
                Convert.ToDecimal(produsSelectat["Pret"]);

            decimal total = pret * cantitate;

            tabelProduse.Rows.Add(
                idProdus,
                denumire,
                pret,
                cantitate,
                total
            );

            txtCantitate.Clear();

            CalculeazaTotal();
        }

        private void btnStergeProdus_Click(object sender, EventArgs e)
        {
            if (dgvProduseCheltuiala.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un produs din lista!");
                return;
            }

            int index =
                dgvProduseCheltuiala.SelectedRows[0].Index;

            tabelProduse.Rows.RemoveAt(index);

            CalculeazaTotal();
        }

        private void CalculeazaTotal()
        {
            decimal total = 0;

            foreach (DataRow rand in tabelProduse.Rows)
            {
                total += Convert.ToDecimal(rand["Total"]);
            }

            lblTotal.Text = "Total: " + total.ToString("0.00") + " lei";
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (tabelProduse.Rows.Count == 0)
            {
                MessageBox.Show("Adaugati cel putin un produs!");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Doriti sa salvati aceasta cheltuiala?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rezultat != DialogResult.Yes)
                return;

            using (OleDbConnection con =
                new OleDbConnection(conexiune))
            {
                OleDbTransaction tranzactie = null;

                try
                {
                    con.Open();

                    tranzactie = con.BeginTransaction();

                    string sqlCheltuiala =
                        "INSERT INTO Cheltuieli ([Data]) VALUES (?)";

                    using (OleDbCommand comanda =
                        new OleDbCommand(sqlCheltuiala, con, tranzactie))
                    {
                        comanda.Parameters.Add(
                            "?", OleDbType.Date).Value = dtpData.Value.Date;

                        comanda.ExecuteNonQuery();
                    }

                    int idCheltuiala;

                    using (OleDbCommand comanda =
                        new OleDbCommand("SELECT @@IDENTITY", con, tranzactie))
                    {
                        idCheltuiala =
                            Convert.ToInt32(comanda.ExecuteScalar());
                    }

                    string sqlContinut =
                        "INSERT INTO CheltuieliContinut " +
                        "(IdCheltuiala, NrCrt, IdProdus, Pret, Cantitate) " +
                        "VALUES (?, ?, ?, ?, ?)";

                    for (int i = 0; i < tabelProduse.Rows.Count; i++)
                    {
                        DataRow rand = tabelProduse.Rows[i];

                        using (OleDbCommand comanda =
                            new OleDbCommand(sqlContinut, con, tranzactie))
                        {
                            comanda.Parameters.Add(
                                "?", OleDbType.Integer).Value = idCheltuiala;

                            comanda.Parameters.Add(
                                "?", OleDbType.Integer).Value = i + 1;

                            comanda.Parameters.Add(
                                "?", OleDbType.Integer).Value =
                                Convert.ToInt32(rand["IdProdus"]);

                            comanda.Parameters.Add(
                                "?", OleDbType.Currency).Value =
                                Convert.ToDecimal(rand["Pret"]);

                            comanda.Parameters.Add(
                                "?", OleDbType.Double).Value =
                                Convert.ToDouble(rand["Cantitate"]);

                            comanda.ExecuteNonQuery();
                        }
                    }

                    tranzactie.Commit();

                    tabelProduse.Clear();
                    txtCantitate.Clear();

                    CalculeazaTotal();

                    MessageBox.Show("Cheltuiala a fost salvata cu succes!");
                }
                catch (Exception ex)
                {
                    if (tranzactie != null)
                    {
                        try
                        {
                            tranzactie.Rollback();
                        }
                        catch
                        {
                        }
                    }

                    MessageBox.Show(
                        "Eroare la salvare: " + ex.Message);
                }
            }
        }

        private void btnGoleste_Click(object sender, EventArgs e)
        {
            tabelProduse.Clear();
            txtCantitate.Clear();
            dtpData.Value = DateTime.Today;

            CalculeazaTotal();
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
