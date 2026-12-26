using Entities;
using DAL_API;
using Microsoft.EntityFrameworkCore;
using PresenceApp; // אם TrackingContext עדיין תחת namespace PresenceApp

namespace PresenceDAL
{
    public class StudentDAL:IStudent_DAL
    {
        // שליפת כל התלמידים
        public List<Student> GetAllStudents()
        {
            using var context = new TrackingContext();
            return context.Students.ToList();
        }

        // שליפת תלמיד לפי ID
        public Student? GetStudentById(int id)
        {
            using var context = new TrackingContext();
            return context.Students.Find(id);
        }

        // שליפת תלמיד לפי ID כולל נתוני הנוכחות שלו
        public Student? GetStudentWithAttendances(int id)
        {
            using var context = new TrackingContext();
            return context.Students
                .Include(s => s.Attendances)
                .FirstOrDefault(s => s.Id == id);
        }

        // חיפוש תלמידים לפי שם
        public List<Student> GetStudentsByName(string name)
        {
            using var context = new TrackingContext();
            return context.Students
                .Where(s => s.FullName.Contains(name))
                .ToList();
        }

        // הוספת תלמיד חדש
        public void AddStudent(Student student)
        {
            using var context = new TrackingContext();
            context.Students.Add(student);
            context.SaveChanges();
        }

        // עדכון פרטי תלמיד קיים
        public bool UpdateStudent(Student updatedStudent)
        {
            using var context = new TrackingContext();
            var existingStudent = context.Students.Find(updatedStudent.Id);
            if (existingStudent == null)
                return false;

            existingStudent.FullName = updatedStudent.FullName;
            existingStudent.Phone = updatedStudent.Phone;
            context.SaveChanges();
            return true;
        }

        // מחיקת תלמיד לפי ID
        public bool DeleteStudent(int id)
        {
            using var context = new TrackingContext();
            var student = context.Students.Find(id);
            if (student == null)
                return false;

            context.Students.Remove(student);
            context.SaveChanges();
            return true;
        }
    }
}