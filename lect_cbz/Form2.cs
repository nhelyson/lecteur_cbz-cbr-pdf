using PdfiumViewer;
using SharpCompress.Archives.Rar;
using SharpCompress.Archives.SevenZip;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text.RegularExpressions;
using PdfiumViewer;
using SharpCompress.Archives;
using SharpCompress.Archives.Rar;
using SharpCompress.Archives.SevenZip;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lect_cbz
{
    public partial class Form2 : Form
    {
        private List<string> fichiersDansDossier = new List<string>();
        private readonly string cacheFolder = Path.Combine(Path.GetTempPath(), "lect_cbz_cache");

        private string filtreExtension = "all"; // all, cbz, zip, cbr, pdf, rar, 7z
        private ContextMenuStrip filterMenu;

        private FileSystemWatcher dossierWatcher;
        private string dossierSurveille = null;

        // Nouveau menu contextuel pour menu hamburger
        private ContextMenuStrip menuHamburgerContextMenu;
        private ToolStripMenuItem deconnexionMenuItem;

        // Ajout pour debounce et éviter déclenchements multiples
        private DateTime lastUpdate = DateTime.MinValue;
        private readonly TimeSpan debounceDelay = TimeSpan.FromSeconds(2);

        // ** Ajout menu contextuel suppression fichier **
        private ContextMenuStrip contextMenuDelete;
        private PictureBox currentPictureBox; // pour savoir quel PictureBox est concerné par le clic droit

        public Form2()
        {
            InitializeComponent();

            // Création du menu contextuel pour le menu hamburger
            menuHamburgerContextMenu = new ContextMenuStrip();
            deconnexionMenuItem = new ToolStripMenuItem("Déconnexion");
            deconnexionMenuItem.Click += DeconnexionMenuItem_Click;
            menuHamburgerContextMenu.Items.Add(deconnexionMenuItem);

            // Affichage du nom utilisateur dans menu hamburger et activation du menu contextuel
            if (Session.IsAuthenticated())
            {
                menu_hamburger.Text = $"☰ {Session.GetUsername()}";
                deconnexionMenuItem.Visible = true; // Affiche "Déconnexion"
                menu_hamburger.ContextMenuStrip = menuHamburgerContextMenu;
            }
            else
            {
                menu_hamburger.Text = "☰ non connecté";
                deconnexionMenuItem.Visible = false; // Cache "Déconnexion"
                menu_hamburger.ContextMenuStrip = null;
            }

            menu_hamburger.Size = new Size(150, 29);
            menu_hamburger.TextAlign = ContentAlignment.MiddleLeft;

            flowLayoutPanelCovers.AutoScroll = true;
            flowLayoutPanelCovers.WrapContents = true;
            flowLayoutPanelCovers.Dock = DockStyle.Fill;
            flowLayoutPanelCovers.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanelCovers.BackColor = Color.White;
            flowLayoutPanelCovers.Margin = new Padding(0);

            btnLoadFolder.Click += btnLoadFolder_Click;
            btnClearCache.Click += BtnClearCache_Click;

            filterMenu = new ContextMenuStrip();
            filterMenu.Items.Add("Tout afficher", null, (s, e) => { filtreExtension = "all"; AppliquerFiltres(); });
            filterMenu.Items.Add("CBZ uniquement", null, (s, e) => { filtreExtension = "cbz"; AppliquerFiltres(); });
            filterMenu.Items.Add("ZIP uniquement", null, (s, e) => { filtreExtension = "zip"; AppliquerFiltres(); });
            filterMenu.Items.Add("CBR uniquement", null, (s, e) => { filtreExtension = "cbr"; AppliquerFiltres(); });
            filterMenu.Items.Add("PDF uniquement", null, (s, e) => { filtreExtension = "pdf"; AppliquerFiltres(); });
            filterMenu.Items.Add("RAR uniquement", null, (s, e) => { filtreExtension = "rar"; AppliquerFiltres(); });
            filterMenu.Items.Add("7Z uniquement", null, (s, e) => { filtreExtension = "7z"; AppliquerFiltres(); });

            btnFilter.Click += (s, e) =>
            {
                filterMenu.Show(btnFilter, new Point(0, btnFilter.Height));
            };

            search.TextChanged += (s, e) => AppliquerFiltres();
            btnClearSearch.Click += (s, e) => search.Text = "";

            // ** Création du menu contextuel suppression **
            contextMenuDelete = new ContextMenuStrip();
            var deleteItem = new ToolStripMenuItem("Supprimer");
            deleteItem.Click += DeleteItem_Click;
            contextMenuDelete.Items.Add(deleteItem);
        }

        private void DeconnexionMenuItem_Click(object sender, EventArgs e)
        {
            Session.Logout(); // Détruit la session utilisateur

            // Fermer toutes les fenêtres ouvertes sauf celle-ci
            foreach (Form frm in Application.OpenForms.Cast<Form>().ToList())
            {
                if (frm != this)
                {
                    frm.Close();
                }
            }

            // Fermer la fenêtre principale (celle-ci)
            this.Close();

            // Quitter proprement l'application
            Application.Exit();

            // Si vraiment ça ne ferme pas, décommenter la ligne suivante (brutale)
            // Environment.Exit(0);
        }

        private void AppliquerFiltres()
        {
            string query = search.Text.Trim().ToLower();

            flowLayoutPanelCovers.SuspendLayout();
            foreach (Control ctrl in flowLayoutPanelCovers.Controls)
            {
                if (ctrl is PictureBox picBox)
                {
                    string titre = picBox.Tag as string ?? "";
                    string cheminFichier = picBox.AccessibleDescription ?? "";

                    bool correspondTexte = titre.ToLower().Contains(query);

                    bool correspondExtension = filtreExtension switch
                    {
                        "cbz" => cheminFichier.EndsWith(".cbz", StringComparison.OrdinalIgnoreCase),
                        "cbr" => cheminFichier.EndsWith(".cbr", StringComparison.OrdinalIgnoreCase),
                        "pdf" => cheminFichier.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase),
                        "zip" => cheminFichier.EndsWith(".zip", StringComparison.OrdinalIgnoreCase),
                        "rar" => cheminFichier.EndsWith(".rar", StringComparison.OrdinalIgnoreCase),
                        "7z" => cheminFichier.EndsWith(".7z", StringComparison.OrdinalIgnoreCase),
                        _ => true,
                    };

                    picBox.Visible = correspondTexte && correspondExtension;
                }
            }
            flowLayoutPanelCovers.ResumeLayout();
        }

        private void BtnClearCache_Click(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(cacheFolder))
                {
                    Directory.Delete(cacheFolder, true);
                    MessageBox.Show("Le cache a été nettoyé.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du nettoyage du cache : " + ex.Message);
            }
        }

        private async Task ChargerFichiersDossier(string dossier)
        {
            fichiersDansDossier = Directory.GetFiles(dossier, "*.*")
                .Where(f =>
                    f.EndsWith(".cbz", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".cbr", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".rar", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".7z", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();

            fichiersDansDossier.Sort(StringComparer.OrdinalIgnoreCase);

            Invoke(new Action(() =>
            {
                lblCount.Text = $"Fichiers trouvés : {fichiersDansDossier.Count}";
                flowLayoutPanelCovers.Controls.Clear();
            }));

            await Task.Run(() =>
            {
                foreach (var fichier in fichiersDansDossier)
                {
                    string imagePath = ExtrairePremiereImageFichier(fichier);

                    if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                        continue;

                    try
                    {
                        using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                        Image cover = Image.FromStream(fs);
                        Bitmap resizedCover = new Bitmap(cover, new Size(120, 180));

                        Invoke(new Action(() =>
                        {
                            // Évite doublons dans le flowLayoutPanel
                            if (flowLayoutPanelCovers.Controls
                                .OfType<PictureBox>()
                                .Any(pb => pb.AccessibleDescription == fichier))
                            {
                                return;
                            }

                            PictureBox picBox = new PictureBox
                            {
                                Size = new Size(120, 180),
                                Image = resizedCover,
                                SizeMode = PictureBoxSizeMode.Zoom,
                                Margin = new Padding(10),
                                Cursor = Cursors.Hand,
                                Tag = Path.GetFileNameWithoutExtension(fichier),
                                AccessibleDescription = fichier
                            };

                            new ToolTip().SetToolTip(picBox, picBox.Tag.ToString());

                            picBox.Click += (s, ev) =>
                            {
                                FormLecteur lecteur = new FormLecteur(fichier);
                                lecteur.Show();
                            };

                            // ** Association menu contextuel suppression **
                            picBox.ContextMenuStrip = contextMenuDelete;
                            picBox.MouseDown += (s, e) =>
                            {
                                if (e.Button == MouseButtons.Right)
                                {
                                    currentPictureBox = (PictureBox)s;
                                    contextMenuDelete.Show(picBox, e.Location);
                                }
                            };

                            flowLayoutPanelCovers.Controls.Add(picBox);
                        }));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Erreur image : " + ex.Message);
                    }
                }

                Invoke(new Action(() => AppliquerFiltres()));
            });
        }

        private async void btnLoadFolder_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Sélectionnez un dossier contenant des fichiers";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string dossier = folderDialog.SelectedPath;
                    dossierSurveille = dossier;

                    if (dossierWatcher != null)
                    {
                        dossierWatcher.EnableRaisingEvents = false;
                        dossierWatcher.Created -= OnDossierChanged;
                        dossierWatcher.Deleted -= OnDossierChanged;
                        dossierWatcher.Renamed -= OnDossierRenamed;
                        dossierWatcher.Changed -= OnDossierChanged;
                        dossierWatcher.Dispose();
                        dossierWatcher = null;
                    }

                    dossierWatcher = new FileSystemWatcher(dossierSurveille)
                    {
                        NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime,
                        IncludeSubdirectories = false,
                        Filter = "*.*",
                        EnableRaisingEvents = true
                    };

                    dossierWatcher.Created += OnDossierChanged;
                    dossierWatcher.Deleted += OnDossierChanged;
                    dossierWatcher.Renamed += OnDossierRenamed;
                    dossierWatcher.Changed += OnDossierChanged;

                    await ChargerFichiersDossier(dossier);
                }
            }
        }

        private void OnDossierChanged(object sender, FileSystemEventArgs e)
        {
            var now = DateTime.Now;

            // Évite de recharger plusieurs fois si trop rapproché
            if ((now - lastUpdate) < debounceDelay)
                return;

            lastUpdate = now;

            // Attend un peu avant de recharger (le fichier peut être encore en cours d’écriture)
            Task.Delay(500).ContinueWith(_ =>
            {
                try
                {
                    if (dossierSurveille != null)
                    {
                        Invoke(new Action(async () =>
                        {
                            // Nous allons vérifier si le fichier existe toujours avant de recharger.
                            // Ceci évite des recharges inutiles après une suppression manuelle.
                            if (e.ChangeType == WatcherChangeTypes.Deleted)
                            {
                                // Si le fichier supprimé est l'un des fichiers que nous affichons,
                                // nous pouvons l'enlever directement de notre liste et de l'UI.
                                string cheminFichierSupprime = e.FullPath;
                                var picBoxToRemove = flowLayoutPanelCovers.Controls
                                    .OfType<PictureBox>()
                                    .FirstOrDefault(pb => pb.AccessibleDescription == cheminFichierSupprime);

                                if (picBoxToRemove != null)
                                {
                                    fichiersDansDossier.Remove(cheminFichierSupprime);
                                    flowLayoutPanelCovers.Controls.Remove(picBoxToRemove);
                                    picBoxToRemove.Dispose();
                                    lblCount.Text = $"Fichiers trouvés : {fichiersDansDossier.Count}";
                                }
                            }
                            else
                            {
                                await ChargerFichiersDossier(dossierSurveille);
                            }
                        }));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur OnDossierChanged : " + ex.Message);
                }
            });
        }

        private void OnDossierRenamed(object sender, RenamedEventArgs e)
        {
            OnDossierChanged(sender, e);
        }

        private string ExtrairePremiereImageFichier(string cheminFichier)
        {
            string extension = Path.GetExtension(cheminFichier).ToLowerInvariant();

            return extension switch
            {
                ".cbz" => ExtrairePremiereImageCbz(cheminFichier),
                ".zip" => ExtrairePremiereImageCbz(cheminFichier),
                ".cbr" => ExtrairePremiereImageCbr(cheminFichier),
                ".rar" => ExtrairePremiereImageCbr(cheminFichier),
                ".7z" => ExtrairePremiereImage7z(cheminFichier),
                ".pdf" => ExtrairePremiereImagePdf(cheminFichier),
                _ => null,
            };
        }

        private string ExtrairePremiereImageCbz(string chemin)
        {
            try { Directory.CreateDirectory(cacheFolder); } catch { }

            var fi = new FileInfo(chemin);
            string cacheKey = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}";
            foreach (var c in Path.GetInvalidFileNameChars())
                cacheKey = cacheKey.Replace(c, '_');

            string cacheImagePath = Path.Combine(cacheFolder, cacheKey + ".jpg");

            if (File.Exists(cacheImagePath))
                return cacheImagePath;

            try
            {
                using (ZipArchive archive = ZipFile.OpenRead(chemin))
                {
                    var entry = archive.Entries
                        .Where(e => e.Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                 || e.Name.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                 || e.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(e => ExtractNumericOrder(e.FullName))
                        .ThenBy(e => e.FullName)
                        .FirstOrDefault();

                    if (entry != null)
                    {
                        using (var entryStream = entry.Open())
                        using (var mem = new MemoryStream())
                        {
                            entryStream.CopyTo(mem);
                            mem.Position = 0;
                            using (var image = Image.FromStream(mem))
                            {
                                image.Save(cacheImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                                return cacheImagePath;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur extraction image CBZ/ZIP : " + ex.Message);
            }

            return null;
        }

        private string ExtrairePremiereImageCbr(string cheminRar)
        {
            try { Directory.CreateDirectory(cacheFolder); } catch { }

            var fi = new FileInfo(cheminRar);
            string cacheKey = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}";
            foreach (var c in Path.GetInvalidFileNameChars())
                cacheKey = cacheKey.Replace(c, '_');

            string cacheImagePath = Path.Combine(cacheFolder, cacheKey + ".jpg");

            if (File.Exists(cacheImagePath))
                return cacheImagePath;

            try
            {
                using (var archive = RarArchive.Open(cheminRar))
                {
                    var entry = archive.Entries
                        .Where(e => !e.IsDirectory &&
                                        (e.Key.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                         e.Key.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                         e.Key.EndsWith(".png", StringComparison.OrdinalIgnoreCase)))
                        .OrderBy(e => ExtractNumericOrder(e.Key))
                        .ThenBy(e => e.Key)
                        .FirstOrDefault();

                    if (entry != null)
                    {
                        using (var mem = new MemoryStream())
                        {
                            entry.WriteTo(mem);
                            mem.Position = 0;
                            using (var image = Image.FromStream(mem))
                            {
                                image.Save(cacheImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                                return cacheImagePath;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur extraction image RAR/CBR : " + ex.Message);
            }

            return null;
        }

        private string ExtrairePremiereImage7z(string chemin7z)
        {
            try { Directory.CreateDirectory(cacheFolder); } catch { }

            var fi = new FileInfo(chemin7z);
            string cacheKey = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}";
            foreach (var c in Path.GetInvalidFileNameChars())
                cacheKey = cacheKey.Replace(c, '_');

            string cacheImagePath = Path.Combine(cacheFolder, cacheKey + ".jpg");

            if (File.Exists(cacheImagePath))
                return cacheImagePath;

            try
            {
                using (var archive = SevenZipArchive.Open(chemin7z))
                {
                    var entry = archive.Entries
                        .Where(e => !e.IsDirectory &&
                                        (e.Key.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                         e.Key.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                         e.Key.EndsWith(".png", StringComparison.OrdinalIgnoreCase)))
                        .OrderBy(e => ExtractNumericOrder(e.Key))
                        .ThenBy(e => e.Key)
                        .FirstOrDefault();

                    if (entry != null)
                    {
                        using (var mem = new MemoryStream())
                        {
                            entry.WriteTo(mem);
                            mem.Position = 0;
                            using (var image = Image.FromStream(mem))
                            {
                                image.Save(cacheImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                                return cacheImagePath;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur extraction image 7Z : " + ex.Message);
            }

            return null;
        }

        private string ExtrairePremiereImagePdf(string cheminPdf)
        {
            try
            {
                Directory.CreateDirectory(cacheFolder);

                var fi = new FileInfo(cheminPdf);
                string cacheKey = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}";
                foreach (var c in Path.GetInvalidFileNameChars())
                    cacheKey = cacheKey.Replace(c, '_');

                string cacheImagePath = Path.Combine(cacheFolder, cacheKey + ".jpg");

                if (File.Exists(cacheImagePath))
                    return cacheImagePath;

                using (var document = PdfDocument.Load(cheminPdf))
                {
                    using (var image = document.Render(0, 300, 300, true))
                    {
                        image.Save(cacheImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        return cacheImagePath;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur extraction image PDF : " + ex.Message);
                return null;
            }
        }

        private int ExtractNumericOrder(string filename)
        {
            string name = Path.GetFileNameWithoutExtension(filename);
            var match = Regex.Match(name, @"\d+");
            return match.Success ? int.Parse(match.Value) : int.MaxValue;
        }

        // ** Nouvelle méthode pour suppression fichier **
        private void DeleteItem_Click(object sender, EventArgs e)
        {
            if (currentPictureBox == null)
                return;

            string fichierASupprimer = currentPictureBox.AccessibleDescription;

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer ce fichier ?\n{Path.GetFileName(fichierASupprimer)}",
                "Confirmation suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (File.Exists(fichierASupprimer))
                    {
                        File.Delete(fichierASupprimer);

       
                        flowLayoutPanelCovers.Controls.Remove(currentPictureBox);
                        currentPictureBox.Dispose();

                        // Supprime le chemin du fichier de la liste interne
                        fichiersDansDossier.Remove(fichierASupprimer);
                        lblCount.Text = $"Fichiers trouvés : {fichiersDansDossier.Count}";

                        MessageBox.Show("Fichier supprimé avec succès.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Le fichier n'existe plus.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // L'objet n'existe plus, on le retire quand même de l'interface
                        flowLayoutPanelCovers.Controls.Remove(currentPictureBox);
                        currentPictureBox.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
