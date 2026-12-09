using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Attendance
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }

        public bool IsPresent { get; set; }
        public int? Score { get; set; } // ציון/הישג (אופציונלי לשיעור)
    }
}
