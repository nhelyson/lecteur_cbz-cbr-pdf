namespace lect_cbz
{
    partial class FormLecteur
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnPrecedent;
        private System.Windows.Forms.Button btnSuivant;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Label lblLoading; // ✅ Label de chargement

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnPrecedent = new System.Windows.Forms.Button();
            this.btnSuivant = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.lblLoading = new System.Windows.Forms.Label(); // ✅ Label

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.Controls.Add(this.btnPrecedent);
            this.panelTop.Controls.Add(this.btnSuivant);
            this.panelTop.Controls.Add(this.lblPageInfo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 50;
            this.panelTop.BackColor = System.Drawing.Color.LightGray;

            // btnPrecedent
            this.btnPrecedent.Location = new System.Drawing.Point(10, 10);
            this.btnPrecedent.Size = new System.Drawing.Size(90, 30);
            this.btnPrecedent.Text = "← Précédent";
            this.btnPrecedent.UseVisualStyleBackColor = true;
            this.btnPrecedent.Click += new System.EventHandler(this.btnPrecedent_Click);

            // btnSuivant
            this.btnSuivant.Size = new System.Drawing.Size(90, 30);
            this.btnSuivant.Text = "Suivant →";
            this.btnSuivant.UseVisualStyleBackColor = true;
            this.btnSuivant.Click += new System.EventHandler(this.btnSuivant_Click);

            // lblPageInfo
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Text = "Page 0 / 0";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pictureBox
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.BackColor = System.Drawing.Color.Black;

            // lblLoading
            this.lblLoading.AutoSize = true;
            this.lblLoading.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLoading.ForeColor = System.Drawing.Color.White; // 🔁 Rouge → Blanc
            this.lblLoading.Text = "Chargement...";
            this.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLoading.Visible = false;
            this.lblLoading.BackColor = System.Drawing.Color.Black; // 🔁 Transparent → Noir
            this.lblLoading.Anchor = AnchorStyles.None;

            // FormLecteur
            this.ClientSize = new System.Drawing.Size(800, 700);
            this.Controls.Add(this.lblLoading);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.panelTop);
            this.Text = "Lecteur CBZ / PDF";
            this.Load += new System.EventHandler(this.FormLecteur_Load);
            this.Resize += new System.EventHandler(this.FormLecteur_Resize); // ✅ recentrage loader
            this.panelTop.Resize += new System.EventHandler(this.PanelTop_Resize);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
