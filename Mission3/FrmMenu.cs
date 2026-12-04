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
    public partial class FrmMenu : Form
    {
        private gsbrapportsEntities mesdonneesEF;
        public FrmMenu()
        {
            InitializeComponent();
            this.mesdonneesEF = new gsbrapportsEntities();
        }


        private void MainFrm_Load(object sender, EventArgs e)
        {

        }

        private void GestionMédecins_Click(object sender, EventArgs e)
        {
            FrmMédecins m = new FrmMédecins(this.mesdonneesEF);
            m.MdiParent = this;
            m.Show();
        }
    }
}
