namespace CheltuieliZilnice
{
    partial class FormProduse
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
            this.lblDenumire = new System.Windows.Forms.Label();
            this.lblUM = new System.Windows.Forms.Label();
            this.txtUM = new System.Windows.Forms.TextBox();
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.lblPret = new System.Windows.Forms.Label();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cmbCategorie = new System.Windows.Forms.ComboBox();
            this.lblImagine = new System.Windows.Forms.Label();
            this.txtImagine = new System.Windows.Forms.TextBox();
            this.sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            this.btnImagine = new System.Windows.Forms.Button();
            this.btnGoleste = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.picImagine = new System.Windows.Forms.PictureBox();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.dgvProduse = new System.Windows.Forms.DataGridView();
            this.bsProduse = new System.Windows.Forms.BindingSource(this.components);
            this.cheltuieliZilniceDataSet = new CheltuieliZilnice.CheltuieliZilniceDataSet();
            this.produseTableAdapter = new CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters.ProduseTableAdapter();
            this.categorieTableAdapter = new CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters.CategorieTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.picImagine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsProduse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDenumire
            // 
            this.lblDenumire.AutoSize = true;
            this.lblDenumire.Location = new System.Drawing.Point(26, 26);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.Size = new System.Drawing.Size(111, 16);
            this.lblDenumire.TabIndex = 0;
            this.lblDenumire.Text = "Denumire Produs";
            // 
            // lblUM
            // 
            this.lblUM.AutoSize = true;
            this.lblUM.Location = new System.Drawing.Point(21, 57);
            this.lblUM.Name = "lblUM";
            this.lblUM.Size = new System.Drawing.Size(116, 16);
            this.lblUM.TabIndex = 1;
            this.lblUM.Text = "Unitate de masura";
            // 
            // txtUM
            // 
            this.txtUM.Location = new System.Drawing.Point(143, 51);
            this.txtUM.Name = "txtUM";
            this.txtUM.Size = new System.Drawing.Size(100, 22);
            this.txtUM.TabIndex = 2;
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(143, 23);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(100, 22);
            this.txtDenumire.TabIndex = 3;
            // 
            // txtPret
            // 
            this.txtPret.Location = new System.Drawing.Point(143, 79);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(100, 22);
            this.txtPret.TabIndex = 4;
            // 
            // lblPret
            // 
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(59, 85);
            this.lblPret.Name = "lblPret";
            this.lblPret.Size = new System.Drawing.Size(31, 16);
            this.lblPret.TabIndex = 5;
            this.lblPret.Text = "Pret";
            // 
            // lblCategorie
            // 
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Location = new System.Drawing.Point(49, 116);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(66, 16);
            this.lblCategorie.TabIndex = 6;
            this.lblCategorie.Text = "Categorie";
            // 
            // cmbCategorie
            // 
            this.cmbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategorie.FormattingEnabled = true;
            this.cmbCategorie.Location = new System.Drawing.Point(143, 108);
            this.cmbCategorie.Name = "cmbCategorie";
            this.cmbCategorie.Size = new System.Drawing.Size(121, 24);
            this.cmbCategorie.TabIndex = 7;
            // 
            // lblImagine
            // 
            this.lblImagine.AutoSize = true;
            this.lblImagine.Location = new System.Drawing.Point(49, 144);
            this.lblImagine.Name = "lblImagine";
            this.lblImagine.Size = new System.Drawing.Size(55, 16);
            this.lblImagine.TabIndex = 8;
            this.lblImagine.Text = "Imagine";
            // 
            // txtImagine
            // 
            this.txtImagine.Location = new System.Drawing.Point(143, 141);
            this.txtImagine.Name = "txtImagine";
            this.txtImagine.Size = new System.Drawing.Size(100, 22);
            this.txtImagine.TabIndex = 9;
            // 
            // btnImagine
            // 
            this.btnImagine.Location = new System.Drawing.Point(300, 139);
            this.btnImagine.Name = "btnImagine";
            this.btnImagine.Size = new System.Drawing.Size(112, 27);
            this.btnImagine.TabIndex = 10;
            this.btnImagine.Text = "Alege Imagine";
            this.btnImagine.UseVisualStyleBackColor = true;
            this.btnImagine.Click += new System.EventHandler(this.btnImagine_Click);
            // 
            // btnGoleste
            // 
            this.btnGoleste.Location = new System.Drawing.Point(274, 372);
            this.btnGoleste.Name = "btnGoleste";
            this.btnGoleste.Size = new System.Drawing.Size(75, 28);
            this.btnGoleste.TabIndex = 11;
            this.btnGoleste.Text = "Goleste";
            this.btnGoleste.UseVisualStyleBackColor = true;
            this.btnGoleste.Click += new System.EventHandler(this.btnGoleste_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(189, 372);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(75, 28);
            this.btnSterge.TabIndex = 12;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(108, 372);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(75, 28);
            this.btnModifica.TabIndex = 13;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(27, 372);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(75, 28);
            this.btnAdauga.TabIndex = 14;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // picImagine
            // 
            this.picImagine.Location = new System.Drawing.Point(270, 12);
            this.picImagine.Name = "picImagine";
            this.picImagine.Size = new System.Drawing.Size(167, 104);
            this.picImagine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagine.TabIndex = 15;
            this.picImagine.TabStop = false;
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(355, 372);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(75, 28);
            this.btnInapoi.TabIndex = 16;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // dgvProduse
            // 
            this.dgvProduse.AutoGenerateColumns = false;
            this.dgvProduse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProduse.DataSource = this.bsProduse;
            this.dgvProduse.Location = new System.Drawing.Point(89, 186);
            this.dgvProduse.MultiSelect = false;
            this.dgvProduse.Name = "dgvProduse";
            this.dgvProduse.ReadOnly = true;
            this.dgvProduse.RowHeadersWidth = 51;
            this.dgvProduse.RowTemplate.Height = 24;
            this.dgvProduse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduse.Size = new System.Drawing.Size(260, 167);
            this.dgvProduse.TabIndex = 17;
            this.dgvProduse.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduse_CellContentClick);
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
            // produseTableAdapter
            // 
            this.produseTableAdapter.ClearBeforeFill = true;
            // 
            // categorieTableAdapter
            // 
            this.categorieTableAdapter.ClearBeforeFill = true;
            // 
            // FormProduse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvProduse);
            this.Controls.Add(this.btnInapoi);
            this.Controls.Add(this.picImagine);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnGoleste);
            this.Controls.Add(this.btnImagine);
            this.Controls.Add(this.txtImagine);
            this.Controls.Add(this.lblImagine);
            this.Controls.Add(this.cmbCategorie);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.lblPret);
            this.Controls.Add(this.txtPret);
            this.Controls.Add(this.txtDenumire);
            this.Controls.Add(this.txtUM);
            this.Controls.Add(this.lblUM);
            this.Controls.Add(this.lblDenumire);
            this.Name = "FormProduse";
            this.Text = "FormProduse";
            this.Load += new System.EventHandler(this.FormProduse_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picImagine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsProduse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.Label lblUM;
        private System.Windows.Forms.TextBox txtUM;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.Label lblImagine;
        private System.Windows.Forms.TextBox txtImagine;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private System.Windows.Forms.Button btnImagine;
        private System.Windows.Forms.Button btnGoleste;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.PictureBox picImagine;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.DataGridView dgvProduse;
        private System.Windows.Forms.BindingSource bsProduse;
        private CheltuieliZilniceDataSet cheltuieliZilniceDataSet;
        private CheltuieliZilniceDataSetTableAdapters.ProduseTableAdapter produseTableAdapter;
        private CheltuieliZilniceDataSetTableAdapters.CategorieTableAdapter categorieTableAdapter;
    }
}