using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mission3
{
    public partial class FrmMédecins : Form
    {
        private gsbrapportsEntities mesdonneesEF;
        public FrmMédecins(gsbrapportsEntities mesdonneesEF)
        {
            InitializeComponent();
            this.mesdonneesEF = mesdonneesEF;
            this.bdgMedecin.DataSource = mesdonneesEF.medecins.ToList();
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmListeMédecins_Load(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;
            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 7)
                {
                    FrmGererMedecin m = new FrmGererMedecin(this.mesdonneesEF, "m", Int32.Parse(dgvMedecin.Rows[e.RowIndex].Cells[0].Value.ToString()));
                    m.Show();
                }
                if (e.ColumnIndex == 8)
                {
                    string message = "Êtes vous sûr de vouloir supprimer ce médecin?";
                    string title = "Confirmation";
                    MessageBoxButtons button = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show(message, title, button);
                    if(result == DialogResult.Yes)
                    {

                    }
                    else
                    {
                        
                    }
                }
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmGererMedecin a = new FrmGererMedecin(this.mesdonneesEF, "a", int.Parse(dgvMedecin.Rows[dgvMedecin.Rows.Count-2].Cells[0].Value.ToString())+1);
            a.Show();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if(txtsearch.Text != "Recherche de médecins......") { 
                string searchValue = txtsearch.Text;
                try
                {
                    bool valueResult = false;
                    foreach (DataGridViewRow row in dgvMedecin.Rows)
                    {
                        bool selected = false;
                        int rowIndex = row.Index;
                        for (int i = 0; i < row.Cells.Count-2; i++)
                        {   
                            if (row.Cells[i].Value != null)
                            {
                                if (row.Cells[i].Value.ToString().Contains(searchValue))
                                {
                                    dgvMedecin.Show();
                                    dgvMedecin.Rows[rowIndex].Selected = true;
                                    valueResult = true;
                                    dgvMedecin.Rows[rowIndex].Visible = true;
                                    selected = true;
                                }
                                
                            }
                         }
                        if (!selected)
                        {
                            dgvMedecin.Rows[rowIndex].Visible = false;
                        }
                    }
                    if (!valueResult)
                    {
                        dgvMedecin.Hide();
                        return;
                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show(exc.Message);
                }
            }
        }
    }
}
