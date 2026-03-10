namespace Catalog.Forms
{
    partial class Sterge_student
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sterge_student));
            delstudent_button = new Button();
            comboBoxStudent = new ComboBox();
            SuspendLayout();
            // 
            // delstudent_button
            // 
            delstudent_button.BackColor = Color.Orange;
            delstudent_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            delstudent_button.FlatAppearance.BorderSize = 3;
            delstudent_button.FlatStyle = FlatStyle.Flat;
            delstudent_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delstudent_button.ForeColor = Color.White;
            delstudent_button.Location = new Point(194, 166);
            delstudent_button.Name = "delstudent_button";
            delstudent_button.Size = new Size(181, 45);
            delstudent_button.TabIndex = 6;
            delstudent_button.Text = "Șterge";
            delstudent_button.UseVisualStyleBackColor = false;
            delstudent_button.Click += delstudent_button_Click;
            // 
            // comboBoxStudent
            // 
            comboBoxStudent.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxStudent.FormattingEnabled = true;
            comboBoxStudent.Location = new Point(43, 61);
            comboBoxStudent.Name = "comboBoxStudent";
            comboBoxStudent.Size = new Size(483, 35);
            comboBoxStudent.TabIndex = 7;
            // 
            // Sterge_student
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(559, 239);
            Controls.Add(comboBoxStudent);
            Controls.Add(delstudent_button);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Sterge_student";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sterge student";
            Load += Sterge_student_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button delstudent_button;
        private ComboBox comboBoxStudent;
    }
}