namespace CheltuieliZilnice
{
    partial class FormStart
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
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.lblParola = new System.Windows.Forms.Label();
            this.btnAutentificare = new System.Windows.Forms.Button();
            this.btnCategorii = new System.Windows.Forms.Button();
            this.btnProduse = new System.Windows.Forms.Button();
            this.btnCheltuieli = new System.Windows.Forms.Button();
            this.btnVizualizare = new System.Windows.Forms.Button();
            this.btnDeconectare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Location = new System.Drawing.Point(0, 0);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(191, 16);
            this.lblTitlu.TabIndex = 1;
            this.lblTitlu.Text = "Gestionarea cheltuielilor zilnice";
            // 
            // lblAutor
            // 
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(0, 16);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(163, 16);
            this.lblAutor.TabIndex = 2;
            this.lblAutor.Text = "Realizat de: Popa Claudia";
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(123, 138);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(97, 16);
            this.lblNume.TabIndex = 3;
            this.lblNume.Text = "Nume utilizator:";
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(226, 138);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(190, 22);
            this.txtNume.TabIndex = 4;
            // 
            // txtParola
            // 
            this.txtParola.Location = new System.Drawing.Point(226, 178);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(190, 22);
            this.txtParola.TabIndex = 5;
            this.txtParola.UseSystemPasswordChar = true;
            // 
            // lblParola
            // 
            this.lblParola.AutoSize = true;
            this.lblParola.Location = new System.Drawing.Point(141, 181);
            this.lblParola.Name = "lblParola";
            this.lblParola.Size = new System.Drawing.Size(50, 16);
            this.lblParola.TabIndex = 6;
            this.lblParola.Text = "Parola:";
            // 
            // btnAutentificare
            // 
            this.btnAutentificare.Location = new System.Drawing.Point(250, 227);
            this.btnAutentificare.Name = "btnAutentificare";
            this.btnAutentificare.Size = new System.Drawing.Size(113, 44);
            this.btnAutentificare.TabIndex = 7;
            this.btnAutentificare.Text = "Autentificare";
            this.btnAutentificare.UseVisualStyleBackColor = true;
            this.btnAutentificare.Click += new System.EventHandler(this.btnAutentificare_Click);
            // 
            // btnCategorii
            // 
            this.btnCategorii.Location = new System.Drawing.Point(57, 401);
            this.btnCategorii.Name = "btnCategorii";
            this.btnCategorii.Size = new System.Drawing.Size(75, 37);
            this.btnCategorii.TabIndex = 8;
            this.btnCategorii.Text = "Categorii";
            this.btnCategorii.UseVisualStyleBackColor = true;
            this.btnCategorii.Click += new System.EventHandler(this.btnCategorii_Click);
            // 
            // btnProduse
            // 
            this.btnProduse.Location = new System.Drawing.Point(138, 401);
            this.btnProduse.Name = "btnProduse";
            this.btnProduse.Size = new System.Drawing.Size(75, 37);
            this.btnProduse.TabIndex = 9;
            this.btnProduse.Text = "Produse";
            this.btnProduse.UseVisualStyleBackColor = true;
            this.btnProduse.Click += new System.EventHandler(this.btnProduse_Click);
            // 
            // btnCheltuieli
            // 
            this.btnCheltuieli.Location = new System.Drawing.Point(219, 401);
            this.btnCheltuieli.Name = "btnCheltuieli";
            this.btnCheltuieli.Size = new System.Drawing.Size(152, 37);
            this.btnCheltuieli.TabIndex = 10;
            this.btnCheltuieli.Text = "Adauga Cheltuiala";
            this.btnCheltuieli.UseVisualStyleBackColor = true;
            this.btnCheltuieli.Click += new System.EventHandler(this.btnCheltuieli_Click);
            // 
            // btnVizualizare
            // 
            this.btnVizualizare.Location = new System.Drawing.Point(377, 401);
            this.btnVizualizare.Name = "btnVizualizare";
            this.btnVizualizare.Size = new System.Drawing.Size(139, 37);
            this.btnVizualizare.TabIndex = 11;
            this.btnVizualizare.Text = "Vizualizare Cheltuieli";
            this.btnVizualizare.UseVisualStyleBackColor = true;
            this.btnVizualizare.Click += new System.EventHandler(this.btnVizualizare_Click);
            // 
            // btnDeconectare
            // 
            this.btnDeconectare.Location = new System.Drawing.Point(522, 401);
            this.btnDeconectare.Name = "btnDeconectare";
            this.btnDeconectare.Size = new System.Drawing.Size(98, 37);
            this.btnDeconectare.TabIndex = 12;
            this.btnDeconectare.Text = "Deconectare";
            this.btnDeconectare.UseVisualStyleBackColor = true;
            this.btnDeconectare.Click += new System.EventHandler(this.btnDeconectare_Click);
            // 
            // FormStart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDeconectare);
            this.Controls.Add(this.btnVizualizare);
            this.Controls.Add(this.btnCheltuieli);
            this.Controls.Add(this.btnProduse);
            this.Controls.Add(this.btnCategorii);
            this.Controls.Add(this.btnAutentificare);
            this.Controls.Add(this.lblParola);
            this.Controls.Add(this.txtParola);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblNume);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.lblTitlu);
            this.Name = "FormStart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestionare cheltuieli zilnice";
            this.Load += new System.EventHandler(this.FormStart_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.Label lblParola;
        private System.Windows.Forms.Button btnAutentificare;
        private System.Windows.Forms.Button btnCategorii;
        private System.Windows.Forms.Button btnProduse;
        private System.Windows.Forms.Button btnCheltuieli;
        private System.Windows.Forms.Button btnVizualizare;
        private System.Windows.Forms.Button btnDeconectare;
    }
}

