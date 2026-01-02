using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionInscriptionsEcole
{
    public partial class FormNouveauEtudiant : Form
    {
        private Form1 mainForm;
        public FormNouveauEtudiant(Form1 form)
        {
            InitializeComponent();
            mainForm = form;

            // Remplir la liste déroulante des niveaux
            comboBoxNiveau.Items.AddRange(new string[] { "L1", "L2", "L3" });
        }

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            var nouvelEtudiant = new GestionInscriptionsEcole.Form1.Etudiant
            {
                Nom = textBoxNom.Text,
                Prenom = textBoxPrenom.Text,
                Email = textBoxEmail.Text,
                Niveau = comboBoxNiveau.SelectedItem.ToString(),
                NomParent = textBoxNomParent.Text,
                EmailParent = textBoxEmailParent.Text,
                Matricule = GenerateMatricule(comboBoxNiveau.SelectedItem.ToString()),
                Statut = CalculateStatut(1750000), // Reste de la pension initialisé à 1750000 pour le moment
                RestePension = decimal.Parse(textBoxRestePension.Text),
                DateInscription = DateTime.Now
            };

            mainForm.AjouterEtudiant(nouvelEtudiant);
            this.Close();

        }

        // Dictionnaire pour stocker le nombre d'étudiants par niveau
        private static Dictionary<string, int> matriculeCount = new Dictionary<string, int>
{
    { "L1", 0 },
    { "L2", 0 },
    { "L3", 0 }
};

        private string GenerateMatricule(string niveau)
        {
            // Récupérer les deux derniers chiffres de l'année en cours
            string annee = DateTime.Now.Year.ToString().Substring(2, 2);

            // Convertir le niveau en lettre
            string lettreNiveau = niveau == "L1" ? "B1" : niveau == "L2" ? "B2" : "B3";

            // Incrémenter le compteur pour le niveau choisi
            matriculeCount[niveau]++;

            // Générer le numéro séquentiel avec un remplissage à gauche pour avoir 4 chiffres
            string numeroSequential = matriculeCount[niveau].ToString("D4");

            // Construire le matricule
            return $"{annee}{lettreNiveau}{numeroSequential}";
        }
        private string CalculateStatut(decimal restePension)
        {
            if (restePension > (0.5m * decimal.Parse(textBoxRestePension.Text)))
                return "Insolvable";
            else if (restePension > 0)
                return "En cours";
            else
                return "Solvable";
        }

    }
}
