namespace GestionVille
{
    partial class frmVilleComboBox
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
            btnQuitter = new Button();
            btnToutSupprimer = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            cmbVille = new ComboBox();
            SuspendLayout();
            // 
            // btnQuitter
            // 
            btnQuitter.ForeColor = SystemColors.ControlText;
            btnQuitter.Location = new Point(577, 556);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(254, 55);
            btnQuitter.TabIndex = 9;
            btnQuitter.Text = "&Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // btnToutSupprimer
            // 
            btnToutSupprimer.ForeColor = SystemColors.ControlText;
            btnToutSupprimer.Location = new Point(577, 386);
            btnToutSupprimer.Name = "btnToutSupprimer";
            btnToutSupprimer.Size = new Size(254, 56);
            btnToutSupprimer.TabIndex = 8;
            btnToutSupprimer.Text = "&Tout Supprimer";
            btnToutSupprimer.UseVisualStyleBackColor = true;
            btnToutSupprimer.Click += btnToutSupprimer_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.ForeColor = SystemColors.ControlText;
            btnSupprimer.Location = new Point(577, 219);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(254, 51);
            btnSupprimer.TabIndex = 7;
            btnSupprimer.Text = "&Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.ForeColor = SystemColors.ControlText;
            btnAjouter.Location = new Point(577, 42);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(254, 53);
            btnAjouter.TabIndex = 6;
            btnAjouter.Text = "A&jouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // cmbVille
            // 
            cmbVille.FormattingEnabled = true;
            cmbVille.Location = new Point(46, 61);
            cmbVille.Name = "cmbVille";
            cmbVille.Size = new Size(361, 34);
            cmbVille.TabIndex = 10;
            // 
            // frmVilleComboBox
            // 
            AcceptButton = btnAjouter;
            AutoScaleDimensions = new SizeF(15F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(869, 634);
            ControlBox = false;
            Controls.Add(cmbVille);
            Controls.Add(btnQuitter);
            Controls.Add(btnToutSupprimer);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Font = new Font("Algerian", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlLightLight;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmVilleComboBox";
            Text = "Gestion des Villes";
            Load += frmVilleComboBox_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnQuitter;
        private Button btnToutSupprimer;
        private Button btnSupprimer;
        private Button btnAjouter;
        private ComboBox cmbVille;
    }
}