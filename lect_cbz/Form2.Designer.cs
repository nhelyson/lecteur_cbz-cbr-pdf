using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace lect_cbz
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private Panel sidebar;
        private Button btnLoadFolder;
        private Button btnFilter;
        private Button btnClearCache;
        private Panel panel_centrale;
        private FlowLayoutPanel flowLayoutPanelCovers;
        private PictureBox pictureCover;
        private Panel topNavbar;
        private Label lblCount;
        private Button menu_hamburger;
        private TextBox search;
        private Panel searchBorder;
        private Button btnClearSearch;
        private Label label1;
        private ContextMenuStrip dropdownMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            sidebar = new Panel();
            label1 = new Label();
            btnLoadFolder = new Button();
            btnFilter = new Button();
            btnClearCache = new Button();
            panel_centrale = new Panel();
            flowLayoutPanelCovers = new FlowLayoutPanel();
            pictureCover = new PictureBox();
            topNavbar = new Panel();
            menu_hamburger = new Button();
            searchBorder = new Panel();
            search = new TextBox();
            btnClearSearch = new Button();
            lblCount = new Label();
            dropdownMenu = new ContextMenuStrip(components);

            sidebar.SuspendLayout();
            panel_centrale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureCover).BeginInit();
            topNavbar.SuspendLayout();
            searchBorder.SuspendLayout();
            SuspendLayout();

            // === SIDEBAR ===
            sidebar.BackColor = Color.FromArgb(40, 40, 55);
            sidebar.Controls.Add(label1);
            sidebar.Controls.Add(btnLoadFolder);
            sidebar.Controls.Add(btnFilter);
            sidebar.Controls.Add(btnClearCache);
            sidebar.Dock = DockStyle.Left;
            sidebar.Size = new Size(250, 794);

            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(50, 50);
            label1.Text = "lecteur cbz";

            Color buttonBackground = Color.FromArgb(70, 130, 180);
            Color buttonHover = Color.FromArgb(100, 149, 237);
            Color buttonText = Color.White;
            Font buttonFont = new Font("Segoe UI", 10F, FontStyle.Bold);

            btnLoadFolder.Location = new Point(50, 150);
            btnLoadFolder.Size = new Size(150, 40);
            btnLoadFolder.Text = "📂 dossier";
            btnLoadFolder.FlatStyle = FlatStyle.Flat;
            btnLoadFolder.FlatAppearance.BorderSize = 0;
            btnLoadFolder.BackColor = buttonBackground;
            btnLoadFolder.ForeColor = buttonText;
            btnLoadFolder.Font = buttonFont;
            btnLoadFolder.Location = new Point(50, 150);
            btnLoadFolder.Cursor = Cursors.Hand;
            btnLoadFolder.Region = Region.FromHrgn(NativeMethods.CreateRoundRectRgn(0, 0, btnLoadFolder.Width, btnLoadFolder.Height, 10, 10));
            btnLoadFolder.MouseEnter += (s, e) => btnLoadFolder.BackColor = buttonHover;
            btnLoadFolder.MouseLeave += (s, e) => btnLoadFolder.BackColor = buttonBackground;

            btnFilter.Location = new Point(50, 210);
            btnFilter.Size = new Size(150, 40);
            btnFilter.Location = new Point(50, 210);
            btnFilter.Text = "🔍 filtrer";
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.BackColor = buttonBackground;
            btnFilter.ForeColor = buttonText;
            btnFilter.Font = buttonFont;
            btnFilter.Cursor = Cursors.Hand;
            btnFilter.Region = Region.FromHrgn(NativeMethods.CreateRoundRectRgn(0, 0, btnFilter.Width, btnFilter.Height, 10, 10));
            btnFilter.MouseEnter += (s, e) => btnFilter.BackColor = buttonHover;
            btnFilter.MouseLeave += (s, e) => btnFilter.BackColor = buttonBackground;

            btnClearCache.Location = new Point(50, 270);
            btnClearCache.Size = new Size(150, 40);
            btnClearCache.Text = "🧹 nettoyer cache";
            btnClearCache.FlatStyle = FlatStyle.Flat;
            btnClearCache.FlatAppearance.BorderSize = 0;
            btnClearCache.BackColor = buttonBackground;
            btnClearCache.ForeColor = buttonText;
            btnClearCache.Font = buttonFont;
            btnClearCache.Cursor = Cursors.Hand;
            btnClearCache.Region = Region.FromHrgn(NativeMethods.CreateRoundRectRgn(0, 0, btnClearCache.Width, btnClearCache.Height, 10, 10));
            btnClearCache.MouseEnter += (s, e) => btnClearCache.BackColor = buttonHover;
            btnClearCache.MouseLeave += (s, e) => btnClearCache.BackColor = buttonBackground;

            panel_centrale.BackColor = SystemColors.Window;
            panel_centrale.Controls.Add(flowLayoutPanelCovers);
            panel_centrale.Controls.Add(topNavbar);
            panel_centrale.Dock = DockStyle.Fill;
            panel_centrale.Location = new Point(250, 0);
            panel_centrale.Size = new Size(934, 794);

            flowLayoutPanelCovers.AutoScroll = true;
            flowLayoutPanelCovers.BackColor = Color.White;
            flowLayoutPanelCovers.Dock = DockStyle.Fill;
            flowLayoutPanelCovers.Margin = new Padding(0);
            flowLayoutPanelCovers.Padding = new Padding(10, 0, 0, 0);

            pictureCover.Location = new Point(13, 63);
            pictureCover.Size = new Size(500, 700);
            pictureCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureCover.Visible = false;
            flowLayoutPanelCovers.Controls.Add(pictureCover);

            topNavbar.BackColor = Color.FromArgb(40, 40, 55);
            topNavbar.Controls.Add(menu_hamburger);
            topNavbar.Controls.Add(searchBorder);
            topNavbar.Controls.Add(lblCount);
            topNavbar.Dock = DockStyle.Top;
            topNavbar.Size = new Size(934, 70);

            menu_hamburger.Anchor = AnchorStyles.Right;
            menu_hamburger.BackColor = Color.FromArgb(255, 128, 128);
            menu_hamburger.FlatAppearance.BorderSize = 0;
            menu_hamburger.FlatStyle = FlatStyle.Flat;
            menu_hamburger.ForeColor = Color.White;
            menu_hamburger.Location = new Point(750, 13);
            menu_hamburger.Size = new Size(94, 29);
            menu_hamburger.Text = "☰";
            menu_hamburger.UseVisualStyleBackColor = false;

            searchBorder.BackColor = Color.White;
            searchBorder.Controls.Add(search);
            searchBorder.Controls.Add(btnClearSearch);
            searchBorder.Location = new Point(488, 13);
            searchBorder.Margin = new Padding(0);
            searchBorder.Padding = new Padding(10, 4, 10, 4);
            searchBorder.Size = new Size(490, 32);
            searchBorder.Paint += SearchBorder_Paint;

            search.BackColor = Color.White;
            search.BorderStyle = BorderStyle.None;
            search.Dock = DockStyle.Fill;
            search.Font = new Font("Segoe UI", 10F);
            search.ForeColor = Color.DimGray;
            search.PlaceholderText = "Rechercher un fichier...";

            btnClearSearch.Text = "✖";
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.Font = new Font("Segoe UI", 8);
            btnClearSearch.Size = new Size(25, 25);
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.ForeColor = Color.Gray;
            btnClearSearch.Dock = DockStyle.Right;
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.Click += (s, e) => search.Text = "";

            lblCount.ForeColor = Color.White;
            lblCount.Location = new Point(10, 15);
            lblCount.Size = new Size(200, 23);
            lblCount.Text = "Fichiers trouvés : 0";

          
            dropdownMenu.Items.Add("❓ Aide", null, (s, e) => MessageBox.Show("Aide en cours..."));
            dropdownMenu.Items.Add("🔒 Déconnexion", null, (s, e) => Application.Exit());
            menu_hamburger.Click += (s, e) =>
            {
                dropdownMenu.Show(menu_hamburger, new Point(0, menu_hamburger.Height));
            };

            ClientSize = new Size(1184, 794);
            Controls.Add(panel_centrale);
            Controls.Add(sidebar);
            Name = "Form2";
            Text = "Lecteur CBZ";

            sidebar.ResumeLayout(false);
            sidebar.PerformLayout();
            panel_centrale.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureCover).EndInit();
            topNavbar.ResumeLayout(false);
            searchBorder.ResumeLayout(false);
            searchBorder.PerformLayout();
            ResumeLayout(false);
        }

        private void SearchBorder_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            int radius = 10;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            panel.Region = new Region(path);
            using var pen = new Pen(Color.FromArgb(100, 0, 0, 0), 1);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.DrawPath(pen, path);
        }

        internal static class NativeMethods
        {
            [DllImport("gdi32.dll")]
            public static extern IntPtr CreateRoundRectRgn(
                int nLeftRect, int nTopRect,
                int nRightRect, int nBottomRect,
                int nWidthEllipse, int nHeightEllipse);
        }
    }
}
