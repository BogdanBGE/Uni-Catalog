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
    public partial class Adauga_student : Form
    {
     
       public Adauga_student()
        {
            InitializeComponent();
        }

        public Adauga_student(Student student)
        {
            InitializeComponent();
            studentDeModificat = student;
        }


        private Student studentDeModificat;

      
        private void Adauga_student_Load(object sender, EventArgs e)
        {
            if (studentDeModificat != null)
            {
                txtNume.Text = studentDeModificat.Nume;
                txtPrenume.Text = studentDeModificat.Prenume;
                txtEmail.Text = studentDeModificat.Email;
                txtGrupa.Text = studentDeModificat.Grupa;
                this.Text = "Modifică student"; 
                addstd_button.Text = "Modifică";
            }
        }

        private void addstd_button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Câmpul 'Nume' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Câmpul 'Prenume' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenume.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Câmpul 'Email' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (!txtEmail.Text.EndsWith("@student.unitbv.ro"))
            {
                MessageBox.Show("Email-ul trebuie să fie de forma nume@student.unitbv.ro", "Email invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtGrupa.Text))
            {
                MessageBox.Show("Câmpul 'Grupa' nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGrupa.Focus();
                return;
            }

            var student = new Student
            {
                Nume = txtNume.Text,
                Prenume = txtPrenume.Text,
                Email = txtEmail.Text,
                Grupa = txtGrupa.Text
            };

            if (studentDeModificat == null)
            {
                Adauga_Student(student); 
            }
            else
            {
                student.Id = studentDeModificat.Id; 
                Modifica_Student(student);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public static void Modifica_Student(Student student)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("UPDATE Student SET nume = @nume, prenume = @prenume, email = @email, grupa = @grupa WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@nume", student.Nume);
                cmd.Parameters.AddWithValue("@prenume", student.Prenume);
                cmd.Parameters.AddWithValue("@email", student.Email);
                cmd.Parameters.AddWithValue("@grupa", student.Grupa);
                cmd.Parameters.AddWithValue("@id", student.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Adauga_Student(Student student)
        {
            using (var conn = Catalog.GetConnection())
            {
                var cmd = new MySqlCommand("INSERT INTO Student (nume, prenume, email, grupa) VALUES (@nume, @prenume, @email, @grupa)", conn);
                cmd.Parameters.AddWithValue("@nume", student.Nume);
                cmd.Parameters.AddWithValue("@prenume", student.Prenume);
                cmd.Parameters.AddWithValue("@email", student.Email);
                cmd.Parameters.AddWithValue("@grupa", student.Grupa);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
