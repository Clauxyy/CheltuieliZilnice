
using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CheltuieliZilnice
{
    public partial class FormStart : Form
    {
        private string conexiune =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=CheltuieliZilnice.accdb";

        public FormStart()
        {
            InitializeComponent();
        }

        private void FormStart_Load(object sender, EventArgs e)
        {
            AfiseazaAutentificare();
        }

        private void AfiseazaAutentificare()
        {
            lblTitlu.Visible = false;
            lblAutor.Visible = false;

            lblNume.Visible = true;
            txtNume.Visible = true;
            lblParola.Visible = true;
            txtParola.Visible = true;
            btnAutentificare.Visible = true;

            btnCategorii.Visible = false;
            btnProduse.Visible = false;
            btnCheltuieli.Visible = false;
            btnVizualizare.Visible = false;
            btnDeconectare.Visible = false;

            txtNume.Clear();
            txtParola.Clear();
        }

        private void AfiseazaMeniu()
        {
            lblTitlu.Visible = true;
            lblAutor.Visible = true;

            lblNume.Visible = false;
            txtNume.Visible = false;
            lblParola.Visible = false;
            txtParola.Visible = false;
            btnAutentificare.Visible = false;

            btnCategorii.Visible = true;
            btnProduse.Visible = true;
            btnCheltuieli.Visible = true;
            btnVizualizare.Visible = true;
            btnDeconectare.Visible = true;
        }

        private void btnAutentificare_Click(object sender, EventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string parola = txtParola.Text;

            if (nume == "" || parola == "")
            {
                MessageBox.Show("Introduceti numele si parola!");
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(conexiune))
                {
                    string sql = "SELECT * FROM Utilizatori WHERE Nume = ? AND Parola = ?";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nume", nume);
                        cmd.Parameters.AddWithValue("@Parola", parola);

                        conn.Open();

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show("Autentificare reusita!");
                                AfiseazaMeniu();
                            }
                            else
                            {
                                MessageBox.Show("Nume sau parola incorecta!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la autentificare: " + ex.Message);
            }
        }

        private void btnDeconectare_Click(object sender, EventArgs e)
        {
            AfiseazaAutentificare();
        }

        private void btnCategorii_Click(object sender, EventArgs e)
        {
            using (FormCategorii formular = new FormCategorii())
            {
                formular.ShowDialog();
            }
        }

        private void btnProduse_Click(object sender, EventArgs e)
        {
            using (FormProduse formular = new FormProduse())
            {
                formular.ShowDialog();
            }
        }

        private void btnCheltuieli_Click(object sender, EventArgs e)
        {
            using (FormCheltuieli formular = new FormCheltuieli())
            {
                formular.ShowDialog();
            }
        }

        private void btnVizualizare_Click(object sender, EventArgs e)
        {
            using (FormVizualizareCheltuieli formular =
                new FormVizualizareCheltuieli())
            {
                formular.ShowDialog();
            }
        }
    }
}
