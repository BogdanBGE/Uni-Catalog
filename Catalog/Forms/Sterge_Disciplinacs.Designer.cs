namespace Catalog.Forms
{
    partial class Sterge_Disciplinacs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sterge_Disciplinacs));
            comboBoxDisciplina = new ComboBox();
            deldisciplina_button = new Button();
            SuspendLayout();
            // 
            // comboBoxDisciplina
            // 
            comboBoxDisciplina.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxDisciplina.FormattingEnabled = true;
            comboBoxDisciplina.Location = new Point(37, 56);
            comboBoxDisciplina.Name = "comboBoxDisciplina";
            comboBoxDisciplina.Size = new Size(483, 35);
            comboBoxDisciplina.TabIndex = 0;
            // 
            // deldisciplina_button
            // 
            deldisciplina_button.BackColor = Color.Orange;
            deldisciplina_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            deldisciplina_button.FlatAppearance.BorderSize = 3;
            deldisciplina_button.FlatStyle = FlatStyle.Flat;
            deldisciplina_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deldisciplina_button.ForeColor = Color.White;
            deldisciplina_button.Location = new Point(191, 168);
            deldisciplina_button.Name = "deldisciplina_button";
            deldisciplina_button.Size = new Size(181, 45);
            deldisciplina_button.TabIndex = 7;
            deldisciplina_button.Text = "Șterge";
            deldisciplina_button.UseVisualStyleBackColor = false;
            deldisciplina_button.Click += deldisciplina_button_Click;
            // 
            // Sterge_Disciplinacs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(559, 239);
            Controls.Add(deldisciplina_button);
            Controls.Add(comboBoxDisciplina);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Sterge_Disciplinacs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sterge Disciplina";
            Load += Sterge_Disciplnacs_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBoxDisciplina;
        private Button deldisciplina_button;
    }
}