namespace CheltuieliZilnice
{
    partial class FormCheltuieli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.cmbProdus = new System.Windows.Forms.ComboBox();
            this.bsProduse = new System.Windows.Forms.BindingSource(this.components);
            this.cheltuieliZilniceDataSet = new CheltuieliZilnice.CheltuieliZilniceDataSet();
            this.txtCantitate = new System.Windows.Forms.TextBox();
            this.btnAdaugaProdus = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.btnGoleste = new System.Windows.Forms.Button();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnStergeProdus = new System.Windows.Forms.Button();
            this.dgvProduseCheltuiala = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.produseTableAdapter = new CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters.ProduseTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.bsProduse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduseCheltuiala)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpData
            // 
            this.dtpData.Location = new System.Drawing.Point(5, 42);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(200, 22);
            this.dtpData.TabIndex = 0;
            // 
            // cmbProdus
            // 
            this.cmbProdus.DataSource = this.bsProduse;
            this.cmbProdus.FormattingEnabled = true;
            this.cmbProdus.Location = new System.Drawing.Point(211, 40);
            this.cmbProdus.Name = "cmbProdus";
            this.cmbProdus.Size = new System.Drawing.Size(121, 24);
            this.cmbProdus.TabIndex = 1;
            // 
            // bsProduse
            // 
            this.bsProduse.DataMember = "Produse";
            this.bsProduse.DataSource = this.cheltuieliZilniceDataSet;
            // 
            // cheltuieliZilniceDataSet
            // 
            this.cheltuieliZilniceDataSet.DataSetName = "CheltuieliZilniceDataSet";
            this.cheltuieliZilniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txtCantitate
            // 
            this.txtCantitate.Location = new System.Drawing.Point(338, 42);
            this.txtCantitate.Name = "txtCantitate";
            this.txtCantitate.Size = new System.Drawing.Size(116, 22);
            this.txtCantitate.TabIndex = 2;
            // 
            // btnAdaugaProdus
            // 
            this.btnAdaugaProdus.Location = new System.Drawing.Point(12, 109);
            this.btnAdaugaProdus.Name = "btnAdaugaProdus";
            this.btnAdaugaProdus.Size = new System.Drawing.Size(112, 28);
            this.btnAdaugaProdus.TabIndex = 3;
            this.btnAdaugaProdus.Text = "Adauga Produs";
            this.btnAdaugaProdus.UseVisualStyleBackColor = true;
            this.btnAdaugaProdus.Click += new System.EventHandler(this.btnAdaugaProdus_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(373, 109);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(75, 28);
            this.btnInapoi.TabIndex = 4;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // btnGoleste
            // 
            this.btnGoleste.Location = new System.Drawing.Point(292, 109);
            this.btnGoleste.Name = "btnGoleste";
            this.btnGoleste.Size = new System.Drawing.Size(75, 28);
            this.btnGoleste.TabIndex = 5;
            this.btnGoleste.Text = "Goleste";
            this.btnGoleste.UseVisualStyleBackColor = true;
            this.btnGoleste.Click += new System.EventHandler(this.btnGoleste_Click);
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(211, 109);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(75, 28);
            this.btnSalveaza.TabIndex = 6;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnStergeProdus
            // 
            this.btnStergeProdus.Location = new System.Drawing.Point(130, 109);
            this.btnStergeProdus.Name = "btnStergeProdus";
            this.btnStergeProdus.Size = new System.Drawing.Size(75, 28);
            this.btnStergeProdus.TabIndex = 7;
            this.btnStergeProdus.Text = "Sterge";
            this.btnStergeProdus.UseVisualStyleBackColor = true;
            this.btnStergeProdus.Click += new System.EventHandler(this.btnStergeProdus_Click);
            // 
            // dgvProduseCheltuiala
            // 
            this.dgvProduseCheltuiala.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProduseCheltuiala.Location = new System.Drawing.Point(59, 209);
            this.dgvProduseCheltuiala.Name = "dgvProduseCheltuiala";
            this.dgvProduseCheltuiala.RowHeadersWidth = 51;
            this.dgvProduseCheltuiala.RowTemplate.Height = 24;
            this.dgvProduseCheltuiala.Size = new System.Drawing.Size(346, 196);
            this.dgvProduseCheltuiala.TabIndex = 8;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(337, 192);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(68, 16);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "Total: 0 lei";
            // 
            // produseTableAdapter
            // 
            this.produseTableAdapter.ClearBeforeFill = true;
            // 
            // FormCheltuieli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvProduseCheltuiala);
            this.Controls.Add(this.btnStergeProdus);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.btnGoleste);
            this.Controls.Add(this.btnInapoi);
            this.Controls.Add(this.btnAdaugaProdus);
            this.Controls.Add(this.txtCantitate);
            this.Controls.Add(this.cmbProdus);
            this.Controls.Add(this.dtpData);
            this.Name = "FormCheltuieli";
            this.Text = "FormCheltuieli";
            this.Load += new System.EventHandler(this.FormCheltuieli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bsProduse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduseCheltuiala)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.ComboBox cmbProdus;
        private System.Windows.Forms.TextBox txtCantitate;
        private System.Windows.Forms.Button btnAdaugaProdus;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.Button btnGoleste;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnStergeProdus;
        private System.Windows.Forms.DataGridView dgvProduseCheltuiala;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.BindingSource bsProduse;
        private CheltuieliZilniceDataSet cheltuieliZilniceDataSet;
        private CheltuieliZilniceDataSetTableAdapters.ProduseTableAdapter produseTableAdapter;
    }
}