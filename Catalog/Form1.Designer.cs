namespace Catalog
{
    partial class Catalog
    {
       
        private System.ComponentModel.IContainer components = null;

       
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Catalog));
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            numeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            prenumeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            grupaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            studentBindingSource = new BindingSource(components);
            dataGridView2 = new DataGridView();
            idDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            numeDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            acronimDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tipEvaluareDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            disciplinaBindingSource = new BindingSource(components);
            dataGridView3 = new DataGridView();
            idDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            studentIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            studentNumeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            disciplinaIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            disciplinaNumeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            notaStudentDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataNotariiDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            notaBindingSource = new BindingSource(components);
            refresh_button = new Button();
            addstudent_button = new Button();
            delstudent_button = new Button();
            adddiscipline_button = new Button();
            deldiscipline_button = new Button();
            addnota_button = new Button();
            delnota_button = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            ModSbtn = new Button();
            ModDbtn = new Button();
            ModNbtn = new Button();
            CSVNbtn = new Button();
            button2 = new Button();
            CSVSbtn = new Button();
            CSVDbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)studentBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)disciplinaBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)notaBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, numeDataGridViewTextBoxColumn, prenumeDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, grupaDataGridViewTextBoxColumn });
            dataGridView1.DataSource = studentBindingSource;
            dataGridView1.GridColor = Color.Black;
            dataGridView1.Location = new Point(68, 95);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(975, 171);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.MinimumWidth = 6;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // numeDataGridViewTextBoxColumn
            // 
            numeDataGridViewTextBoxColumn.DataPropertyName = "Nume";
            numeDataGridViewTextBoxColumn.HeaderText = "Nume";
            numeDataGridViewTextBoxColumn.MinimumWidth = 6;
            numeDataGridViewTextBoxColumn.Name = "numeDataGridViewTextBoxColumn";
            // 
            // prenumeDataGridViewTextBoxColumn
            // 
            prenumeDataGridViewTextBoxColumn.DataPropertyName = "Prenume";
            prenumeDataGridViewTextBoxColumn.HeaderText = "Prenume";
            prenumeDataGridViewTextBoxColumn.MinimumWidth = 6;
            prenumeDataGridViewTextBoxColumn.Name = "prenumeDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // grupaDataGridViewTextBoxColumn
            // 
            grupaDataGridViewTextBoxColumn.DataPropertyName = "Grupa";
            grupaDataGridViewTextBoxColumn.HeaderText = "Grupa";
            grupaDataGridViewTextBoxColumn.MinimumWidth = 6;
            grupaDataGridViewTextBoxColumn.Name = "grupaDataGridViewTextBoxColumn";
            // 
            // studentBindingSource
            // 
            studentBindingSource.DataSource = typeof(Student);
            // 
            // dataGridView2
            // 
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn1, numeDataGridViewTextBoxColumn1, acronimDataGridViewTextBoxColumn, tipEvaluareDataGridViewTextBoxColumn });
            dataGridView2.DataSource = disciplinaBindingSource;
            dataGridView2.GridColor = Color.Black;
            dataGridView2.Location = new Point(68, 378);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(975, 172);
            dataGridView2.TabIndex = 1;
            // 
            // idDataGridViewTextBoxColumn1
            // 
            idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn1.HeaderText = "Id";
            idDataGridViewTextBoxColumn1.MinimumWidth = 6;
            idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            // 
            // numeDataGridViewTextBoxColumn1
            // 
            numeDataGridViewTextBoxColumn1.DataPropertyName = "Nume";
            numeDataGridViewTextBoxColumn1.HeaderText = "Nume";
            numeDataGridViewTextBoxColumn1.MinimumWidth = 6;
            numeDataGridViewTextBoxColumn1.Name = "numeDataGridViewTextBoxColumn1";
            // 
            // acronimDataGridViewTextBoxColumn
            // 
            acronimDataGridViewTextBoxColumn.DataPropertyName = "Acronim";
            acronimDataGridViewTextBoxColumn.HeaderText = "Acronim";
            acronimDataGridViewTextBoxColumn.MinimumWidth = 6;
            acronimDataGridViewTextBoxColumn.Name = "acronimDataGridViewTextBoxColumn";
            // 
            // tipEvaluareDataGridViewTextBoxColumn
            // 
            tipEvaluareDataGridViewTextBoxColumn.DataPropertyName = "Tip_Evaluare";
            tipEvaluareDataGridViewTextBoxColumn.HeaderText = "Tip Evaluare";
            tipEvaluareDataGridViewTextBoxColumn.MinimumWidth = 6;
            tipEvaluareDataGridViewTextBoxColumn.Name = "tipEvaluareDataGridViewTextBoxColumn";
            // 
            // disciplinaBindingSource
            // 
            disciplinaBindingSource.DataSource = typeof(Disciplina);
            // 
            // dataGridView3
            // 
            dataGridView3.AutoGenerateColumns = false;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn2, studentIdDataGridViewTextBoxColumn, studentNumeDataGridViewTextBoxColumn, disciplinaIdDataGridViewTextBoxColumn, disciplinaNumeDataGridViewTextBoxColumn, notaStudentDataGridViewTextBoxColumn, dataNotariiDataGridViewTextBoxColumn });
            dataGridView3.DataSource = notaBindingSource;
            dataGridView3.GridColor = Color.Black;
            dataGridView3.Location = new Point(68, 657);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(975, 168);
            dataGridView3.TabIndex = 2;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn2
            // 
            idDataGridViewTextBoxColumn2.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn2.HeaderText = "Id";
            idDataGridViewTextBoxColumn2.MinimumWidth = 6;
            idDataGridViewTextBoxColumn2.Name = "idDataGridViewTextBoxColumn2";
            // 
            // studentIdDataGridViewTextBoxColumn
            // 
            studentIdDataGridViewTextBoxColumn.DataPropertyName = "Student_Id";
            studentIdDataGridViewTextBoxColumn.HeaderText = "Student Id";
            studentIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            studentIdDataGridViewTextBoxColumn.Name = "studentIdDataGridViewTextBoxColumn";
            // 
            // studentNumeDataGridViewTextBoxColumn
            // 
            studentNumeDataGridViewTextBoxColumn.DataPropertyName = "Student_Nume";
            studentNumeDataGridViewTextBoxColumn.HeaderText = "Student Nume";
            studentNumeDataGridViewTextBoxColumn.MinimumWidth = 6;
            studentNumeDataGridViewTextBoxColumn.Name = "studentNumeDataGridViewTextBoxColumn";
            // 
            // disciplinaIdDataGridViewTextBoxColumn
            // 
            disciplinaIdDataGridViewTextBoxColumn.DataPropertyName = "Disciplina_Id";
            disciplinaIdDataGridViewTextBoxColumn.HeaderText = "Disciplina Id";
            disciplinaIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            disciplinaIdDataGridViewTextBoxColumn.Name = "disciplinaIdDataGridViewTextBoxColumn";
            // 
            // disciplinaNumeDataGridViewTextBoxColumn
            // 
            disciplinaNumeDataGridViewTextBoxColumn.DataPropertyName = "Disciplina_Nume";
            disciplinaNumeDataGridViewTextBoxColumn.HeaderText = "Disciplina Nume";
            disciplinaNumeDataGridViewTextBoxColumn.MinimumWidth = 6;
            disciplinaNumeDataGridViewTextBoxColumn.Name = "disciplinaNumeDataGridViewTextBoxColumn";
            // 
            // notaStudentDataGridViewTextBoxColumn
            // 
            notaStudentDataGridViewTextBoxColumn.DataPropertyName = "Nota_Student";
            notaStudentDataGridViewTextBoxColumn.HeaderText = "Nota Student";
            notaStudentDataGridViewTextBoxColumn.MinimumWidth = 6;
            notaStudentDataGridViewTextBoxColumn.Name = "notaStudentDataGridViewTextBoxColumn";
            // 
            // dataNotariiDataGridViewTextBoxColumn
            // 
            dataNotariiDataGridViewTextBoxColumn.DataPropertyName = "Data_Notarii";
            dataNotariiDataGridViewTextBoxColumn.HeaderText = "Data Notarii";
            dataNotariiDataGridViewTextBoxColumn.MinimumWidth = 6;
            dataNotariiDataGridViewTextBoxColumn.Name = "dataNotariiDataGridViewTextBoxColumn";
            // 
            // notaBindingSource
            // 
            notaBindingSource.DataSource = typeof(Nota);
            // 
            // refresh_button
            // 
            refresh_button.BackColor = Color.Orange;
            refresh_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            refresh_button.FlatAppearance.BorderSize = 3;
            refresh_button.FlatStyle = FlatStyle.Flat;
            refresh_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            refresh_button.ForeColor = Color.White;
            refresh_button.Location = new Point(440, 893);
            refresh_button.Name = "refresh_button";
            refresh_button.Size = new Size(181, 45);
            refresh_button.TabIndex = 3;
            refresh_button.Text = "Reîncarcă";
            refresh_button.UseVisualStyleBackColor = false;
            refresh_button.Click += refresh_button_Click;
            // 
            // addstudent_button
            // 
            addstudent_button.BackColor = Color.Orange;
            addstudent_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            addstudent_button.FlatAppearance.BorderSize = 3;
            addstudent_button.FlatStyle = FlatStyle.Flat;
            addstudent_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addstudent_button.ForeColor = Color.White;
            addstudent_button.Location = new Point(1062, 105);
            addstudent_button.Name = "addstudent_button";
            addstudent_button.Size = new Size(181, 45);
            addstudent_button.TabIndex = 4;
            addstudent_button.Text = "Adaugă";
            addstudent_button.UseVisualStyleBackColor = false;
            addstudent_button.Click += addstudent_button_Click;
            // 
            // delstudent_button
            // 
            delstudent_button.BackColor = Color.Orange;
            delstudent_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            delstudent_button.FlatAppearance.BorderSize = 3;
            delstudent_button.FlatStyle = FlatStyle.Flat;
            delstudent_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delstudent_button.ForeColor = Color.White;
            delstudent_button.Location = new Point(1062, 207);
            delstudent_button.Name = "delstudent_button";
            delstudent_button.Size = new Size(181, 45);
            delstudent_button.TabIndex = 5;
            delstudent_button.Text = "Șterge";
            delstudent_button.UseVisualStyleBackColor = false;
            delstudent_button.Click += delstudent_button_Click;
            // 
            // adddiscipline_button
            // 
            adddiscipline_button.BackColor = Color.Orange;
            adddiscipline_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            adddiscipline_button.FlatAppearance.BorderSize = 3;
            adddiscipline_button.FlatStyle = FlatStyle.Flat;
            adddiscipline_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adddiscipline_button.ForeColor = Color.White;
            adddiscipline_button.Location = new Point(1062, 389);
            adddiscipline_button.Name = "adddiscipline_button";
            adddiscipline_button.Size = new Size(181, 45);
            adddiscipline_button.TabIndex = 6;
            adddiscipline_button.Text = "Adaugă";
            adddiscipline_button.UseVisualStyleBackColor = false;
            adddiscipline_button.Click += adddiscipline_button_Click;
            // 
            // deldiscipline_button
            // 
            deldiscipline_button.BackColor = Color.Orange;
            deldiscipline_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            deldiscipline_button.FlatAppearance.BorderSize = 3;
            deldiscipline_button.FlatStyle = FlatStyle.Flat;
            deldiscipline_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deldiscipline_button.ForeColor = Color.White;
            deldiscipline_button.Location = new Point(1062, 491);
            deldiscipline_button.Name = "deldiscipline_button";
            deldiscipline_button.Size = new Size(181, 45);
            deldiscipline_button.TabIndex = 7;
            deldiscipline_button.Text = "Șterge";
            deldiscipline_button.UseVisualStyleBackColor = false;
            deldiscipline_button.Click += deldiscipline_button_Click;
            // 
            // addnota_button
            // 
            addnota_button.BackColor = Color.Orange;
            addnota_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            addnota_button.FlatAppearance.BorderSize = 3;
            addnota_button.FlatStyle = FlatStyle.Flat;
            addnota_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addnota_button.ForeColor = Color.White;
            addnota_button.Location = new Point(1062, 668);
            addnota_button.Name = "addnota_button";
            addnota_button.Size = new Size(181, 45);
            addnota_button.TabIndex = 8;
            addnota_button.Text = "Adaugă";
            addnota_button.UseVisualStyleBackColor = false;
            addnota_button.Click += addnota_button_Click;
            // 
            // delnota_button
            // 
            delnota_button.BackColor = Color.Orange;
            delnota_button.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            delnota_button.FlatAppearance.BorderSize = 3;
            delnota_button.FlatStyle = FlatStyle.Flat;
            delnota_button.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delnota_button.ForeColor = Color.White;
            delnota_button.Location = new Point(1062, 770);
            delnota_button.Name = "delnota_button";
            delnota_button.Size = new Size(181, 45);
            delnota_button.TabIndex = 9;
            delnota_button.Text = "Șterge";
            delnota_button.UseVisualStyleBackColor = false;
            delnota_button.Click += delnota_button_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Gray;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("UT Sans Medium", 19.7999973F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(570, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(122, 51);
            textBox1.TabIndex = 10;
            textBox1.Text = "Studenți";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Gray;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("UT Sans Medium", 19.7999973F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(561, 321);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(161, 51);
            textBox2.TabIndex = 11;
            textBox2.Text = "Discipline";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Gray;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("UT Sans Medium", 19.7999973F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(589, 600);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(122, 51);
            textBox3.TabIndex = 12;
            textBox3.Text = "Note";
            // 
            // ModSbtn
            // 
            ModSbtn.BackColor = Color.Orange;
            ModSbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            ModSbtn.FlatAppearance.BorderSize = 3;
            ModSbtn.FlatStyle = FlatStyle.Flat;
            ModSbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ModSbtn.ForeColor = Color.White;
            ModSbtn.Location = new Point(1062, 156);
            ModSbtn.Name = "ModSbtn";
            ModSbtn.Size = new Size(181, 45);
            ModSbtn.TabIndex = 13;
            ModSbtn.Text = "Modifică";
            ModSbtn.UseVisualStyleBackColor = false;
            ModSbtn.Click += ModSbtn_Click;
            // 
            // ModDbtn
            // 
            ModDbtn.BackColor = Color.Orange;
            ModDbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            ModDbtn.FlatAppearance.BorderSize = 3;
            ModDbtn.FlatStyle = FlatStyle.Flat;
            ModDbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ModDbtn.ForeColor = Color.White;
            ModDbtn.Location = new Point(1062, 440);
            ModDbtn.Name = "ModDbtn";
            ModDbtn.Size = new Size(181, 45);
            ModDbtn.TabIndex = 14;
            ModDbtn.Text = "Modifică";
            ModDbtn.UseVisualStyleBackColor = false;
            ModDbtn.Click += ModDbtn_Click;
            // 
            // ModNbtn
            // 
            ModNbtn.BackColor = Color.Orange;
            ModNbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            ModNbtn.FlatAppearance.BorderSize = 3;
            ModNbtn.FlatStyle = FlatStyle.Flat;
            ModNbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ModNbtn.ForeColor = Color.White;
            ModNbtn.Location = new Point(1062, 719);
            ModNbtn.Name = "ModNbtn";
            ModNbtn.Size = new Size(181, 45);
            ModNbtn.TabIndex = 15;
            ModNbtn.Text = "Modifică";
            ModNbtn.UseVisualStyleBackColor = false;
            ModNbtn.Click += ModNbtn_Click;
            // 
            // CSVNbtn
            // 
            CSVNbtn.BackColor = Color.Orange;
            CSVNbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            CSVNbtn.FlatAppearance.BorderSize = 3;
            CSVNbtn.FlatStyle = FlatStyle.Flat;
            CSVNbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CSVNbtn.ForeColor = Color.White;
            CSVNbtn.Location = new Point(68, 608);
            CSVNbtn.Name = "CSVNbtn";
            CSVNbtn.RightToLeft = RightToLeft.No;
            CSVNbtn.Size = new Size(181, 45);
            CSVNbtn.TabIndex = 16;
            CSVNbtn.Text = "Export CSV";
            CSVNbtn.UseVisualStyleBackColor = false;
            CSVNbtn.Click += CSVNbtn_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Orange;
            button2.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            button2.FlatAppearance.BorderSize = 3;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(667, 893);
            button2.Name = "button2";
            button2.Size = new Size(181, 45);
            button2.TabIndex = 17;
            button2.Text = "Situație";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // CSVSbtn
            // 
            CSVSbtn.BackColor = Color.Orange;
            CSVSbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            CSVSbtn.FlatAppearance.BorderSize = 3;
            CSVSbtn.FlatStyle = FlatStyle.Flat;
            CSVSbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CSVSbtn.ForeColor = Color.White;
            CSVSbtn.Location = new Point(68, 46);
            CSVSbtn.Name = "CSVSbtn";
            CSVSbtn.RightToLeft = RightToLeft.No;
            CSVSbtn.Size = new Size(181, 45);
            CSVSbtn.TabIndex = 20;
            CSVSbtn.Text = "Export CSV";
            CSVSbtn.UseVisualStyleBackColor = false;
            CSVSbtn.Click += CSVSbtn_Click;
            // 
            // CSVDbtn
            // 
            CSVDbtn.BackColor = Color.Orange;
            CSVDbtn.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            CSVDbtn.FlatAppearance.BorderSize = 3;
            CSVDbtn.FlatStyle = FlatStyle.Flat;
            CSVDbtn.Font = new Font("UT Sans", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CSVDbtn.ForeColor = Color.White;
            CSVDbtn.Location = new Point(68, 329);
            CSVDbtn.Name = "CSVDbtn";
            CSVDbtn.RightToLeft = RightToLeft.No;
            CSVDbtn.Size = new Size(181, 45);
            CSVDbtn.TabIndex = 21;
            CSVDbtn.Text = "Export CSV";
            CSVDbtn.UseVisualStyleBackColor = false;
            CSVDbtn.Click += CSVDbtn_Click;
            // 
            // Catalog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(1287, 972);
            Controls.Add(CSVDbtn);
            Controls.Add(CSVSbtn);
            Controls.Add(button2);
            Controls.Add(CSVNbtn);
            Controls.Add(ModNbtn);
            Controls.Add(ModDbtn);
            Controls.Add(ModSbtn);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(delnota_button);
            Controls.Add(addnota_button);
            Controls.Add(deldiscipline_button);
            Controls.Add(adddiscipline_button);
            Controls.Add(delstudent_button);
            Controls.Add(addstudent_button);
            Controls.Add(refresh_button);
            Controls.Add(dataGridView3);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Catalog";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Catalog";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)studentBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)disciplinaBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ((System.ComponentModel.ISupportInitialize)notaBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private Button refresh_button;
        private Button addstudent_button;
        private Button delstudent_button;
        private Button adddiscipline_button;
        private Button deldiscipline_button;
        private Button addnota_button;
        private Button delnota_button;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn numeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn prenumeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn grupaDataGridViewTextBoxColumn;
        private BindingSource studentBindingSource;
        private BindingSource disciplinaBindingSource;
        private BindingSource notaBindingSource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn numeDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn acronimDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tipEvaluareDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn studentIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn studentNumeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn disciplinaIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn disciplinaNumeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn notaStudentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dataNotariiDataGridViewTextBoxColumn;
        private Button ModSbtn;
        private Button ModDbtn;
        private Button ModNbtn;
        private Button CSVNbtn;
        private Button button2;
        private Button CSVSbtn;
        private Button CSVDbtn;
    }
}
