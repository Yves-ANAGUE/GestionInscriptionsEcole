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
    public partial class FormListerEtudiants : Form
    {
        private Form1 mainForm;
        public FormListerEtudiants(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
            LoadEtudiants();
        }
        private void LoadEtudiants()
        {
            dataGridViewEtudiants.DataSource = mainForm.GetEtudiants(); // Assurez-vous d'avoir une méthode GetEtudiants dans Form1
        }

    }
}
