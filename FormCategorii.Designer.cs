namespace CheltuieliZilnice
{
    partial class FormCategorii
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
            this.lblDenumireCategorie = new System.Windows.Forms.Label();
            this.txtDenumireCategorie = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnGoleste = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.dgvCategorii = new System.Windows.Forms.DataGridView();
            this.idCategorieDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DenumireCategorie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bsCategorii = new System.Windows.Forms.BindingSource(this.components);
            this.cheltuieliZilniceDataSet = new CheltuieliZilnice.CheltuieliZilniceDataSet();
            this.categorieTableAdapter = new CheltuieliZilnice.CheltuieliZilniceDataSetTableAdapters.CategorieTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorii)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsCategorii)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDenumireCategorie
            // 
            this.lblDenumireCategorie.AutoSize = true;
            this.lblDenumireCategorie.Location = new System.Drawing.Point(49, 72);
            this.lblDenumireCategorie.Name = "lblDenumireCategorie";
            this.lblDenumireCategorie.Size = new System.Drawing.Size(130, 16);
            this.lblDenumireCategorie.TabIndex = 0;
            this.lblDenumireCategorie.Text = "Denumire Categorie:";
            // 
            // txtDenumireCategorie
            // 
            this.txtDenumireCategorie.Location = new System.Drawing.Point(185, 66);
            this.txtDenumireCategorie.Name = "txtDenumireCategorie";
            this.txtDenumireCategorie.Size = new System.Drawing.Size(236, 22);
            this.txtDenumireCategorie.TabIndex = 1;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(71, 94);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(75, 23);
            this.btnAdauga.TabIndex = 2;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(152, 94);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(75, 23);
            this.btnModifica.TabIndex = 3;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnGoleste
            // 
            this.btnGoleste.Location = new System.Drawing.Point(314, 94);
            this.btnGoleste.Name = "btnGoleste";
            this.btnGoleste.Size = new System.Drawing.Size(75, 23);
            this.btnGoleste.TabIndex = 4;
            this.btnGoleste.Text = "Goleste";
            this.btnGoleste.UseVisualStyleBackColor = true;
            this.btnGoleste.Click += new System.EventHandler(this.btnGoleste_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(233, 94);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(75, 23);
            this.btnSterge.TabIndex = 5;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // dgvCategorii
            // 
            this.dgvCategorii.AutoGenerateColumns = false;
            this.dgvCategorii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategorii.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idCategorieDataGridViewTextBoxColumn,
            this.DenumireCategorie});
            this.dgvCategorii.DataSource = this.bsCategorii;
            this.dgvCategorii.Location = new System.Drawing.Point(12, 168);
            this.dgvCategorii.MultiSelect = false;
            this.dgvCategorii.Name = "dgvCategorii";
            this.dgvCategorii.RowHeadersWidth = 51;
            this.dgvCategorii.RowTemplate.Height = 24;
            this.dgvCategorii.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategorii.Size = new System.Drawing.Size(309, 249);
            this.dgvCategorii.TabIndex = 6;
            this.dgvCategorii.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategorii_CellClick);
            // 
            // idCategorieDataGridViewTextBoxColumn
            // 
            this.idCategorieDataGridViewTextBoxColumn.DataPropertyName = "IdCategorie";
            this.idCategorieDataGridViewTextBoxColumn.HeaderText = "IdCategorie";
            this.idCategorieDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idCategorieDataGridViewTextBoxColumn.Name = "idCategorieDataGridViewTextBoxColumn";
            this.idCategorieDataGridViewTextBoxColumn.Width = 125;
            // 
            // DenumireCategorie
            // 
            this.DenumireCategorie.DataPropertyName = "DenumireCategorie";
            this.DenumireCategorie.HeaderText = "DenumireCategorie";
            this.DenumireCategorie.MinimumWidth = 6;
            this.DenumireCategorie.Name = "DenumireCategorie";
            this.DenumireCategorie.Width = 125;
            // 
            // bsCategorii
            // 
            this.bsCategorii.DataMember = "Categorie";
            this.bsCategorii.DataSource = this.cheltuieliZilniceDataSet;
            // 
            // cheltuieliZilniceDataSet
            // 
            this.cheltuieliZilniceDataSet.DataSetName = "CheltuieliZilniceDataSet";
            this.cheltuieliZilniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // categorieTableAdapter
            // 
            this.categorieTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(397, 394);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Inapoi";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // FormCategorii
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvCategorii);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnGoleste);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtDenumireCategorie);
            this.Controls.Add(this.lblDenumireCategorie);
            this.Name = "FormCategorii";
            this.Text = "Gestionare Categorii";
            this.Load += new System.EventHandler(this.FormCategorii_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorii)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsCategorii)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cheltuieliZilniceDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDenumireCategorie;
        private System.Windows.Forms.TextBox txtDenumireCategorie;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnGoleste;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.DataGridView dgvCategorii;
        private System.Windows.Forms.BindingSource bsCategorii;
        private CheltuieliZilniceDataSet cheltuieliZilniceDataSet;
        private CheltuieliZilniceDataSetTableAdapters.CategorieTableAdapter categorieTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idCategorieDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DenumireCategorie;
        private System.Windows.Forms.Button button1;
    }
}