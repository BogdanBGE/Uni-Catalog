using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Catalog.Forms
{
    public partial class Adauga_Nota : Form
    {
        public Adauga_Nota()
        {
            InitializeComponent();
        }
        private Nota notaDeModificat;

        public Adauga_Nota(Nota nota)
        {
            InitializeComponent();
            this.notaDeModificat = nota;
        }

        private void Adauga_nota_Load(object sender, EventArgs e)
        {
            IncarcaStudenti();
            IncarcaDiscipline();

            if (notaDeModificat != null)
            {
                comboStudent.SelectedValue = notaDeModificat.Student_Id;
                comboDisciplina.SelectedValue = notaDeModificat.Disciplina_Id;
                numericNota.Value = notaDeModificat.Nota_Student;
                txtData.Value = notaDeModificat.Data_Notarii;
                this.Text = "Modifică Notă";
                addnota_button.Text = "Modifică";
            }
        }

        private void IncarcaStudenti()
        {
            var studenti = Catalog.GetAllStudent();
            comboStudent.DataSource = studenti;
            comboStudent.DisplayMember = "NumeComplet";
            comboStudent.ValueMember = "Id";
        }

        private void IncarcaDiscipline()
        {
            var discipline = Catalog.GetAllDiscipline();
            comboDisciplina.DataSource = discipline;
            comboDisciplina.DisplayMember = "Nume";
            comboDisciplina.ValueMember = "Id";
        }
        private void addnota_button_Click(object sender, EventArgs e)
        {
            if (comboStudent.SelectedItem == null)
            {
                MessageBox.Show("Selectează un student.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboStudent.Focus();
                return;
            }

            if (comboDisciplina.SelectedItem == null)
            {
                MessageBox.Show("Selectează o disciplină.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboDisciplina.Focus();
                return;
            }

            if (txtData.Value > DateTime.Now)
            {
                MessageBox.Show("Data notării nu poate fi în viitor.", "Dată invalidă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtData.Focus();
                return;
            }

            var nota = new Nota
            {
                Student_Id = (int)comboStudent.SelectedValue,
                Disciplina_Id = (int)comboDisciplina.SelectedValue,
                Nota_Student = (int)numericNota.Value,
                Data_Notarii = txtData.Value
            };

            if (notaDeModificat == null)
            {
                Adauga_Note(nota);
            }
            else
            {
                Modifica_Nota(notaDeModificat.Id, nota);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public static void Adauga_Note(Nota nota)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("INSERT INTO Nota (student_id, disciplina_id, nota, data_notarii) VALUES (@student_id, @disciplina_id, @nota, @data_notarii)", conn);
                cmd.Parameters.AddWithValue("@student_id", nota.Student_Id);
                cmd.Parameters.AddWithValue("@disciplina_id", nota.Disciplina_Id);
                cmd.Parameters.AddWithValue("@nota", nota.Nota_Student);
                cmd.Parameters.AddWithValue("@data_notarii", nota.Data_Notarii);
                cmd.ExecuteNonQuery();
            }
        }
        public static void Modifica_Nota(int idNota, Nota nota)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("UPDATE Nota SET student_id = @student_id, disciplina_id = @disciplina_id, nota = @nota, data_notarii = @data_notarii WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@student_id", nota.Student_Id);
                cmd.Parameters.AddWithValue("@disciplina_id", nota.Disciplina_Id);
                cmd.Parameters.AddWithValue("@nota", nota.Nota_Student);
                cmd.Parameters.AddWithValue("@data_notarii", nota.Data_Notarii);
                cmd.Parameters.AddWithValue("@id", idNota);
                cmd.ExecuteNonQuery();
            }
        }

        private void txtNota_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
