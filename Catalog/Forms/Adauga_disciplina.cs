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
    public partial class Adauga_disciplina : Form
    {
        public Adauga_disciplina()
        {
            InitializeComponent();
        }

        private void adddis_button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Câmpul 'Nume disciplină' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAcronim.Text))
            {
                MessageBox.Show("Câmpul 'Acronim' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAcronim.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTip.Text))
            {
                MessageBox.Show("Câmpul 'Tip evaluare' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTip.Focus();
                return;
            }

            if (disciplinaDeModificat != null)
            {
                
                disciplinaDeModificat.Nume = txtNume.Text;
                disciplinaDeModificat.Acronim = txtAcronim.Text;
                disciplinaDeModificat.Tip_Evaluare = txtTip.Text;
                Modifica_Disciplina(disciplinaDeModificat);
            }
            else
            {
                
                var disciplina = new Disciplina
                {
                    Nume = txtNume.Text,
                    Acronim = txtAcronim.Text,
                    Tip_Evaluare = txtTip.Text
                };
                Adauga_Disciplina(disciplina);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public static void Adauga_Disciplina(Disciplina disciplina)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("INSERT INTO Disciplina (nume, acronim, tip_evaluare) VALUES (@nume, @acronim, @tip_evaluare)", conn);
                cmd.Parameters.AddWithValue("@nume", disciplina.Nume);
                cmd.Parameters.AddWithValue("@acronim", disciplina.Acronim);
                cmd.Parameters.AddWithValue("@tip_evaluare", disciplina.Tip_Evaluare);
                cmd.ExecuteNonQuery();
            }
        }
        private Disciplina disciplinaDeModificat;
        public static void Modifica_Disciplina(Disciplina disciplina)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("UPDATE Disciplina SET nume = @nume, acronim = @acronim, tip_evaluare = @tip WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@nume", disciplina.Nume);
                cmd.Parameters.AddWithValue("@acronim", disciplina.Acronim);
                cmd.Parameters.AddWithValue("@tip", disciplina.Tip_Evaluare);
                cmd.Parameters.AddWithValue("@id", disciplina.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public Adauga_disciplina(Disciplina disciplina)
        {
            InitializeComponent();
            this.disciplinaDeModificat = disciplina;
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Adauga_disciplina_Load(object sender, EventArgs e)
        {
            if (disciplinaDeModificat != null)
            {
                txtNume.Text = disciplinaDeModificat.Nume;
                txtAcronim.Text = disciplinaDeModificat.Acronim;
                txtTip.Text = disciplinaDeModificat.Tip_Evaluare;
                this.Text = "Modifică disciplina";
                adddis_button.Text = "Modifică";
            }
        }
    }
}
