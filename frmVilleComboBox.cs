using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionVille
{
    public partial class frmVilleComboBox : Form
    {
        public frmVilleComboBox()
        {
            InitializeComponent();
        }

        private void frmVilleComboBox_Load(object sender, EventArgs e)
        {

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cmbVille.SelectedIndex >= 0)
            {
                cmbVille.Items.RemoveAt(cmbVille.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Sélectionnez une ville à supprimer");
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            string ville = cmbVille.Text.Trim();

            if (string.IsNullOrEmpty(ville))
            {
                MessageBox.Show("Veuillez entrer une ville.", "Champ vide",
                                MessageBoxButtons.OK);
                cmbVille.Focus();
                return;
            }

            bool existeDeja = false;
            foreach (string item in cmbVille.Items)
            {
                if (item.Equals(ville, StringComparison.OrdinalIgnoreCase))
                {
                    existeDeja = true;
                    break;
                }
            }

            if (existeDeja)
            {
                MessageBox.Show("Cette ville est déjà dans la liste.", "Doublon",
                                MessageBoxButtons.OK);
                cmbVille.Focus();
                return;
            }

            cmbVille.Items.Add(ville);
            cmbVille.Text = string.Empty;
            cmbVille.Focus();
        }

        private void btnToutSupprimer_Click(object sender, EventArgs e)
        {
            cmbVille.Items.Clear();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}