using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using SQLitePCL;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace lect_cbz
{
    public partial class connexion : Form
    {
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnConnexion;
        private Button btnInscription;  // bouton pour ouvrir la fenêtre inscription
        private Label lblMessage;
        private Panel mainPanel;
        private Button btnClose;

        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        public connexion()
        {
            Batteries.Init();
            Database.Initialize();

            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(450, 550);  // HAUTEUR augmentée
            this.DoubleBuffered = true;
            this.Text = "Connexion Lecteur CBZ/CBR";

            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(245, 248, 252),
                    Color.FromArgb(210, 220, 235),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            btnClose = new Button()
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(35, 35),
                Location = new Point(this.ClientSize.Width - 45, 10),
                Cursor = Cursors.Hand,
                TabStop = false,
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 230, 230);
            btnClose.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnClose);
            btnClose.BringToFront();

            mainPanel = new Panel
            {
                Size = new Size(380, 510),  // HAUTEUR augmentée
                Location = new Point((ClientSize.Width - 380) / 2, (ClientSize.Height - 510) / 2),
                BackColor = Color.White,
                Padding = new Padding(30),
                Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, 380, 510, 25, 25))
            };
            this.Controls.Add(mainPanel);

            mainPanel.MouseDown += MainPanel_MouseDown;
            mainPanel.MouseMove += MainPanel_MouseMove;
            mainPanel.MouseUp += MainPanel_MouseUp;

            Font titleFont = new Font("Segoe UI Semibold", 22);
            Font labelFont = new Font("Segoe UI", 10);
            Font textBoxFont = new Font("Segoe UI", 12);
            Font buttonFont = new Font("Segoe UI", 13, FontStyle.Bold);

            lblTitle = new Label
            {
                Text = "Connexion",
                Font = titleFont,
                ForeColor = Color.FromArgb(20, 90, 160),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80,
            };
            mainPanel.Controls.Add(lblTitle);

            int controlWidth = 320;
            int controlHeight = 45;
            int spacing = 20;
            int currentY = lblTitle.Bottom + 15;

            lblUsername = new Label
            {
                Text = "Nom d'utilisateur",
                Font = labelFont,
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                AutoSize = false,
                Width = controlWidth,
                Height = 24
            };
            mainPanel.Controls.Add(lblUsername);

            currentY += lblUsername.Height + 6;

            txtUsername = new TextBox
            {
                PlaceholderText = "Entrez votre nom d'utilisateur",
                Width = controlWidth,
                Height = controlHeight,
                Font = textBoxFont,
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Padding = new Padding(10),
            };
            mainPanel.Controls.Add(txtUsername);
            ApplyNeumorphismEffect(txtUsername);

            currentY += controlHeight + spacing;

            lblPassword = new Label
            {
                Text = "Mot de passe",
                Font = labelFont,
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                AutoSize = false,
                Width = controlWidth,
                Height = 24
            };
            mainPanel.Controls.Add(lblPassword);

            currentY += lblPassword.Height + 6;

            txtPassword = new TextBox
            {
                PlaceholderText = "Entrez votre mot de passe",
                Width = controlWidth,
                Height = controlHeight,
                Font = textBoxFont,
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Padding = new Padding(10),
            };
            mainPanel.Controls.Add(txtPassword);
            ApplyNeumorphismEffect(txtPassword);

            currentY += controlHeight + spacing;

            btnConnexion = new Button
            {
                Text = "Se connecter",
                Width = controlWidth,
                Height = 48,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = buttonFont,
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                Cursor = Cursors.Hand,
            };
            btnConnexion.FlatAppearance.BorderSize = 0;
            btnConnexion.MouseEnter += (s, e) => btnConnexion.BackColor = Color.FromArgb(0, 90, 170);
            btnConnexion.MouseLeave += (s, e) => btnConnexion.BackColor = Color.FromArgb(0, 120, 215);
            btnConnexion.Click += BtnConnexion_Click;
            mainPanel.Controls.Add(btnConnexion);

            currentY += btnConnexion.Height + 15;

            btnInscription = new Button
            {
                Text = "S'inscrire",
                Width = controlWidth,
                Height = 40,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                Cursor = Cursors.Hand,
            };
            btnInscription.FlatAppearance.BorderSize = 0;
            btnInscription.MouseEnter += (s, e) => btnInscription.BackColor = Color.DarkGray;
            btnInscription.MouseLeave += (s, e) => btnInscription.BackColor = Color.Gray;
            btnInscription.Click += BtnInscription_Click;
            mainPanel.Controls.Add(btnInscription);

            currentY += btnInscription.Height + 20;

            lblMessage = new Label
            {
                Width = controlWidth,
                Height = 30,
                ForeColor = Color.FromArgb(220, 0, 0),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = "",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
            };
            mainPanel.Controls.Add(lblMessage);
        }

        private void BtnConnexion_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            string hashedPassword = ComputeSha256Hash(password);

            using var connection = new SqliteConnection("Data Source=data.db");
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT id FROM users WHERE username = $username AND password = $password";
            cmd.Parameters.AddWithValue("$username", username);
            cmd.Parameters.AddWithValue("$password", hashedPassword);

            var result = cmd.ExecuteScalar();

            if (result != null)
            {
                int userId = Convert.ToInt32(result);

                // Activation de la session
                Session.SetUser(userId, username);

                lblMessage.ForeColor = Color.FromArgb(0, 140, 0);
                lblMessage.Text = "Connexion réussie !";

                var form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Nom d'utilisateur ou mot de passe incorrect.";
            }

            connection.Close();
        }

        private void BtnInscription_Click(object sender, EventArgs e)
        {
            var inscriptionForm = new Inscription();
            inscriptionForm.Show();
            this.Hide();  // cache la fenêtre connexion
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private void ApplyNeumorphismEffect(Control ctl)
        {
            ctl.Paint += (s, e) =>
            {
                var rect = ctl.ClientRectangle;
                rect.Inflate(-1, -1);
                using (var brushLight = new SolidBrush(Color.FromArgb(255, 255, 255)))
                using (var brushDark = new SolidBrush(Color.FromArgb(220, 220, 220)))
                using (var penLight = new Pen(Color.FromArgb(255, 255, 255)))
                using (var penDark = new Pen(Color.FromArgb(200, 200, 200)))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawLine(penLight, rect.Left, rect.Top, rect.Right, rect.Top);
                    e.Graphics.DrawLine(penLight, rect.Left, rect.Top, rect.Left, rect.Bottom);
                    e.Graphics.DrawLine(penDark, rect.Right, rect.Top, rect.Right, rect.Bottom);
                    e.Graphics.DrawLine(penDark, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
                }
            };
            ctl.Invalidate();
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        private void MainPanel_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void MainPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void MainPanel_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
    }
}
