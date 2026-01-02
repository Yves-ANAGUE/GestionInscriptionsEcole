namespace GestionInscriptionsEcole
{
    partial class FormListerEtudiants
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewEtudiants = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEtudiants)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEtudiants
            // 
            this.dataGridViewEtudiants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEtudiants.Location = new System.Drawing.Point(46, 95);
            this.dataGridViewEtudiants.Name = "dataGridViewEtudiants";
            this.dataGridViewEtudiants.RowHeadersWidth = 62;
            this.dataGridViewEtudiants.RowTemplate.Height = 28;
            this.dataGridViewEtudiants.Size = new System.Drawing.Size(722, 307);
            this.dataGridViewEtudiants.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(46, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(536, 26);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "Liste Des Etudiants Enrégistrés";
            // 
            // FormListerEtudiants
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridViewEtudiants);
            this.Name = "FormListerEtudiants";
            this.Text = "FormListerEtudiants";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEtudiants)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewEtudiants;
        private System.Windows.Forms.TextBox textBox1;
    }
}