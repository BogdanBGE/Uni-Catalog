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
    public partial class Sterge_Disciplinacs : Form
    {
        public Sterge_Disciplinacs()
        {
            InitializeComponent();
        }

        private void Sterge_Disciplnacs_Load(object sender, EventArgs e)
        {
            var listaDiscipline = Catalog.GetAllDiscipline();
            comboBoxDisciplina.DataSource = listaDiscipline;
            comboBoxDisciplina.DisplayMember = "Nume";
            comboBoxDisciplina.ValueMember = "Id";
        }

        private void deldisciplina_button_Click(object sender, EventArgs e)
        {
            var disciplinaSelectat = (Disciplina)comboBoxDisciplina.SelectedItem;
            if (disciplinaSelectat != null)
            {
                var confirmare = MessageBox.Show($"Ești sigur că vrei să ștergi disciplina {disciplinaSelectat.Nume}?", "Confirmare", MessageBoxButtons.YesNo);
                if (confirmare == DialogResult.Yes)
                {
                    Sterge(disciplinaSelectat.Id);
                    MessageBox.Show("Disciplina ștearsă cu succes.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
        public static void Sterge(int id)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("DELETE FROM Disciplina WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
