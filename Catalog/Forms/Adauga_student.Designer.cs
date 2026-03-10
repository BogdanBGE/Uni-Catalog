namespace Catalog.Forms
{
    partial class Adauga_student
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adauga_student));
            txtNume = new TextBox();
            txtEmail = new TextBox();
            txtGrupa = new TextBox();
            txtPrenume = new TextBox();
            addstd_button = new Button();
            SuspendLayout();
            // 
            // txtNume
            // 
            txtNume.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNume.Location = new Point(97, 70);
            txtNume.Name = "txtNume";
            txtNume.PlaceholderText = "Nume";
            txtNume.Size = new Size(351, 35);
            txtNume.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(97, 245);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(351, 35);
            txtEmail.TabIndex = 1;
            // 
            // txtGrupa
            // 
            txtGrupa.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGrupa.Location = new Point(97, 332);
            txtGrupa.Name = "txtGrupa";
            txtGrupa.PlaceholderText = "Grupa";
            txtGrupa.Size = new Size(351, 35);
            txtGrupa.TabIndex = 2;
            // 
            // txtPrenume
            // 
            txtPrenume.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrenume.Location = new Point(97, 156);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.PlaceholderText = "Prenume";
            txtPrenume.Size = new Size(351, 35);
            txtPrenume.TabIndex = 3;
            // 
            // addstd_button
            // 
            addstd_button.BackColor = Color.Orange;
            addstd_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            addstd_button.FlatAppearance.BorderSize = 3;
            addstd_button.FlatStyle = FlatStyle.Flat;
            addstd_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addstd_button.ForeColor = Color.White;
            addstd_button.Location = new Point(183, 391);
            addstd_button.Name = "addstd_button";
            addstd_button.Size = new Size(181, 45);
            addstd_button.TabIndex = 5;
            addstd_button.Text = "Adaugă";
            addstd_button.UseVisualStyleBackColor = false;
            addstd_button.Click += addstd_button_Click;
            // 
            // Adauga_student
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(550, 461);
            Controls.Add(addstd_button);
            Controls.Add(txtPrenume);
            Controls.Add(txtGrupa);
            Controls.Add(txtEmail);
            Controls.Add(txtNume);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adauga_student";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adauga student";
            Load += Adauga_student_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNume;
        private TextBox txtEmail;
        private TextBox txtGrupa;
        private TextBox txtPrenume;
        private Button addstd_button;
    }
}