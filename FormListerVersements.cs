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
    public partial class FormListerVersements : Form
    {
        private Form1 mainForm;
        public FormListerVersements(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
            LoadVersements();
        }
        private void LoadVersements()
        {
            dataGridViewVersements.DataSource = mainForm.GetVersements(); // Assurez-vous d'avoir une méthode GetVersements dans Form1
        }
    }
}
