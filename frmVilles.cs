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
    public partial class frmVilles : Form
    {
        public frmVilles()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstVilles.SelectedIndex >= 0) {
                lstVilles.Items.RemoveAt(lstVilles.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Sélectionnez une ville à supprimer");
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {


          
            string ville = txtVilles.Text.Trim();

           
            if (string.IsNullOrEmpty(ville))
            {
                MessageBox.Show("Veuillez entrer une ville.", "Champ vide",
                                MessageBoxButtons.OK);
                txtVilles.Focus();
                return;
            }

            
            bool existeDeja = false;
            foreach (string item in lstVilles.Items)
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
                
                txtVilles.Focus();
                return;
            }

            
            lstVilles.Items.Add(ville);
            txtVilles.Clear();
            txtVilles.Focus();
        }

        private void btnToutSupprimer_Click(object sender, EventArgs e)
        {
            lstVilles.Items.Clear();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
