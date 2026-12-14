using StudentGrades.Models;
using StudentGrades.Models.Student;

namespace StudentGrades.Services
{
    public class StudentService
    {
        private Dictionary<int, Student> students = new Dictionary<int, Student>()
        {
            { 1, new Student { Id = 1, Name = "Rahul", Marks = new List<int> { 80, 90, 70 } } },
            { 2, new Student { Id = 2, Name = "Priya", Marks = new List<int> { 95, 85, 90 } } },
            { 3, new Student { Id = 3, Name = "Amit", Marks = new List<int> { 60, 70, 80 } } },
            { 4, new Student { Id = 4, Name = "Neha", Marks = new List<int> { 88, 92, 85 } } }
        };

        public Dictionary<int, Student> GetAllStudents()
        {
            return students;
        }

        public void AddMark(int studentId, int mark)
        {
            if (mark < 0 || mark > 100)
            {
                throw new InvalidMarkException("Mark must be between 0 and 100.");
            }

            if (students.ContainsKey(studentId))
            {
                students[studentId].Marks.Add(mark);
            }
        }

        public List<Student> GetStudentsWithAverage()
        {
            return students.Values
                .OrderBy(s => s.Id)
                .ToList();
        }

        public List<Student> GetTopThreeStudents()
        {
            return students.Values
                .OrderByDescending(s => s.Marks.Average())
                .Take(3)
                .ToList();
        }

    }
}