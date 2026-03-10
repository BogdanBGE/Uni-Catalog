using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Catalog.Forms
{
    public partial class Situatie : Form
    {

        public Situatie()
        {
            InitializeComponent();


        }


       
           private void btnAfiseaza_Click(object sender, EventArgs e)
        {
            string tip = comboBoxTipAfisare.SelectedItem.ToString();

            if (tip == "Pe Student")
            {
                if (comboBoxSelectie.SelectedItem is Student student)
                {
                    var note = Catalog.GetNotePentruStudent(student.Id);
                    var medie = Catalog.GetMedieGenerala(student.Id);
                    bool promovat = medie >= 5;

                    var noteExtinse = note.Select(n => new NotaExtinsaView
                    {
                        Disciplina = n.Disciplina,
                        TipEvaluare = n.TipEvaluare,
                        Nota = n.Nota,
                        DataNotarii = n.DataNotarii,
                        Status = promovat ? "Promovat" : "Nepromovat",
                        MedieGenerala = medie.ToString("0.00")
                    }).ToList();

                    dataGridViewSituatie.DataSource = noteExtinse;

                    MessageBox.Show($"Media generală: {medie:F2}\nSituație: {(promovat ? "Promovat" : "Nepromovat")}",
                                    "Situație Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (tip == "Pe Disciplina")
            {
                if (comboBoxSelectie.SelectedItem is Disciplina disc)
                {
                    var note = Catalog.GetNotePentruDisciplina(disc.Id);
                    dataGridViewSituatie.DataSource = note;
                }
            }
            else 
            {
                var studenti = Catalog.GetAllStudent();
                int nrPromovat = 0;
                int nrNepromovat = 0;

                // Tabel cu 1 linie per student
                var situatieGenerala = new List<dynamic>();

                foreach (var student in studenti)
                {
                    var medie = Catalog.GetMedieGenerala(student.Id);
                    bool promovat = medie >= 5;

                    if (promovat) nrPromovat++;
                    else nrNepromovat++;

                    situatieGenerala.Add(new
                    {
                        Student = student.NumeComplet,
                        MedieGenerala = medie.ToString("0.00"),
                        Status = promovat ? "Promovat" : "Nepromovat"
                    });
                }

                dataGridViewSituatie.DataSource = situatieGenerala;

                labelPromovat.Text = $"Număr studenți promovați: {nrPromovat}";
                labelNepromovat.Text = $"Număr studenți nepromovați: {nrNepromovat}";

            }
        }

        

        private void comboBoxTipAfisare_SelectedIndexChanged(object sender, EventArgs e)
        {
            string optiune = comboBoxTipAfisare.SelectedItem.ToString();

            if (optiune == "Pe Student")
            {
                comboBoxSelectie.DataSource = Catalog.GetAllStudent();
                comboBoxSelectie.DisplayMember = "NumeComplet";
                comboBoxSelectie.ValueMember = "Id";
                comboBoxSelectie.Visible = true;
                labelSelectie.Text = "Selectează studentul:";
                labelSelectie.Visible = true;
                labelPromovat.Visible = false;
                labelNepromovat.Visible = false;
            }
            else if (optiune == "Pe Disciplina")
            {
                comboBoxSelectie.DataSource = Catalog.GetAllDiscipline();
                comboBoxSelectie.DisplayMember = "Nume";
                comboBoxSelectie.ValueMember = "Id";
                comboBoxSelectie.Visible = true;
                labelSelectie.Text = "Selectează disciplina:";
                labelSelectie.Visible = true;
                labelPromovat.Visible = false;
                labelNepromovat.Visible = false;
            }
            else
            {
                comboBoxSelectie.DataSource = null;
                comboBoxSelectie.Visible = false;
                labelSelectie.Visible = false;
                labelPromovat.Visible = true;
                labelNepromovat.Visible = true;
            }
         
        }

        private void SituatieForm_Load(object sender, EventArgs e)
        {
            comboBoxTipAfisare.Items.AddRange(new string[] { "Pe Student", "Pe Disciplina", "General" });
            comboBoxTipAfisare.SelectedIndex = 0;
            comboBoxSelectie.Visible = true;
            labelSelectie.Visible = true;
        }
        public class NotaExtinsaView
        {
            public string Disciplina { get; set; }
            public string TipEvaluare { get; set; }
            public int Nota { get; set; }
            public DateTime DataNotarii { get; set; }
            public string Status { get; set; }
            public string MedieGenerala { get; set; }
        }

        private void Situatie_Load(object sender, EventArgs e)
        {

        }

        private void dataGridViewSituatie_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
