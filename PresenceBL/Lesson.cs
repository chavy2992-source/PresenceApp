using System;
using System.Collections.Generic;
using System.Text;
using Entities;
namespace PresenceApp
{
    public class Lesson
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Topic { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
