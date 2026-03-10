namespace Catalog
{
    public class Nota
    {
        public int Id { get; set; }
        public int Student_Id { get; set; }
        public string Student_Nume { get; set; }
        public int Disciplina_Id { get; set; }
        public string Disciplina_Nume { get; set; }
        public int Nota_Student { get; set; }
        public DateTime Data_Notarii { get; set; }
        public Disciplina Disciplina { get; set; }
    }
}