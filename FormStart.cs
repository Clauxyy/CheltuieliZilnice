
using CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters;
using System;
using System.Windows.Forms;

namespace CheltuieliZilnice
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
        }

        private void FormStart_Load(object sender, EventArgs e)
        {
            CheltuieliZilniceDataSet dataset =
                new CheltuieliZilniceDataSet();

            CategorieTableAdapter adapter =
                new CategorieTableAdapter();

            adapter.Fill(dataset.Categorie);

            dataGridViewCategorii.DataSource =
                dataset.Categorie;
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
