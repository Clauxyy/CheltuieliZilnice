
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CheltuieliZilnice
{
    public partial class FormVizualizareCheltuieli : Form
    {
        private string conexiune =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
            Application.StartupPath + @"\CheltuieliZilnice.accdb";

        public FormVizualizareCheltuieli()
        {
            InitializeComponent();

            dgvCheltuieli.SelectionChanged += dgvCheltuieli_SelectionChanged;
            btnReincarca.Click += btnReincarca_Click;
            btnInapoi.Click += btnInapoi_Click;
        }

        private void FormVizualizareCheltuieli_Load(object sender, EventArgs e)
        {
            IncarcaCheltuieli();
        }

        // Incarca toate cheltuielile
        private void IncarcaCheltuieli()
        {
            cheltuieliTableAdapter.Fill(
                cheltuieliZilniceDataSet.Cheltuieli);

            dgvCheltuieli.DataSource = bsCheltuieli;

            if (dgvCheltuieli.Columns.Contains("IdCheltuiala"))
                dgvCheltuieli.Columns["IdCheltuiala"].HeaderText = "ID";

            if (dgvCheltuieli.Columns.Contains("Data"))
            {
                dgvCheltuieli.Columns["Data"].HeaderText = "Data";
                dgvCheltuieli.Columns["Data"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            if (dgvCheltuieli.Rows.Count > 0)
            {
                dgvCheltuieli.Rows[0].Selected = true;
                IncarcaDetalii();
            }
            else
            {
                bsDetalii.DataSource = null;
                lblTotal.Text = "Total: 0 lei";
            }
        }

        // La selectarea unei cheltuieli, incarca produsele acesteia
        private void dgvCheltuieli_SelectionChanged(object sender, EventArgs e)
        {
            IncarcaDetalii();
        }

        private void IncarcaDetalii()
        {
            if (dgvCheltuieli.CurrentRow == null ||
                dgvCheltuieli.CurrentRow.Cells["IdCheltuiala"].Value == null)
            {
                bsDetalii.DataSource = null;
                lblTotal.Text = "Total: 0 lei";
                return;
            }

            int idCheltuiala = Convert.ToInt32(
                dgvCheltuieli.CurrentRow.Cells["IdCheltuiala"].Value);

            string sql =
                "SELECT Produse.DenumireProdus, Produse.UM, " +
                "CheltuieliContinut.Pret, CheltuieliContinut.Cantitate, " +
                "(CheltuieliContinut.Pret * CheltuieliContinut.Cantitate) AS Total " +
                "FROM Produse INNER JOIN CheltuieliContinut " +
                "ON Produse.IdProdus = CheltuieliContinut.IdProdus " +
                "WHERE CheltuieliContinut.IdCheltuiala = ? " +
                "ORDER BY CheltuieliContinut.NrCrt";

            DataTable tabelDetalii = new DataTable();

            using (OleDbConnection con = new OleDbConnection(conexiune))
            {
                using (OleDbDataAdapter adapter = new OleDbDataAdapter(sql, con))
                {
                    adapter.SelectCommand.Parameters.Add(
                        "?", OleDbType.Integer).Value = idCheltuiala;

                    adapter.Fill(tabelDetalii);
                }
            }

            bsDetalii.DataSource = tabelDetalii;
            dgvDetalii.DataSource = bsDetalii;

            // Denumirile coloanelor
            dgvDetalii.Columns["DenumireProdus"].HeaderText = "Produs";
            dgvDetalii.Columns["UM"].HeaderText = "UM";
            dgvDetalii.Columns["Pret"].HeaderText = "Pret (lei)";
            dgvDetalii.Columns["Cantitate"].HeaderText = "Cantitate";
            dgvDetalii.Columns["Total"].HeaderText = "Total (lei)";

            dgvDetalii.Columns["Pret"].DefaultCellStyle.Format = "N2";
            dgvDetalii.Columns["Cantitate"].DefaultCellStyle.Format = "N2";
            dgvDetalii.Columns["Total"].DefaultCellStyle.Format = "N2";

            // Calcularea totalului cheltuielii
            decimal total = 0;

            foreach (DataRow rand in tabelDetalii.Rows)
            {
                total += Convert.ToDecimal(rand["Total"]);
            }

            lblTotal.Text = "Total: " + total.ToString("N2") + " lei";
        }

        // Reincarca lista cheltuielilor
        private void btnReincarca_Click(object sender, EventArgs e)
        {
            IncarcaCheltuieli();
        }

        // Revine la meniul principal
        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
