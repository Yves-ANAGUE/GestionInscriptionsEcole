namespace GestionInscriptionsEcole
{
    partial class FormListerVersements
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
            this.dataGridViewVersements = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVersements)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewVersements
            // 
            this.dataGridViewVersements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVersements.Location = new System.Drawing.Point(36, 83);
            this.dataGridViewVersements.Name = "dataGridViewVersements";
            this.dataGridViewVersements.RowHeadersWidth = 62;
            this.dataGridViewVersements.RowTemplate.Height = 28;
            this.dataGridViewVersements.Size = new System.Drawing.Size(734, 339);
            this.dataGridViewVersements.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(36, 23);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(501, 26);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "Liste Des Versements Effectués";
            // 
            // FormListerVersements
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridViewVersements);
            this.Name = "FormListerVersements";
            this.Text = "FormListerVersements";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVersements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewVersements;
        private System.Windows.Forms.TextBox textBox1;
    }
}