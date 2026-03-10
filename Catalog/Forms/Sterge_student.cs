using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Catalog;
using MySql.Data.MySqlClient;

namespace Catalog.Forms
{
    public partial class Sterge_student : Form
    {
        public Sterge_student()
        {
            InitializeComponent();
        }

        private void Sterge_student_Load(object sender, EventArgs e)
        {
            var listaStudent = Catalog.GetAllStudent();
            comboBoxStudent.DataSource = listaStudent;
            comboBoxStudent.DisplayMember = "NumeComplet";
            comboBoxStudent.ValueMember = "Id";
        }

        private void delstudent_button_Click(object sender, EventArgs e)
        {
            var studentSelectat = (Student)comboBoxStudent.SelectedItem;
            if (studentSelectat != null)
            {
                var confirmare = MessageBox.Show($"Ești sigur că vrei să îl/o ștergi pe {studentSelectat}?", "Confirmare", MessageBoxButtons.YesNo);
                if (confirmare == DialogResult.Yes)
                {
                    Sterge(studentSelectat.Id);
                    MessageBox.Show("Student șters cu succes.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
        public static void Sterge(int id)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("DELETE FROM Student WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
