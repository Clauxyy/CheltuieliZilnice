
namespace CheltuieliZilnice
{
    partial class FormVizualizareCheltuieli
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.dgvCheltuieli = new System.Windows.Forms.DataGridView();
            this.bsCheltuieli = new System.Windows.Forms.BindingSource(this.components);
            this.cheltuieliZilniceDataSet = new CheltuieliZilnice.CheltuieliZilniceDataSet();
            this.lblDetalii = new System.Windows.Forms.Label();
            this.dgvDetalii = new System.Windows.Forms.DataGridView();
            this.bsDetalii = new System.Windows.Forms.BindingSource(this.components);
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnReincarca = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.cheltuieliTableAdapter = new CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters.CheltuieliTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheltuieli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsCheltuieli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalii)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDetalii)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Location = new System.Drawing.Point(12, 9);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(130, 16);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Cheltuieli inregistrate";
            // 
            // dgvCheltuieli
            // 
            this.dgvCheltuieli.AllowUserToAddRows = false;
            this.dgvCheltuieli.AutoGenerateColumns = true;
            this.dgvCheltuieli.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheltuieli.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheltuieli.DataSource = this.bsCheltuieli;
            this.dgvCheltuieli.Location = new System.Drawing.Point(42, 41);
            this.dgvCheltuieli.MultiSelect = false;
            this.dgvCheltuieli.Name = "dgvCheltuieli";
            this.dgvCheltuieli.ReadOnly = true;
            this.dgvCheltuieli.RowHeadersWidth = 51;
            this.dgvCheltuieli.RowTemplate.Height = 24;
            this.dgvCheltuieli.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheltuieli.Size = new System.Drawing.Size(352, 150);
            this.dgvCheltuieli.TabIndex = 1;
            // 
            // bsCheltuieli
            // 
            this.bsCheltuieli.DataMember = "Cheltuieli";
            this.bsCheltuieli.DataSource = this.cheltuieliZilniceDataSet;
            // 
            // cheltuieliZilniceDataSet
            // 
            this.cheltuieliZilniceDataSet.DataSetName = "CheltuieliZilniceDataSet";
            this.cheltuieliZilniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lblDetalii
            // 
            this.lblDetalii.AutoSize = true;
            this.lblDetalii.Location = new System.Drawing.Point(16, 209);
            this.lblDetalii.Name = "lblDetalii";
            this.lblDetalii.Size = new System.Drawing.Size(185, 16);
            this.lblDetalii.TabIndex = 2;
            this.lblDetalii.Text = "Produsele cheltuielii selectate";
            // 
            // dgvDetalii
            // 
            this.dgvDetalii.AllowUserToAddRows = false;
            this.dgvDetalii.AutoGenerateColumns = true;
            this.dgvDetalii.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalii.DataSource = this.bsDetalii;
            this.dgvDetalii.Location = new System.Drawing.Point(42, 228);
            this.dgvDetalii.MultiSelect = false;
            this.dgvDetalii.Name = "dgvDetalii";
            this.dgvDetalii.ReadOnly = true;
            this.dgvDetalii.RowHeadersWidth = 51;
            this.dgvDetalii.RowTemplate.Height = 24;
            this.dgvDetalii.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalii.Size = new System.Drawing.Size(352, 150);
            this.dgvDetalii.TabIndex = 3;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(326, 381);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(68, 16);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Total: 0 lei";
            // 
            // btnReincarca
            // 
            this.btnReincarca.Location = new System.Drawing.Point(222, 407);
            this.btnReincarca.Name = "btnReincarca";
            this.btnReincarca.Size = new System.Drawing.Size(93, 31);
            this.btnReincarca.TabIndex = 5;
            this.btnReincarca.Text = "Reincarca";
            this.btnReincarca.UseVisualStyleBackColor = true;
            this.btnReincarca.Click += new System.EventHandler(this.btnReincarca_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(131, 407);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(75, 31);
            this.btnInapoi.TabIndex = 6;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // cheltuieliTableAdapter
            // 
            this.cheltuieliTableAdapter.ClearBeforeFill = true;
            // 
            // FormVizualizareCheltuieli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnInapoi);
            this.Controls.Add(this.btnReincarca);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvDetalii);
            this.Controls.Add(this.lblDetalii);
            this.Controls.Add(this.dgvCheltuieli);
            this.Controls.Add(this.lblTitlu);
            this.Name = "FormVizualizareCheltuieli";
            this.Text = "Vizualizare cheltuieli";
            this.Load += new System.EventHandler(this.FormVizualizareCheltuieli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheltuieli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsCheltuieli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalii)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDetalii)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.DataGridView dgvCheltuieli;
        private System.Windows.Forms.Label lblDetalii;
        private System.Windows.Forms.DataGridView dgvDetalii;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnReincarca;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.BindingSource bsCheltuieli;
        private System.Windows.Forms.BindingSource bsDetalii;
        private CheltuieliZilniceDataSet cheltuieliZilniceDataSet;
        private CheltuieliZilniceDataSetTableAdapters.CheltuieliTableAdapter cheltuieliTableAdapter;
    }
}
