using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_API
{
    public interface IStudent_DAL
    {
        List<Student> GetAllStudents();

        public Student? GetStudentById(int id);
        public Student? GetStudentWithAttendances(int id);
        public List<Student> GetStudentsByName(string name);
        public void AddStudent(Student student);
        public bool UpdateStudent(Student student);
        public bool DeleteStudent(int id);








    }
}
