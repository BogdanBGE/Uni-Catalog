namespace Catalog.Forms
{
    partial class Adauga_Nota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adauga_Nota));
            addnota_button = new Button();
            txtData = new DateTimePicker();
            comboStudent = new ComboBox();
            comboDisciplina = new ComboBox();
            numericNota = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericNota).BeginInit();
            SuspendLayout();
            // 
            // addnota_button
            // 
            addnota_button.BackColor = Color.Orange;
            addnota_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            addnota_button.FlatAppearance.BorderSize = 3;
            addnota_button.FlatStyle = FlatStyle.Flat;
            addnota_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addnota_button.ForeColor = Color.White;
            addnota_button.Location = new Point(183, 389);
            addnota_button.Name = "addnota_button";
            addnota_button.Size = new Size(181, 45);
            addnota_button.TabIndex = 7;
            addnota_button.Text = "Adaugă";
            addnota_button.UseVisualStyleBackColor = false;
            addnota_button.Click += addnota_button_Click;
            // 
            // txtData
            // 
            txtData.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtData.Location = new Point(64, 303);
            txtData.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            txtData.Name = "txtData";
            txtData.Size = new Size(422, 35);
            txtData.TabIndex = 12;
            // 
            // comboStudent
            // 
            comboStudent.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboStudent.FormattingEnabled = true;
            comboStudent.Location = new Point(64, 66);
            comboStudent.Name = "comboStudent";
            comboStudent.Size = new Size(422, 35);
            comboStudent.TabIndex = 13;
            comboStudent.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboDisciplina
            // 
            comboDisciplina.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboDisciplina.FormattingEnabled = true;
            comboDisciplina.Location = new Point(64, 140);
            comboDisciplina.Name = "comboDisciplina";
            comboDisciplina.Size = new Size(422, 35);
            comboDisciplina.TabIndex = 14;
            // 
            // numericNota
            // 
            numericNota.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericNota.Location = new Point(240, 228);
            numericNota.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericNota.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericNota.Name = "numericNota";
            numericNota.Size = new Size(77, 35);
            numericNota.TabIndex = 15;
            numericNota.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericNota.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // Adauga_Nota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(550, 461);
            Controls.Add(numericNota);
            Controls.Add(comboDisciplina);
            Controls.Add(comboStudent);
            Controls.Add(txtData);
            Controls.Add(addnota_button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adauga_Nota";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adauga nota";
            Load += Adauga_nota_Load;
            ((System.ComponentModel.ISupportInitialize)numericNota).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button addnota_button;
        private DateTimePicker txtData;
        private ComboBox comboStudent;
        private ComboBox comboDisciplina;
        private NumericUpDown numericNota;
    }
}