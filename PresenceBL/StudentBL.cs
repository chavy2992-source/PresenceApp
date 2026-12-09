using Entities;
using PresenceDAL;

namespace PresenceBL
{
    public class StudentBL
    {
        private readonly StudentDAL _studentDal;

        public StudentBL()
        {
            _studentDal = new StudentDAL();
        }

        public List<Student> GetAllStudents()
        {
            return _studentDal.GetAllStudents();
        }

        public Student? GetStudentById(int id)
        {
            if (id <= 0)
                return null;

            return _studentDal.GetStudentById(id);
        }

        public Student? GetStudentWithAttendances(int id)
        {
            if (id <= 0)
                return null;

            return _studentDal.GetStudentWithAttendances(id);
        }

        public List<Student> SearchStudentsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return _studentDal.GetAllStudents();

            return _studentDal.GetStudentsByName(name);
        }

        public void AddStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
                throw new ArgumentException("חובה להזין שם מלא לתלמיד.");

            _studentDal.AddStudent(student);
        }

        public bool UpdateStudent(Student student)
        {
            if (student.Id <= 0 || string.IsNullOrWhiteSpace(student.FullName))
                return false;

            return _studentDal.UpdateStudent(student);
        }

        public bool DeleteStudent(int id)
        {
            if (id <= 0)
                return false;

            return _studentDal.DeleteStudent(id);
        }
    }
}