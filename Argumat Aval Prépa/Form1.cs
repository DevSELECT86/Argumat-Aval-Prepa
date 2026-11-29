using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Argumat_Aval_Prépa
{
    public partial class Form1 : Form
    {
        string cheminComplet;
        string nomDossier;
        string pathes;
        int nombredefichiersdéplacés;

        public Form1()
        {
            InitializeComponent();
            pathes = BiblioAdresse.Text;
        }

        private void ouvrirdossier_Click(object sender, EventArgs e)
        {
            nombredefichiersdéplacés = 0;

            using (FolderBrowserDialog folder = new FolderBrowserDialog())
            {
                if (!string.IsNullOrEmpty(cheminComplet) && Directory.Exists(cheminComplet))
                {
                    folder.SelectedPath = cheminComplet;
                }

                if (folder.ShowDialog() == DialogResult.OK)
                {
                    infodossier.ForeColor = Color.Green;
                    cheminComplet = folder.SelectedPath;
                    nomDossier = new DirectoryInfo(cheminComplet).Name;
                    infodossier.Text = nomDossier;
                    dispatcher.Enabled = true;
                }
            }
        }

        private void dispatcher_Click(object sender, EventArgs e)
        {
            pathes = BiblioAdresse.Text;
            string[] fichiers = Directory.GetFiles(cheminComplet, "*", SearchOption.AllDirectories);
            nombredefichiersdéplacés = 0;

            foreach (string fichier in fichiers)
            {
                nombredefichiersdéplacés++;
                string nomFichier = Path.GetFileName(fichier);
                string prefixe = nomFichier.Length >= 6 ? nomFichier.Substring(0, 6) : "Autres";
                string sousDossier = Path.Combine(pathes, prefixe);
                Directory.CreateDirectory(sousDossier);
                string cheminDestination = Path.Combine(sousDossier, nomFichier);
                File.Copy(fichier, cheminDestination, true);
            }

            Info.ForeColor = Color.Green;
            Info.Text = "Nombre de fichiers déplacés : " + nombredefichiersdéplacés;
        }

        // Événements inutilisés
        private void label2_Click(object sender, EventArgs e) { }
        private void infodossier_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
    }
}
