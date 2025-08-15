using Microsoft.Data.Sqlite;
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
    public partial class Inscription : Form
    {
        private Label lblTitle, lblMessage;
        private TextBox txtUsername, txtPassword, txtConfirmPassword;
        private Button btnRegister, btnCancel, btnClose;
        private Panel mainPanel;

        private bool dragging = false;
        private Point dragCursorPoint, dragFormPoint;

        public Inscription()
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
            this.ClientSize = new Size(450, 650);
            this.DoubleBuffered = true;
            this.Text = "Inscription Lecteur CBZ/CBR";

            this.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(245, 248, 252),
                    Color.FromArgb(210, 220, 235),
                    90F);
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            };

            btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(35, 35),
                Location = new Point(this.ClientSize.Width - 45, 10),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 230, 230);
            btnClose.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnClose);

            mainPanel = new Panel
            {
                Size = new Size(380, 580),
                Location = new Point((ClientSize.Width - 380) / 2, (ClientSize.Height - 580) / 2),
                BackColor = Color.White,
                Padding = new Padding(30),
                Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 380, 580, 25, 25))
            };
            this.Controls.Add(mainPanel);

            mainPanel.MouseDown += MainPanel_MouseDown;
            mainPanel.MouseMove += MainPanel_MouseMove;
            mainPanel.MouseUp += MainPanel_MouseUp;

            Font labelFont = new Font("Segoe UI", 10);
            Font textBoxFont = new Font("Segoe UI", 12);
            Font buttonFont = new Font("Segoe UI", 13, FontStyle.Bold);

            int controlWidth = 320;
            int controlHeight = 50;
            int spacing = 26;
            int currentY = 40;

            lblTitle = new Label
            {
                Text = "Inscription",
                Font = new Font("Segoe UI Semibold", 22),
                ForeColor = Color.FromArgb(20, 90, 160),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = mainPanel.Width,
                Height = 60,
                Location = new Point(0, currentY)
            };
            mainPanel.Controls.Add(lblTitle);

            currentY += 70;

            void AddLabelAndTextbox(string labelText, out TextBox textbox, bool password = false)
            {
                var lbl = new Label
                {
                    Text = labelText,
                    Font = labelFont,
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                    AutoSize = false,
                    Width = controlWidth,
                    Height = 24
                };
                mainPanel.Controls.Add(lbl);

                currentY += lbl.Height + 6;

                textbox = new TextBox
                {
                    Width = controlWidth,
                    Height = controlHeight,
                    Font = textBoxFont,
                    Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                    BorderStyle = BorderStyle.None,
                    BackColor = Color.White,
                    Padding = new Padding(10),
                    UseSystemPasswordChar = password,
                    PlaceholderText = labelText
                };
                mainPanel.Controls.Add(textbox);
                ApplyNeumorphismEffect(textbox);

                currentY += controlHeight + spacing;
            }

            AddLabelAndTextbox("Nom d'utilisateur", out txtUsername);
            AddLabelAndTextbox("Mot de passe", out txtPassword, password: true);
            AddLabelAndTextbox("Confirmer le mot de passe", out txtConfirmPassword, password: true);

            btnRegister = new Button
            {
                Text = "S'inscrire",
                Width = controlWidth,
                Height = 52,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = buttonFont,
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            mainPanel.Controls.Add(btnRegister);

            currentY += btnRegister.Height + 20;

            btnCancel = new Button
            {
                Text = "Connexion",
                Width = controlWidth,
                Height = 40,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Location = new Point((mainPanel.Width - controlWidth) / 2, currentY),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) =>
            {
                var login = new connexion();
                login.Show();
                this.Close();
            };
            mainPanel.Controls.Add(btnCancel);

            currentY += 60;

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

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            using var connection = new SqliteConnection("Data Source=data.db");
            connection.Open();

            var createTableCmd = connection.CreateCommand();
            createTableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS users (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL UNIQUE,
                    password TEXT NOT NULL
                );
            ";
            createTableCmd.ExecuteNonQuery();

            var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM users WHERE username = $username";
            checkCmd.Parameters.AddWithValue("$username", username);
            long userExists = (long)checkCmd.ExecuteScalar();

            if (userExists > 0)
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Nom d'utilisateur déjà utilisé.";
                return;
            }

            string hashedPassword = ComputeSha256Hash(password);

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = "INSERT INTO users (username, password) VALUES ($username, $password)";
            insertCmd.Parameters.AddWithValue("$username", username);
            insertCmd.Parameters.AddWithValue("$password", hashedPassword);

            try
            {
                insertCmd.ExecuteNonQuery();

                // Récupérer l'id du nouvel utilisateur
                var lastIdCmd = connection.CreateCommand();
                lastIdCmd.CommandText = "SELECT last_insert_rowid()";
                long lastId = (long)lastIdCmd.ExecuteScalar();

                // Démarrer la session
                Session.SetUser((int)lastId, username);

                // Ouvrir la fenêtre principale (Form2)
                Form2 form2 = new Form2();
                form2.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = Color.FromArgb(220, 0, 0);
                lblMessage.Text = "Erreur lors de l'inscription : " + ex.Message;
            }

            connection.Close();
        }

        private string ComputeSha256Hash(string rawData)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }

        private void ApplyNeumorphismEffect(Control ctl)
        {
            ctl.Paint += (s, e) =>
            {
                var rect = ctl.ClientRectangle;
                rect.Inflate(-1, -1);
                using var penLight = new Pen(Color.FromArgb(255, 255, 255));
                using var penDark = new Pen(Color.FromArgb(200, 200, 200));
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawLine(penLight, rect.Left, rect.Top, rect.Right, rect.Top);
                e.Graphics.DrawLine(penLight, rect.Left, rect.Top, rect.Left, rect.Bottom);
                e.Graphics.DrawLine(penDark, rect.Right, rect.Top, rect.Right, rect.Bottom);
                e.Graphics.DrawLine(penDark, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
            };
            ctl.Invalidate();
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect,
                                                        int nBottomRect, int nWidthEllipse, int nHeightEllipse);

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
