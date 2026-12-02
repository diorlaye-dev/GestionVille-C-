namespace GestionVille
{
    partial class frmFiche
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
            chkNom = new CheckBox();
            chkPrenom = new CheckBox();
            chkLieuNaiss = new CheckBox();
            chkTel = new CheckBox();
            txtNom = new TextBox();
            txtTel = new TextBox();
            txtLieuNaiss = new TextBox();
            txtPrenom = new TextBox();
            txtResultat = new TextBox();
            chkDateNaiss = new CheckBox();
            dtpDateNaiss = new DateTimePicker();
            SuspendLayout();
            // 
            // chkNom
            // 
            chkNom.AutoSize = true;
            chkNom.Location = new Point(48, 42);
            chkNom.Margin = new Padding(3, 4, 3, 4);
            chkNom.Name = "chkNom";
            chkNom.Size = new Size(58, 21);
            chkNom.TabIndex = 0;
            chkNom.Text = "Nom";
            chkNom.UseVisualStyleBackColor = true;
            chkNom.CheckedChanged += Actualiser;
            chkNom.TextChanged += Actualiser;
            // 
            // chkPrenom
            // 
            chkPrenom.AutoSize = true;
            chkPrenom.Location = new Point(48, 84);
            chkPrenom.Margin = new Padding(3, 4, 3, 4);
            chkPrenom.Name = "chkPrenom";
            chkPrenom.Size = new Size(78, 21);
            chkPrenom.TabIndex = 1;
            chkPrenom.Text = "Prenom";
            chkPrenom.UseVisualStyleBackColor = true;
            chkPrenom.CheckedChanged += Actualiser;
            chkPrenom.TextChanged += Actualiser;
            // 
            // chkLieuNaiss
            // 
            chkLieuNaiss.AutoSize = true;
            chkLieuNaiss.Location = new Point(48, 168);
            chkLieuNaiss.Margin = new Padding(3, 4, 3, 4);
            chkLieuNaiss.Name = "chkLieuNaiss";
            chkLieuNaiss.Size = new Size(147, 21);
            chkLieuNaiss.TabIndex = 3;
            chkLieuNaiss.Text = "Lieu de Naissance";
            chkLieuNaiss.UseVisualStyleBackColor = true;
            chkLieuNaiss.CheckedChanged += Actualiser;
            chkLieuNaiss.TextChanged += Actualiser;
            // 
            // chkTel
            // 
            chkTel.AutoSize = true;
            chkTel.Location = new Point(48, 210);
            chkTel.Margin = new Padding(3, 4, 3, 4);
            chkTel.Name = "chkTel";
            chkTel.Size = new Size(96, 21);
            chkTel.TabIndex = 4;
            chkTel.Text = "Telephone";
            chkTel.UseVisualStyleBackColor = true;
            chkTel.CheckedChanged += Actualiser;
            chkTel.TextChanged += Actualiser;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(408, 40);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(193, 25);
            txtNom.TabIndex = 5;
            txtNom.TextChanged += Actualiser;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(408, 202);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(193, 25);
            txtTel.TabIndex = 6;
            txtTel.TextChanged += Actualiser;
            txtTel.KeyPress += txtTel_KeyPress;
            // 
            // txtLieuNaiss
            // 
            txtLieuNaiss.Location = new Point(408, 162);
            txtLieuNaiss.Name = "txtLieuNaiss";
            txtLieuNaiss.Size = new Size(193, 25);
            txtLieuNaiss.TabIndex = 7;
            txtLieuNaiss.TextChanged += Actualiser;
           
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(408, 80);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(193, 25);
            txtPrenom.TabIndex = 9;
            txtPrenom.TextChanged += Actualiser;
           
            // 
            // txtResultat
            // 
            txtResultat.BackColor = SystemColors.Window;
            txtResultat.Location = new Point(32, 316);
            txtResultat.Multiline = true;
            txtResultat.Name = "txtResultat";
            txtResultat.ReadOnly = true;
            txtResultat.Size = new Size(244, 109);
            txtResultat.TabIndex = 10;
            // 
            // chkDateNaiss
            // 
            chkDateNaiss.AutoSize = true;
            chkDateNaiss.Location = new Point(48, 126);
            chkDateNaiss.Margin = new Padding(3, 4, 3, 4);
            chkDateNaiss.Name = "chkDateNaiss";
            chkDateNaiss.Size = new Size(148, 21);
            chkDateNaiss.TabIndex = 2;
            chkDateNaiss.Text = "Date de Naissance";
            chkDateNaiss.UseVisualStyleBackColor = true;
            chkDateNaiss.CheckedChanged += Actualiser;
            chkDateNaiss.TextChanged += Actualiser;
            // 
            // dtpDateNaiss
            // 
            dtpDateNaiss.CustomFormat = "dd/MM/yyyy";
            dtpDateNaiss.Format = DateTimePickerFormat.Custom;
            dtpDateNaiss.Location = new Point(409, 124);
            dtpDateNaiss.Name = "dtpDateNaiss";
            dtpDateNaiss.Size = new Size(192, 25);
            dtpDateNaiss.TabIndex = 11;
            dtpDateNaiss.ValueChanged += dtpDateNaiss_ValueChanged;
            // 
            // frmFiche
            // 
            AutoScaleDimensions = new SizeF(9F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1028, 510);
            ControlBox = false;
            Controls.Add(dtpDateNaiss);
            Controls.Add(txtResultat);
            Controls.Add(txtPrenom);
            Controls.Add(txtLieuNaiss);
            Controls.Add(txtTel);
            Controls.Add(txtNom);
            Controls.Add(chkTel);
            Controls.Add(chkLieuNaiss);
            Controls.Add(chkDateNaiss);
            Controls.Add(chkPrenom);
            Controls.Add(chkNom);
            Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ButtonHighlight;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmFiche";
            Text = "frmFiche";
            Load += frmFiche_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkNom;
        private CheckBox chkPrenom;
        private CheckBox chkLieuNaiss;
        private CheckBox chkTel;
        private TextBox txtNom;
        private TextBox txtTel;
        private TextBox txtLieuNaiss;
        private TextBox txtPrenom;
        private TextBox txtResultat;
        private CheckBox chkDateNaiss;
        private DateTimePicker dtpDateNaiss;
    }
}