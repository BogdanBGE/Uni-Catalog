using System.Text;
using Catalog.Forms;
using MySql.Data.MySqlClient;   

namespace Catalog
{
    public partial class Catalog : Form
    {
        public Catalog()
        {
            InitializeComponent();
            IncarcaDiscipline();
            IncarcaStudent();
            IncarcaNota();
        }

        private static string connectionString = "server=localhost;port=3306;user=root;password=YOUR_PASSWORD_HERE;database=catalog";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        public static List<Student> GetAllStudent()
        {
            List<Student> student = new List<Student>();
            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand("SELECT * FROM student", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    student.Add(new Student
                    {
                        Id = reader.GetInt32("id"),
                        Nume = reader.GetString("nume"),
                        Prenume = reader.GetString("prenume"),
                        Email = reader.GetString("email"),
                        Grupa = reader.GetString("grupa"),
                    });
                }
            }
            return student;
        }
        public static List<Disciplina> GetAllDiscipline()
        {
            List<Disciplina> discipline = new List<Disciplina>();
            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand("SELECT * FROM disciplina", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    discipline.Add(new Disciplina
                    {
                        Id = reader.GetInt32("id"),
                        Nume = reader.GetString("nume"),
                        Acronim = reader.GetString("acronim"),
                        Tip_Evaluare = reader.GetString("tip_evaluare"),

                    });
                }
            }
            return discipline;
        }


        public static List<Nota> GetAllNota()
        {
            List<Nota> nota = new List<Nota>();
            using (var conn = GetConnection())
            {
                string query = @"
     SELECT n.id, n.nota, n.data_notarii,
            s.id AS student_id, CONCAT(s.nume, ' ', s.prenume) AS student_nume,
            d.id AS disciplina_id, d.nume AS disciplina_nume
     FROM Nota n
     JOIN Student s ON n.student_id = s.id
     JOIN Disciplina d ON n.disciplina_id = d.id";

                var cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nota.Add(new Nota
                    {
                        Id = reader.GetInt32("id"),
                        Student_Id = reader.GetInt32("student_id"),
                        Student_Nume = reader.GetString("student_nume"),
                        Disciplina_Id = reader.GetInt32("disciplina_id"),
                        Disciplina_Nume = reader.GetString("disciplina_nume"),
                        Nota_Student = reader.GetInt32("nota"),
                        Data_Notarii = reader.GetDateTime("data_notarii")
                    });
                }
            }
            return nota;
        }

        public static List<int> GetNotePentruStudentLaDisciplina(int studentId, int disciplinaId)
        {
            var lista = new List<int>();
            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand(@"
            SELECT nota
            FROM Nota
            WHERE student_id = @student_id AND disciplina_id = @disciplina_id", conn);
                cmd.Parameters.AddWithValue("@student_id", studentId);
                cmd.Parameters.AddWithValue("@disciplina_id", disciplinaId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(reader.GetInt32("nota"));
                    }
                }
            }
            return lista;
        }

        public static List<Disciplina> GetDisciplineCuNotePentruStudent(int studentId)
        {
            var lista = new List<Disciplina>();
            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand(@"
            SELECT DISTINCT d.id, d.nume
            FROM Nota n
            INNER JOIN Disciplina d ON n.disciplina_id = d.id
            WHERE n.student_id = @student_id", conn);

                cmd.Parameters.AddWithValue("@student_id", studentId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Disciplina
                        {
                            Id = reader.GetInt32("id"),
                            Nume = reader.GetString("nume")
                        });
                    }
                }
            }
            return lista;
        }

        public static List<NotaView> GetNotePentruStudent(int studentId)
        {
            var lista = new List<NotaView>();

            using (var conn = GetConnection())
            {
               

                var cmd = new MySqlCommand(@"
            SELECT d.nume AS Disciplina, d.tip_evaluare AS TipEvaluare, n.nota AS Nota, n.data_notarii AS Data
            FROM Nota n
            JOIN Disciplina d ON d.id = n.disciplina_id
            WHERE n.student_id = @studentId", conn);
                cmd.Parameters.AddWithValue("@studentId", studentId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new NotaView
                        {
                            Disciplina = reader["Disciplina"].ToString(),
                            TipEvaluare = reader["TipEvaluare"].ToString(),  
                            Nota = Convert.ToInt32(reader["Nota"]),
                            DataNotarii = Convert.ToDateTime(reader["Data"])
                        });
                    }
                }
            }

            return lista;
        }
        public class NotaView
{
    public string Disciplina { get; set; }
    public string TipEvaluare { get; set; }
    public int Nota { get; set; }
    public DateTime DataNotarii { get; set; }
}
        public static double GetMedieGenerala(int studentId)
        {
            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand(@"
            SELECT AVG(nota) 
            FROM Nota 
            WHERE student_id = @studentId", conn);
                cmd.Parameters.AddWithValue("@studentId", studentId);

                var result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                    return Convert.ToDouble(result);
                else
                    return 0;
            }
        }
        public static List<dynamic> GetNotePentruDisciplina(int disciplinaId)
        {
            var lista = new List<dynamic>();

            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand(@"
            SELECT s.nume AS Nume, s.prenume AS Prenume, n.nota AS Nota, n.data_notarii AS Data
            FROM Nota n
            JOIN Student s ON s.id = n.student_id
            WHERE n.disciplina_id = @disciplinaId", conn);
                cmd.Parameters.AddWithValue("@disciplinaId", disciplinaId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            Student = reader["Nume"].ToString() + " " + reader["Prenume"].ToString(),
                            Nota = Convert.ToInt32(reader["Nota"]),
                            Data = Convert.ToDateTime(reader["Data"])
                        });
                    }
                }
            }

            return lista;
        }
        public static List<dynamic> GetToateNotele()
        {
            var lista = new List<dynamic>();

            using (var conn = GetConnection())
            {
                var cmd = new MySqlCommand(@"
            SELECT s.nume AS Nume, s.prenume AS Prenume, d.nume AS Disciplina, n.nota AS Nota, n.data_notarii AS Data
            FROM Nota n
            JOIN Student s ON s.id = n.student_id
            JOIN Disciplina d ON d.id = n.disciplina_id", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            Student = reader["Nume"].ToString() + " " + reader["Prenume"].ToString(),
                            Disciplina = reader["Disciplina"].ToString(),
                            Nota = Convert.ToInt32(reader["Nota"]),
                            Data = Convert.ToDateTime(reader["Data"])
                        });
                    }
                }
            }

            return lista;
        }

        private void IncarcaStudent()
        {
            dataGridView1.DataSource = GetAllStudent();
        }
        private void IncarcaDiscipline()
        {
            dataGridView2.DataSource = GetAllDiscipline();
        }
        private void IncarcaNota()
        {
            dataGridView3.DataSource = GetAllNota();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void refresh_button_Click(object sender, EventArgs e)
        {
            IncarcaDiscipline();
            IncarcaStudent();
            IncarcaNota();
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void addstudent_button_Click(object sender, EventArgs e)
        {
            Adauga_student popup = new Adauga_student();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaStudent();
            }
        }

        private void adddiscipline_button_Click(object sender, EventArgs e)
        {
            Adauga_disciplina popup = new Adauga_disciplina();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaDiscipline();
            }
        }

        private void addnota_button_Click(object sender, EventArgs e)
        {
            Adauga_Nota popup = new Adauga_Nota();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaNota();
            }
        }

        private void delstudent_button_Click(object sender, EventArgs e)
        {
            Sterge_student popup = new Sterge_student();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaStudent();
            }
        }

        private void deldiscipline_button_Click(object sender, EventArgs e)
        {
            Sterge_Disciplinacs popup = new Sterge_Disciplinacs();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaDiscipline();
            }
        }

        private void delnota_button_Click(object sender, EventArgs e)
        {
            Sterge_Nota popup = new Sterge_Nota();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                IncarcaNota();
            }
        }

        private void ModSbtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var studentSelectat = (Student)dataGridView1.CurrentRow.DataBoundItem;


                var form = new Adauga_student(studentSelectat);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    IncarcaStudent();
                }
            }
            else
            {
                MessageBox.Show("Selectează un student din listă pentru a-l modifica.");
            }
        }

        private void ModDbtn_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                var disciplinaSelectata = (Disciplina)dataGridView2.CurrentRow.DataBoundItem;

                var form = new Adauga_disciplina(disciplinaSelectata);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    IncarcaDiscipline();
                }
            }
            else
            {
                MessageBox.Show("Selectează o disciplină pentru a o modifica.");
            }
        }

        private void ModNbtn_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow != null)
            {
                var notaSelectata = (Nota)dataGridView3.CurrentRow.DataBoundItem;
                var form = new Adauga_Nota(notaSelectata);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    IncarcaNota();
                }
            }
            else
            {
                MessageBox.Show("Selectează o notă pentru modificare.");
            }
        }

        private void CSVSbtn_Click(object sender, EventArgs e)
        {

            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Fișiere CSV (.csv)|.csv",
                FileName = "studenti_raw_export.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            using (var conn = GetConnection())
                            {
                                string query = "SELECT * FROM Student";
                                var cmd = new MySqlCommand(query, conn);
                                var reader = cmd.ExecuteReader();


                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    writer.Write(reader.GetName(i));
                                    if (i < reader.FieldCount - 1)
                                        writer.Write(",");
                                }
                                writer.WriteLine();


                                while (reader.Read())
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        var value = reader[i]?.ToString()?.Replace(",", " ");
                                        writer.Write(value);
                                        if (i < reader.FieldCount - 1)
                                            writer.Write(",");
                                    }
                                    writer.WriteLine();
                                }
                            }
                        }

                        MessageBox.Show("Exportul s-a realizat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la export: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void CSVDbtn_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Fișiere CSV (.csv)|.csv",
                FileName = "discipline_raw_export.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            using (var conn = GetConnection())
                            {
                                string query = "SELECT * FROM Disciplina";
                                var cmd = new MySqlCommand(query, conn);
                                var reader = cmd.ExecuteReader();


                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    writer.Write(reader.GetName(i));
                                    if (i < reader.FieldCount - 1)
                                        writer.Write(",");
                                }
                                writer.WriteLine();


                                while (reader.Read())
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        var value = reader[i]?.ToString()?.Replace(",", " ");
                                        writer.Write(value);
                                        if (i < reader.FieldCount - 1)
                                            writer.Write(",");
                                    }
                                    writer.WriteLine();
                                }
                            }
                        }

                        MessageBox.Show("Exportul s-a realizat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la export: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void CSVNbtn_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Fișiere CSV (.csv)|.csv",
                FileName = "note_raw_export.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            using (var conn = GetConnection())
                            {
                                string query = "SELECT * FROM Nota";
                                var cmd = new MySqlCommand(query, conn);
                                var reader = cmd.ExecuteReader();


                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    writer.Write(reader.GetName(i));
                                    if (i < reader.FieldCount - 1)
                                        writer.Write(",");
                                }
                                writer.WriteLine();


                                while (reader.Read())
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        var value = reader[i]?.ToString()?.Replace(",", " ");
                                        writer.Write(value);
                                        if (i < reader.FieldCount - 1)
                                            writer.Write(",");
                                    }
                                    writer.WriteLine();
                                }
                            }
                        }

                        MessageBox.Show("Exportul s-a realizat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la export: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Situatie popup = new Situatie();
            popup.ShowDialog();
           
        }


    }
}
