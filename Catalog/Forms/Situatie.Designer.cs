namespace Catalog.Forms
{
    partial class Situatie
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Situatie));
            comboBoxTipAfisare = new ComboBox();
            comboBoxSelectie = new ComboBox();
            labelTipAfisare = new Label();
            labelSelectie = new Label();
            btnAfiseaza = new Button();
            dataGridViewSituatie = new DataGridView();
            labelPromovat = new Label();
            labelNepromovat = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSituatie).BeginInit();
            SuspendLayout();
            // 
            // comboBoxTipAfisare
            // 
            comboBoxTipAfisare.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxTipAfisare.FormattingEnabled = true;
            comboBoxTipAfisare.Location = new Point(67, 69);
            comboBoxTipAfisare.Name = "comboBoxTipAfisare";
            comboBoxTipAfisare.Size = new Size(485, 35);
            comboBoxTipAfisare.TabIndex = 0;
            comboBoxTipAfisare.SelectedIndexChanged += comboBoxTipAfisare_SelectedIndexChanged;
            // 
            // comboBoxSelectie
            // 
            comboBoxSelectie.Font = new Font("UT Sans", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxSelectie.FormattingEnabled = true;
            comboBoxSelectie.Location = new Point(636, 69);
            comboBoxSelectie.Name = "comboBoxSelectie";
            comboBoxSelectie.Size = new Size(485, 35);
            comboBoxSelectie.TabIndex = 1;
            // 
            // labelTipAfisare
            // 
            labelTipAfisare.AutoSize = true;
            labelTipAfisare.Font = new Font("UT Sans Medium", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTipAfisare.Location = new Point(67, 36);
            labelTipAfisare.Name = "labelTipAfisare";
            labelTipAfisare.Size = new Size(196, 30);
            labelTipAfisare.TabIndex = 2;
            labelTipAfisare.Text = "Alege tipul de afișare:";
            // 
            // labelSelectie
            // 
            labelSelectie.AutoSize = true;
            labelSelectie.Font = new Font("UT Sans Medium", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSelectie.Location = new Point(636, 36);
            labelSelectie.Name = "labelSelectie";
            labelSelectie.Size = new Size(190, 30);
            labelSelectie.TabIndex = 3;
            labelSelectie.Text = "Selectează entitatea:";
            // 
            // btnAfiseaza
            // 
            btnAfiseaza.BackColor = Color.Orange;
            btnAfiseaza.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnAfiseaza.FlatAppearance.BorderSize = 3;
            btnAfiseaza.FlatStyle = FlatStyle.Flat;
            btnAfiseaza.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAfiseaza.ForeColor = Color.White;
            btnAfiseaza.Location = new Point(514, 134);
            btnAfiseaza.Name = "btnAfiseaza";
            btnAfiseaza.Size = new Size(181, 45);
            btnAfiseaza.TabIndex = 8;
            btnAfiseaza.Text = "Afișează";
            btnAfiseaza.UseVisualStyleBackColor = false;
            btnAfiseaza.Click += btnAfiseaza_Click;
            // 
            // dataGridViewSituatie
            // 
            dataGridViewSituatie.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSituatie.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSituatie.Location = new Point(64, 255);
            dataGridViewSituatie.Name = "dataGridViewSituatie";
            dataGridViewSituatie.RowHeadersWidth = 51;
            dataGridViewSituatie.Size = new Size(1057, 227);
            dataGridViewSituatie.TabIndex = 9;
            dataGridViewSituatie.CellContentClick += dataGridViewSituatie_CellContentClick;
            // 
            // labelPromovat
            // 
            labelPromovat.AutoSize = true;
            labelPromovat.Font = new Font("UT Sans Medium", 13.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPromovat.ForeColor = Color.Black;
            labelPromovat.Location = new Point(286, 217);
            labelPromovat.Name = "labelPromovat";
            labelPromovat.Size = new Size(208, 35);
            labelPromovat.TabIndex = 10;
            labelPromovat.Text = "Studenți promovați:";
            // 
            // labelNepromovat
            // 
            labelNepromovat.AutoSize = true;
            labelNepromovat.Font = new Font("UT Sans Medium", 13.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNepromovat.Location = new Point(691, 217);
            labelNepromovat.Name = "labelNepromovat";
            labelNepromovat.Size = new Size(233, 35);
            labelNepromovat.TabIndex = 11;
            labelNepromovat.Text = "Studenți nepromovați:";
            // 
            // Situatie
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(1201, 532);
            Controls.Add(labelNepromovat);
            Controls.Add(labelPromovat);
            Controls.Add(dataGridViewSituatie);
            Controls.Add(btnAfiseaza);
            Controls.Add(labelSelectie);
            Controls.Add(labelTipAfisare);
            Controls.Add(comboBoxSelectie);
            Controls.Add(comboBoxTipAfisare);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Situatie";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Situatie";
            Load += SituatieForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSituatie).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxTipAfisare;
        private ComboBox comboBoxSelectie;
        private Label labelTipAfisare;
        private Label labelSelectie;
        private Button btnAfiseaza;
        private DataGridView dataGridViewSituatie;
        private Label labelPromovat;
        private Label labelNepromovat;
    }
}