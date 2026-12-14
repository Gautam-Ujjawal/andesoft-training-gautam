namespace StudentGrades.Models.Student
{
    public class Student
    {
        public int Id { get; set; }

        public string Name { get; set; }


        public List<int> Marks { get; set; } = new List<int>();

        public double Average => Marks.Count > 0 ? Marks.Average() : 0;

    }
}
