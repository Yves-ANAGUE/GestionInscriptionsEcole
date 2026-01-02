using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionInscriptionsEcole.Form1;
using Org.BouncyCastle.Tls;

namespace GestionInscriptionsEcole
{
    public partial class FormNouveauVersement : Form
    {
        private Form1 mainForm;


        public FormNouveauVersement(Form1 form)
        {
            InitializeComponent();
            mainForm = form;

        }

      

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            var versement = new GestionInscriptionsEcole.Form1.Verssement
            {
                MatriculeEtudiant = textBoxMatricule.Text,
                Montant = decimal.Parse(textBoxMontant.Text),
                DateVersement = DateTime.Now,
                NumeroVersement = GenerateNumeroVersement(),
               

            };
            mainForm.AjouterVersement(versement);// Ajoutez le versement à la liste
            
            GeneratePDF(versement); // Générez le PDF pour le versement

            this.Close(); // Fermez le formulaire
            
        }
        private void GeneratePDF(Verssement versement)
        {
            using (Document doc = new Document())
            {
                string filePath = $"versement_{versement.NumeroVersement}.pdf";
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                doc.Add(new Paragraph("Bonjour/ Bonsoir cher parent,"));
                doc.Add(new Paragraph("Détails du Versement"));
                doc.Add(new Paragraph("Matricule Étudiant: " + versement.MatriculeEtudiant));
                doc.Add(new Paragraph("Montant: " + versement.Montant));
                doc.Add(new Paragraph("Date du Versement: " + versement.DateVersement.ToString("d")));
                doc.Add(new Paragraph("Numéro de Versement: " + versement.NumeroVersement));
                doc.Add(new Paragraph("Nous vous remercions pour votre confiance!"));

                doc.Close();
            }
        }
        private string GenerateNumeroVersement()
        {
            return "V" + DateTime.Now.Ticks.ToString();
        }
    


    }
}
