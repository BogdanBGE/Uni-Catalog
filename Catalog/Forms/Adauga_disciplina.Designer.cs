namespace Catalog.Forms
{
    partial class Adauga_disciplina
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adauga_disciplina));
            adddis_button = new Button();
            txtNume = new TextBox();
            txtAcronim = new TextBox();
            txtTip = new ComboBox();
            SuspendLayout();
            // 
            // adddis_button
            // 
            adddis_button.BackColor = Color.Orange;
            adddis_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            adddis_button.FlatAppearance.BorderSize = 3;
            adddis_button.FlatStyle = FlatStyle.Flat;
            adddis_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adddis_button.ForeColor = Color.White;
            adddis_button.Location = new Point(183, 378);
            adddis_button.Name = "adddis_button";
            adddis_button.Size = new Size(181, 45);
            adddis_button.TabIndex = 6;
            adddis_button.Text = "Adaugă";
            adddis_button.UseVisualStyleBackColor = false;
            adddis_button.Click += adddis_button_Click;
            // 
            // txtNume
            // 
            txtNume.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNume.Location = new Point(102, 67);
            txtNume.Name = "txtNume";
            txtNume.PlaceholderText = "Nume";
            txtNume.Size = new Size(351, 35);
            txtNume.TabIndex = 7;
            // 
            // txtAcronim
            // 
            txtAcronim.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAcronim.Location = new Point(102, 160);
            txtAcronim.Name = "txtAcronim";
            txtAcronim.PlaceholderText = "Acronim";
            txtAcronim.Size = new Size(351, 35);
            txtAcronim.TabIndex = 8;
            // 
            // txtTip
            // 
            txtTip.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTip.FormattingEnabled = true;
            txtTip.Items.AddRange(new object[] { "E", "C", "P" });
            txtTip.Location = new Point(102, 244);
            txtTip.Name = "txtTip";
            txtTip.Size = new Size(351, 35);
            txtTip.TabIndex = 10;
            txtTip.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Adauga_disciplina
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(550, 461);
            Controls.Add(txtTip);
            Controls.Add(txtAcronim);
            Controls.Add(txtNume);
            Controls.Add(adddis_button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adauga_disciplina";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adauga disciplina";
            Load += Adauga_disciplina_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button adddis_button;
        private TextBox txtNume;
        private TextBox txtAcronim;
        private ComboBox txtTip;
    }
}