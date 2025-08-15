using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PdfiumViewer;

namespace lect_cbz
{
    public partial class FormLecteur : Form
    {
        private readonly string cheminFichier;
        private List<string> imagesExtracted = new List<string>();
        private int currentIndex = 0;
        private int totalPages = 0;
        private readonly string cacheFolder = Path.Combine(Path.GetTempPath(), "lect_cbz_cache");

        public FormLecteur(string cheminFichier)
        {
            InitializeComponent();
            this.cheminFichier = cheminFichier;
            this.Resize += FormLecteur_Resize; // ✅ gestion du centrage du loader
        }

        private async void FormLecteur_Load(object sender, EventArgs e)
        {
            try
            {
                lblLoading.Visible = true;
                lblLoading.BringToFront();
                FormLecteur_Resize(null, null); // centrer au démarrage
                await Task.Delay(100); // permettre à l’UI de se redessiner

                if (cheminFichier.EndsWith(".cbz", StringComparison.OrdinalIgnoreCase))
                {
                    await ExtractImagesFromCbzAsync();
                }
                else if (cheminFichier.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    ExtractImagesFromPdf();
                }
                else
                {
                    MessageBox.Show("Format non supporté.");
                    Close();
                    return;
                }

                if (imagesExtracted.Count == 0)
                {
                    MessageBox.Show("Aucune image trouvée dans le fichier.");
                    Close();
                    return;
                }

                totalPages = imagesExtracted.Count;
                currentIndex = 0;
                DisplayImageAt(currentIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
                Close();
            }
            finally
            {
                lblLoading.Visible = false;
            }
        }

        private async Task ExtractImagesFromCbzAsync()
        {
            imagesExtracted.Clear();
            Directory.CreateDirectory(cacheFolder);

            await Task.Run(() =>
            {
                using (ZipArchive archive = ZipFile.OpenRead(cheminFichier))
                {
                    var entries = archive.Entries
                        .Where(e => e.Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                 || e.Name.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                 || e.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(e => ExtractNumericOrder(e.FullName))
                        .ThenBy(e => e.FullName)
                        .ToList();

                    foreach (var entry in entries)
                    {
                        var fi = new FileInfo(cheminFichier);
                        string cacheKey = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}_{entry.FullName}";
                        foreach (var c in Path.GetInvalidFileNameChars())
                            cacheKey = cacheKey.Replace(c, '_');
                        string cacheImagePath = Path.Combine(cacheFolder, cacheKey);

                        if (!File.Exists(cacheImagePath))
                        {
                            using (var entryStream = entry.Open())
                            using (var fs = new FileStream(cacheImagePath, FileMode.Create, FileAccess.Write))
                            {
                                entryStream.CopyTo(fs);
                            }
                        }

                        imagesExtracted.Add(cacheImagePath);
                    }
                }
            });
        }

        private void ExtractImagesFromPdf()
        {
            imagesExtracted.Clear();
            Directory.CreateDirectory(cacheFolder);

            var fi = new FileInfo(cheminFichier);
            string cacheKeyBase = $"{fi.FullName}_{fi.LastWriteTimeUtc.Ticks}_page";

            using (var document = PdfDocument.Load(cheminFichier))
            {
                for (int i = 0; i < document.PageCount; i++)
                {
                    string cacheImagePath = Path.Combine(cacheFolder, $"{cacheKeyBase}_{i}.jpg");
                    if (!File.Exists(cacheImagePath))
                    {
                        using (var image = document.Render(i, 300, 300, true))
                        {
                            image.Save(cacheImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
                    }
                    imagesExtracted.Add(cacheImagePath);
                }
            }
        }

        private int ExtractNumericOrder(string filename)
        {
            string name = Path.GetFileNameWithoutExtension(filename);
            var match = Regex.Match(name, @"\d+");
            return match.Success ? int.Parse(match.Value) : int.MaxValue;
        }

        private void DisplayImageAt(int index)
        {
            if (index < 0 || index >= imagesExtracted.Count) return;

            pictureBox.Image?.Dispose();
            pictureBox.Image = Image.FromFile(imagesExtracted[index]);

            lblPageInfo.Text = $"Page {index + 1} / {totalPages}";
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayImageAt(currentIndex);
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (currentIndex < totalPages - 1)
            {
                currentIndex++;
                DisplayImageAt(currentIndex);
            }
        }

        private void PanelTop_Resize(object sender, EventArgs e)
        {
            var panel = sender as Panel;

            btnPrecedent.Left = 10;
            btnPrecedent.Top = (panel.ClientSize.Height - btnPrecedent.Height) / 2;

            btnSuivant.Left = panel.ClientSize.Width - btnSuivant.Width - 10;
            btnSuivant.Top = (panel.ClientSize.Height - btnSuivant.Height) / 2;

            lblPageInfo.Left = (panel.ClientSize.Width - lblPageInfo.Width) / 2;
            lblPageInfo.Top = (panel.ClientSize.Height - lblPageInfo.Height) / 2;
        }

        // ✅ Méthode ajoutée pour centrer dynamiquement lblLoading
        private void FormLecteur_Resize(object sender, EventArgs e)
        {
            lblLoading.Left = (ClientSize.Width - lblLoading.Width) / 2;
            lblLoading.Top = (ClientSize.Height - lblLoading.Height) / 2;
        }
    }
}
