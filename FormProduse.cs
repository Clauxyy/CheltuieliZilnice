
using CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters;
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CheltuieliZilnice
{
    public partial class FormProduse : Form
    {
        private string conexiune =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=CheltuieliZilnice.accdb";

        public FormProduse()
        {
            InitializeComponent();
        }

        private void FormProduse_Load(object sender, EventArgs e)
        {
            IncarcaDate();
        }

        private void IncarcaDate()
        {
            categorieTableAdapter.Fill(cheltuieliZilniceDataSet.Categorie);
            produseTableAdapter.Fill(cheltuieliZilniceDataSet.Produse);

            dgvProduse.AutoGenerateColumns = true;
            dgvProduse.DataSource = cheltuieliZilniceDataSet.Produse;

            cmbCategorie.DataSource = cheltuieliZilniceDataSet.Categorie;
            cmbCategorie.DisplayMember = "DenumireCategorie";
            cmbCategorie.ValueMember = "IdCategorie";

            if (dgvProduse.Columns.Contains("Splmagine"))
                dgvProduse.Columns["Splmagine"].Visible = false;

            if (dgvProduse.Columns.Contains("IdProdus"))
                dgvProduse.Columns["IdProdus"].Visible = false;
        }

        private bool VerificaProdus()
        {
            if (txtDenumire.Text.Trim() == "" ||
                txtUM.Text.Trim() == "" ||
                txtPret.Text.Trim() == "" ||
                cmbCategorie.SelectedValue == null)
            {
                MessageBox.Show("Completati toate campurile!");
                return false;
            }

            decimal pret;

            if (!decimal.TryParse(txtPret.Text, out pret) || pret <= 0)
            {
                MessageBox.Show("Introduceti un pret numeric pozitiv!");
                return false;
            }

            return true;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!VerificaProdus())
                return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(conexiune))
                {
                    string sql = "INSERT INTO Produse " +
                        "(DenumireProdus, UM, Pret, Splmagine, IdCategorie) " +
                        "VALUES (?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtDenumire.Text.Trim());
                        cmd.Parameters.AddWithValue("@p2", txtUM.Text.Trim());
                        cmd.Parameters.AddWithValue("@p3", Convert.ToDecimal(txtPret.Text));
                        cmd.Parameters.AddWithValue("@p4", txtImagine.Text);
                        cmd.Parameters.AddWithValue("@p5", Convert.ToInt32(cmbCategorie.SelectedValue));

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                IncarcaDate();
                GolesteCampuri();

                MessageBox.Show("Produs adaugat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la adaugare: " + ex.Message);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvProduse.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un produs!");
                return;
            }

            if (!VerificaProdus())
                return;

            int idProdus = Convert.ToInt32(
                dgvProduse.SelectedRows[0].Cells["IdProdus"].Value);

            try
            {
                using (OleDbConnection conn = new OleDbConnection(conexiune))
                {
                    string sql = "UPDATE Produse SET DenumireProdus=?, UM=?, " +
                        "Pret=?, Splmagine=?, IdCategorie=? WHERE IdProdus=?";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtDenumire.Text.Trim());
                        cmd.Parameters.AddWithValue("@p2", txtUM.Text.Trim());
                        cmd.Parameters.AddWithValue("@p3", Convert.ToDecimal(txtPret.Text));
                        cmd.Parameters.AddWithValue("@p4", txtImagine.Text);
                        cmd.Parameters.AddWithValue("@p5", Convert.ToInt32(cmbCategorie.SelectedValue));
                        cmd.Parameters.AddWithValue("@p6", idProdus);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                IncarcaDate();
                GolesteCampuri();

                MessageBox.Show("Produs modificat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la modificare: " + ex.Message);
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvProduse.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un produs!");
                return;
            }

            int idProdus = Convert.ToInt32(
                dgvProduse.SelectedRows[0].Cells["IdProdus"].Value);

            DialogResult raspuns = MessageBox.Show(
                "Sigur doriti sa stergeti produsul?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(conexiune))
                {
                    string sql = "DELETE FROM Produse WHERE IdProdus=?";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", idProdus);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                IncarcaDate();
                GolesteCampuri();

                MessageBox.Show("Produs sters cu succes!");
            }
            catch (OleDbException)
            {
                MessageBox.Show(
                    "Produsul nu poate fi sters deoarece exista in cheltuieli!");
            }
        }

        private void btnImagine_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Imagini|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtImagine.Text = dialog.FileName;
                    picImagine.ImageLocation = dialog.FileName;
                }
            }
        }

        private void dgvProduse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rand = dgvProduse.Rows[e.RowIndex];

            txtDenumire.Text = Convert.ToString(rand.Cells["DenumireProdus"].Value);
            txtUM.Text = Convert.ToString(rand.Cells["UM"].Value);
            txtPret.Text = Convert.ToString(rand.Cells["Pret"].Value);
            txtImagine.Text = Convert.ToString(rand.Cells["Splmagine"].Value);

            cmbCategorie.SelectedValue = rand.Cells["IdCategorie"].Value;

            picImagine.ImageLocation = txtImagine.Text;
        }

        private void btnGoleste_Click(object sender, EventArgs e)
        {
            GolesteCampuri();
        }

        private void GolesteCampuri()
        {
            txtDenumire.Clear();
            txtUM.Clear();
            txtPret.Clear();
            txtImagine.Clear();

            picImagine.Image = null;
            dgvProduse.ClearSelection();
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
