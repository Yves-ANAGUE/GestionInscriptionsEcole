using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml; // Assurez-vous d'avoir installé EPPlus
using iTextSharp.text; // Assurez-vous d'avoir installé iTextSharp
using iTextSharp.text.pdf;
using System.IO;
using System.IO.Packaging;

namespace GestionInscriptionsEcole
{
    public partial class Form1 : Form
    {
        private List<Etudiant> etudiants = new List<Etudiant>();
        private List<Verssement> versements = new List<Verssement>();
        private int etudiantCounter = 1;
        private int versementCounter = 1;

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            // Charger les données des fichiers Excel si nécessaire
            if (File.Exists("etudiants.xlsx"))
            {
                etudiants = LoadEtudiantsFromExcel();
            }
            if (File.Exists("versements.xlsx"))
            {
                versements = LoadVersementsFromExcel();
            }
        }

        private List<Etudiant> LoadEtudiantsFromExcel()
        {
            var list = new List<Etudiant>();
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(new FileInfo("etudiants.xlsx")))
            {
                var worksheet = package.Workbook.Worksheets[0];
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    list.Add(new Etudiant
                    {
                        Nom = worksheet.Cells[row, 1].Text,
                        Prenom = worksheet.Cells[row, 2].Text,
                        Email = worksheet.Cells[row, 3].Text,
                        Niveau = worksheet.Cells[row, 4].Text,
                        NomParent = worksheet.Cells[row, 5].Text,
                        EmailParent = worksheet.Cells[row, 6].Text,
                        Matricule = worksheet.Cells[row, 7].Text,
                        Statut = worksheet.Cells[row, 8].Text,
                        RestePension = decimal.Parse(worksheet.Cells[row, 9].Text),
                        DateInscription = DateTime.Parse(worksheet.Cells[row, 10].Text)
                    });
                }
            }
            return list;
        }
        private List<Verssement> LoadVersementsFromExcel()
        {
            var list = new List<Verssement>();
            using (var package = new ExcelPackage(new FileInfo("versements.xlsx")))
            {
                var worksheet = package.Workbook.Worksheets[0];
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    list.Add(new Verssement
                    {
                        MatriculeEtudiant = worksheet.Cells[row, 1].Text,
                        Montant = decimal.Parse(worksheet.Cells[row, 2].Text),
                        DateVersement = DateTime.Parse(worksheet.Cells[row, 3].Text),
                        NumeroVersement = worksheet.Cells[row, 4].Text
                    });
                }
            }
            return list;
        }

        private void nouveauEtudiantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formNouveauEtudiant = new FormNouveauEtudiant(this);
            formNouveauEtudiant.ShowDialog();
        }

        private void listerEtudiantsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formListerEtudiants = new FormListerEtudiants(this);
            formListerEtudiants.ShowDialog();
        }

        private void nouveauVersementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formNouveauVersement = new FormNouveauVersement(this);
            formNouveauVersement.ShowDialog();
        }

        private void listerVersementsToolStripMenuIte_Click(object sender, EventArgs e)
        {
            var formListerVersements = new FormListerVersements(this);
            formListerVersements.ShowDialog();
        }
        public void AjouterEtudiant(Etudiant etudiant)
        {
            etudiants.Add(etudiant);
            SaveEtudiantsToExcel();
        }

        public void AjouterVersement(Verssement versement)
        {
            versements.Add(versement);
            SaveVersementsToExcel();
        }

        private void SaveEtudiantsToExcel()
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Etudiants");
                worksheet.Cells[1, 1].Value = "Nom";
                worksheet.Cells[1, 2].Value = "Prénom";
                worksheet.Cells[1, 3].Value = "Email";
                worksheet.Cells[1, 4].Value = "Niveau";
                worksheet.Cells[1, 5].Value = "Nom du Parent";
                worksheet.Cells[1, 6].Value = "Email du Parent";
                worksheet.Cells[1, 7].Value = "Matricule";
                worksheet.Cells[1, 8].Value = "Statut";
                worksheet.Cells[1, 9].Value = "Reste Pension";
                worksheet.Cells[1, 10].Value = "Date Inscription";

                for (int i = 0; i < etudiants.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = etudiants[i].Nom;
                    worksheet.Cells[i + 2, 2].Value = etudiants[i].Prenom;
                    worksheet.Cells[i + 2, 3].Value = etudiants[i].Email;
                    worksheet.Cells[i + 2, 4].Value = etudiants[i].Niveau;
                    worksheet.Cells[i + 2, 5].Value = etudiants[i].NomParent;
                    worksheet.Cells[i + 2, 6].Value = etudiants[i].EmailParent;
                    worksheet.Cells[i + 2, 7].Value = etudiants[i].Matricule;
                    worksheet.Cells[i + 2, 8].Value = etudiants[i].Statut;
                    worksheet.Cells[i + 2, 9].Value = etudiants[i].RestePension;
                    worksheet.Cells[i + 2, 10].Value = etudiants[i].DateInscription.ToString("d");
                }
                File.WriteAllBytes("etudiants.xlsx", package.GetAsByteArray());
            }
        }
        private void SaveVersementsToExcel()
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Versements");
                worksheet.Cells[1, 1].Value = "Matricule Etudiant";
                worksheet.Cells[1, 2].Value = "Montant";
                worksheet.Cells[1, 3].Value = "Date Versement";
                worksheet.Cells[1, 4].Value = "Numéro Versement";

                for (int i = 0; i < versements.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = versements[i].MatriculeEtudiant;
                    worksheet.Cells[i + 2, 2].Value = versements[i].Montant;
                    worksheet.Cells[i + 2, 3].Value = versements[i].DateVersement.ToString("d");
                    worksheet.Cells[i + 2, 4].Value = versements[i].NumeroVersement;
                }
                File.WriteAllBytes("versements.xlsx", package.GetAsByteArray());
            }
           
        }
        // Classes pour Etudiant et Versement
        public class Etudiant
        {
            public string Nom { get; set; }
            public string Prenom { get; set; }
            public string Email { get; set; }
            public string Niveau { get; set; }
            public string NomParent { get; set; }
            public string EmailParent { get; set; }
            public string Matricule { get; set; }
            public string Statut { get; set; }
            public decimal RestePension { get; set; }
            public DateTime DateInscription { get; set; }
        }

        public class Verssement
        {
            public string MatriculeEtudiant { get; set; }
            public decimal Montant { get; set; }
            public DateTime DateVersement { get; set; }
            public string NumeroVersement { get; set; }
        }
        public List<Etudiant> GetEtudiants()
        {
            return etudiants;
        }

        public List<Verssement> GetVersements()
        {
            return versements;
        }
    }
}

