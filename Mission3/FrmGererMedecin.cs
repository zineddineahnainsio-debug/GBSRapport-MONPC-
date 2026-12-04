using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mission3
{
    public partial class FrmGererMedecin : Form
    {
        private gsbrapportsEntities mesdonneesEF;
        private string mode;
        private int id;
        public FrmGererMedecin(gsbrapportsEntities mesdonneesEF, string mode, int id)
        {
            InitializeComponent();
            this.mesdonneesEF = mesdonneesEF;
            this.mode = mode;
            this.id = id;
            this.bdgSourceMedecin.DataSource = mesdonneesEF.medecins.ToList();
        }
        private void FrmGererMedecin_Load(object sender, EventArgs e)
        {
            
        }
        private medecin newMedecin()
        {
            medecin newMedecin = new medecin();
            newMedecin.id = this.id;
            newMedecin.nom = txtNom.Text;
            newMedecin.prenom = txtPrenom.Text;
            newMedecin.adresse = txtAdresse.Text;
            newMedecin.tel = txtTelephone.Text;
            newMedecin.specialiteComplementaire = txtSp.Text;
            newMedecin.departement = Convert.ToInt16(txtDepartement.Text);
            return newMedecin;
        }
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if(txtNom.Text == "" || txtPrenom.Text == "" || txtAdresse.Text == "" || txtTelephone.Text == "" || txtDepartement.Text == "")
            {
                MessageBox.Show("Il faut remplir tous les champs!");
            }
            else
            {
                try
                {
                    if (this.mode == "a")
                    {
                        this.mesdonneesEF.medecins.Add(newMedecin());
                        this.mesdonneesEF.SaveChanges();
                    }
                    else
                    {
                    }
                    MessageBox.Show("Sauvegardé avec succés");
                }
                catch
                {

                    MessageBox.Show("Erreur lors de l'enregistrement");
                }
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
