using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CheltuieliZilnice
{
    public partial class FormCategorii : Form
    {
        public FormCategorii()
        {
            InitializeComponent();
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            string denumire = txtDenumireCategorie.Text.Trim();

            if (!VerificaDenumire(denumire))
                return;

            foreach (DataRow rand in cheltuieliZilniceDataSet.Categorie.Rows)
            {
                if (string.Equals(rand["DenumireCategorie"].ToString(),
                    denumire, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Aceasta categorie exista deja!");
                    return;
                }
            }

            categorieTableAdapter.Insert(denumire);
            categorieTableAdapter.Fill(cheltuieliZilniceDataSet.Categorie);

            txtDenumireCategorie.Clear();

            MessageBox.Show("Categoria a fost adaugata cu succes!");
        }


        private void FormCategorii_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cheltuieliZilniceDataSet.Categorie' table.
            this.categorieTableAdapter.Fill(this.cheltuieliZilniceDataSet.Categorie);
            
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvCategorii.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati o categorie!");
                return;
            }

            string denumire = txtDenumireCategorie.Text.Trim();

            if (!VerificaDenumire(denumire))
                return;

            DataRowView randSelectat = (DataRowView)bsCategorii.Current;
            int idCategorie = Convert.ToInt32(randSelectat["IdCategorie"]);

            foreach (DataRow rand in cheltuieliZilniceDataSet.Categorie.Rows)
            {
                if (Convert.ToInt32(rand["IdCategorie"]) != idCategorie &&
                    string.Equals(rand["DenumireCategorie"].ToString(),
                    denumire, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Exista deja o categorie cu aceasta denumire!");
                    return;
                }
            }

            categorieTableAdapter.Update(denumire, idCategorie);
            categorieTableAdapter.Fill(cheltuieliZilniceDataSet.Categorie);

            txtDenumireCategorie.Clear();

            MessageBox.Show("Categoria a fost modificata cu succes!");
        }

        private void dgvCategorii_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtDenumireCategorie.Text =
                    dgvCategorii.Rows[e.RowIndex].Cells["DenumireCategorie"].Value.ToString();
            }
        }
        private bool VerificaDenumire(string denumire)
        {
            if (denumire == "")
            {
                MessageBox.Show("Denumirea categoriei nu poate fi goala!");
                return false;
            }

            if (denumire.Length < 2)
            {
                MessageBox.Show("Denumirea trebuie sa aiba cel putin 2 caractere!");
                return false;
            }

            foreach (char caracter in denumire)
            {
                if (!char.IsLetterOrDigit(caracter) && caracter != ' ')
                {
                    MessageBox.Show("Denumirea poate contine doar litere, cifre si spatii!");
                    return false;
                }
            }

            if (denumire.Contains("  "))
            {
                MessageBox.Show("Denumirea nu poate contine spatii consecutive!");
                return false;
            }

            return true;
        }


        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvCategorii.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati o categorie!");
                return;
            }

            DataRowView randSelectat = (DataRowView)bsCategorii.Current;
            int idCategorie = Convert.ToInt32(randSelectat["IdCategorie"]);

            DialogResult raspuns = MessageBox.Show(
                "Sigur doriti sa stergeti aceasta categorie?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns != DialogResult.Yes)
                return;

            try
            {
                categorieTableAdapter.Delete(idCategorie);
                categorieTableAdapter.Fill(cheltuieliZilniceDataSet.Categorie);

                txtDenumireCategorie.Clear();

                MessageBox.Show("Categoria a fost stearsa cu succes!");
            }
            catch (OleDbException)
            {
                MessageBox.Show(
                    "Categoria nu poate fi stearsa deoarece are produse asociate!",
                    "Integritate referentiala",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }


        private void btnGoleste_Click(object sender, EventArgs e)
        {
            txtDenumireCategorie.Clear();
            dgvCategorii.ClearSelection();
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
