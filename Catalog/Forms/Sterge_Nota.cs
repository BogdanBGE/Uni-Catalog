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
    public partial class Sterge_Nota : Form
    {
        public Sterge_Nota()
        {
            InitializeComponent();
        }

        private void Sterge_Nota_Load(object sender, EventArgs e)
        {
            comboBoxNotaS.DataSource = Catalog.GetAllStudent();
            comboBoxNotaS.DisplayMember = "NumeComplet";
            comboBoxNotaS.ValueMember = "Id";

            comboBoxNotaD.Enabled = false;
            comboBoxNotaN.Enabled = false;
        }
        private void comboBoxStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            var student = (Student)comboBoxNotaS.SelectedItem;
            if (student != null)
            {
                // Ia doar disciplinele unde studentul are note
                var discipline = Catalog.GetDisciplineCuNotePentruStudent(student.Id);
                comboBoxNotaD.DataSource = discipline;
                comboBoxNotaD.DisplayMember = "Nume";
                comboBoxNotaD.ValueMember = "Id";

                comboBoxNotaD.Enabled = true;
                comboBoxNotaN.DataSource = null;
                comboBoxNotaN.Enabled = false;
            }
        }

        private void comboBoxDisciplina_SelectedIndexChanged(object sender, EventArgs e)
        {
            var student = (Student)comboBoxNotaS.SelectedItem;
            var disciplina = (Disciplina)comboBoxNotaD.SelectedItem;

            if (student != null && disciplina != null)
            {
                var note = Catalog.GetNotePentruStudentLaDisciplina(student.Id, disciplina.Id);
                comboBoxNotaN.DataSource = note;
                comboBoxNotaN.Enabled = true;
            }
        }

        private void delnota_button_Click(object sender, EventArgs e)
        {
            var student = comboBoxNotaS.SelectedItem as Student;
            var disciplina = comboBoxNotaD.SelectedItem as Disciplina;
            var notaSelectata = comboBoxNotaN.SelectedItem;

            if (student == null)
            {
                MessageBox.Show("Te rugăm să selectezi un student.", "Selecție lipsă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (disciplina == null)
            {
                MessageBox.Show("Te rugăm să selectezi o disciplină.", "Selecție lipsă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (notaSelectata == null)
            {
                MessageBox.Show("Te rugăm să selectezi o notă.", "Selecție lipsă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nota = (int)notaSelectata;

            var confirmare = MessageBox.Show(
                $"Ești sigur că vrei să ștergi nota {nota} la {disciplina.Nume} pentru {student.NumeComplet}?",
                "Confirmare Ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmare == DialogResult.Yes)
            {
                StergeNota(student.Id, disciplina.Id, nota);
                MessageBox.Show("Nota a fost ștearsă cu succes.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public static void StergeNota(int studentId, int disciplinaId, int nota)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("DELETE FROM Nota WHERE student_id = @student_id AND disciplina_id = @disciplina_id AND nota = @nota LIMIT 1", conn);
                cmd.Parameters.AddWithValue("@student_id", studentId);
                cmd.Parameters.AddWithValue("@disciplina_id", disciplinaId);
                cmd.Parameters.AddWithValue("@nota", nota);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
