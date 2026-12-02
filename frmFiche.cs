using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionVille
{
    public partial class frmFiche : Form
    {
        public frmFiche()
        {
            InitializeComponent();
        }



        private void Actualiser(object sender, EventArgs e)
        {
            txtResultat.Clear();
            if (chkNom.Checked) txtResultat.AppendText("Nom : " + txtNom.Text +
            Environment.NewLine);
            if (chkPrenom.Checked) txtResultat.AppendText("Prenom : " + txtPrenom.Text +
            Environment.NewLine);
            if (chkDateNaiss.Checked) txtResultat.AppendText("Date de Naissance : " + dtpDateNaiss.Value.ToString("dd/MM/yyyy") + Environment.NewLine);
            if (chkLieuNaiss.Checked) txtResultat.AppendText("Lieu de Naissance : " + txtLieuNaiss.Text +
            Environment.NewLine);
            if (chkTel.Checked) txtResultat.AppendText("Telephone : " + txtTel.Text +
            Environment.NewLine);

            txtNom.Enabled = chkNom.Checked;
            txtPrenom.Enabled = chkPrenom.Checked;
            dtpDateNaiss.Enabled = chkDateNaiss.Checked;
            txtLieuNaiss.Enabled = chkLieuNaiss.Checked;
            txtTel.Enabled = chkTel.Checked;

        }

        private void frmFiche_Load(object sender, EventArgs e)
        {
            Actualiser(null, null);
            dtpDateNaiss.MaxDate = DateTime.Today.AddDays(-1);
        }



        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }
        private void dtpDateNaiss_ValueChanged(object sender, EventArgs e)
        {
            Actualiser(sender, e);
        }
    }
}
