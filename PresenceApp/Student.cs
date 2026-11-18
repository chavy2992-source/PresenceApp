using System;
using System.Collections.Generic;
using System.Text;

namespace PresenceApp
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
        //Attendance-נוכחות והשגים
    }
}
