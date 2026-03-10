namespace Catalog.Forms
{
    partial class Sterge_Nota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sterge_Nota));
            comboBoxNotaS = new ComboBox();
            delnota_button = new Button();
            comboBoxNotaD = new ComboBox();
            comboBoxNotaN = new ComboBox();
            SuspendLayout();
            // 
            // comboBoxNotaS
            // 
            comboBoxNotaS.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxNotaS.FormattingEnabled = true;
            comboBoxNotaS.Location = new Point(56, 41);
            comboBoxNotaS.Name = "comboBoxNotaS";
            comboBoxNotaS.Size = new Size(441, 35);
            comboBoxNotaS.TabIndex = 0;
            comboBoxNotaS.SelectedIndexChanged += comboBoxStudent_SelectedIndexChanged;
            // 
            // delnota_button
            // 
            delnota_button.BackColor = Color.Orange;
            delnota_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            delnota_button.FlatAppearance.BorderSize = 3;
            delnota_button.FlatStyle = FlatStyle.Flat;
            delnota_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delnota_button.ForeColor = Color.White;
            delnota_button.Location = new Point(187, 293);
            delnota_button.Name = "delnota_button";
            delnota_button.Size = new Size(181, 45);
            delnota_button.TabIndex = 7;
            delnota_button.Text = "Șterge";
            delnota_button.UseVisualStyleBackColor = false;
            delnota_button.Click += delnota_button_Click;
            // 
            // comboBoxNotaD
            // 
            comboBoxNotaD.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxNotaD.FormattingEnabled = true;
            comboBoxNotaD.Location = new Point(56, 117);
            comboBoxNotaD.Name = "comboBoxNotaD";
            comboBoxNotaD.Size = new Size(441, 35);
            comboBoxNotaD.TabIndex = 8;
            comboBoxNotaD.SelectedIndexChanged += comboBoxDisciplina_SelectedIndexChanged;
            // 
            // comboBoxNotaN
            // 
            comboBoxNotaN.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxNotaN.FormattingEnabled = true;
            comboBoxNotaN.Location = new Point(56, 195);
            comboBoxNotaN.Name = "comboBoxNotaN";
            comboBoxNotaN.Size = new Size(441, 35);
            comboBoxNotaN.TabIndex = 9;
            // 
            // Sterge_Nota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(549, 350);
            Controls.Add(comboBoxNotaN);
            Controls.Add(comboBoxNotaD);
            Controls.Add(delnota_button);
            Controls.Add(comboBoxNotaS);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Sterge_Nota";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sterge Nota";
            Load += Sterge_Nota_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBoxNotaS;
        private Button delnota_button;
        private ComboBox comboBoxNotaD;
        private ComboBox comboBoxNotaN;
    }
}