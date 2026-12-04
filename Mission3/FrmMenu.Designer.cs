namespace Mission3
{
    partial class FrmMenu
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.Gestion = new System.Windows.Forms.MenuStrip();
            this.GestionMédecins = new System.Windows.Forms.ToolStripMenuItem();
            this.Gestion.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gestion
            // 
            this.Gestion.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.Gestion.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.Gestion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.GestionMédecins});
            this.Gestion.Location = new System.Drawing.Point(0, 0);
            this.Gestion.Name = "Gestion";
            this.Gestion.Size = new System.Drawing.Size(800, 36);
            this.Gestion.TabIndex = 0;
            this.Gestion.Text = "menuStrip1";
            // 
            // GestionMédecins
            // 
            this.GestionMédecins.Name = "GestionMédecins";
            this.GestionMédecins.Size = new System.Drawing.Size(168, 29);
            this.GestionMédecins.Text = "Gestion médecins";
            this.GestionMédecins.Click += new System.EventHandler(this.GestionMédecins_Click);
            // 
            // FrmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Gestion);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.Gestion;
            this.Name = "FrmMenu";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainFrm_Load);
            this.Gestion.ResumeLayout(false);
            this.Gestion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip Gestion;
        private System.Windows.Forms.ToolStripMenuItem GestionMédecins;
    }
}

