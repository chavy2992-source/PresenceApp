using Microsoft.EntityFrameworkCore;

namespace PresenceApp
{
    internal class Program
    {
        public static void GetPresentAttendances()
        {
            using (TrackingContext ctx = new TrackingContext())
            {
                // שליפה עם נתונים קשורים (Include = Join) ועם תנאי (Where)
                var presentList = ctx.Attendances
                    .Include(a => a.Student)
                    .Include(a => a.Lesson)
                    .Where(a => a.IsPresent == true)
                    .ToList();

                foreach (var item in presentList)
                {
                    Console.WriteLine($"Student: {item.Student.FullName}, Lesson: {item.Lesson.Topic}, Score: {item.Score}");
                }
            }
        }
        static void Main(string[] args)
        {
            using (TrackingContext ctx = new TrackingContext())
            {
                if (ctx.Database.EnsureCreated())
                    Console.WriteLine("DB already exists");
                else
                    Console.WriteLine("DB is created now");
            }

            //SeedData();//הפונקציה שיצרנו שמאתחלת את מסד הנתונים

            Console.WriteLine("תהליך ההוספה הסתיים.");
            GetPresentAttendances();
        }


        // פונקציה להוספת הנתונים הראשוניים למסד הנתונים
        //public static void SeedData()
        //{
        //    using (TrackingContext ctx = new TrackingContext())
        //    {
        //        //Student
        //        Student student1 = new Student { FullName = "Rachel Levi" };
        //        Student student2 = new Student { FullName = "Lea Levi" };
        //        Student student3 = new Student { FullName = "Chava Viiner" };
        //        ctx.Students.AddRange(student1, student2, student3);

        //        //Subject
        //        Subject subject1 = new Subject { Name = "Math" };
        //        Subject subject2 = new Subject { Name = "C#" };
        //        Subject subject3 = new Subject { Name = "English" };
        //        ctx.Subjects.AddRange(subject1, subject2, subject3);

        //        //Lesson
        //        Lesson lesson1 = new Lesson
        //        {
        //            Topic = "Quadratic Equations",
        //            Date = DateTime.Now.AddDays(-2),
        //            Subject = subject1
        //        };
        //        Lesson lesson2 = new Lesson
        //        {
        //            Topic = "Database Introduction",
        //            Date = DateTime.Now,
        //            Subject = subject2
        //        };
        //        Lesson lesson3 = new Lesson
        //        {
        //            Topic = "Grammar Rules",
        //            Date = DateTime.Now,
        //            Subject = subject3
        //        };
        //        ctx.Lessons.AddRange(lesson1, lesson2, lesson3);

        //        //Attendance
        //        Attendance attendance1 = new Attendance
        //        {
        //            IsPresent = true,
        //            Score = 90,
        //            Student = student1,
        //            Lesson = lesson1
        //        };
        //        Attendance attendance2 = new Attendance
        //        {
        //            IsPresent = false,
        //            Score = 95,
        //            Student = student2,
        //            Lesson = lesson2
        //        };
        //        Attendance attendance3 = new Attendance
        //        {
        //            IsPresent = true,
        //            Score = 85,
        //            Student = student3,
        //            Lesson = lesson3
        //        };
        //        ctx.Attendances.AddRange(attendance1, attendance2, attendance3);

        //        // הפקודה שומרת את כל השינויים במסד הנתונים
        //        ctx.SaveChanges();
        //    }

        //}
        public static void AddSubjectFromUser()
        {
            Console.WriteLine("נא להקליד שם של מקצוע חדש להוספה:");
            string userInput = Console.ReadLine();

            using (TrackingContext ctx = new TrackingContext())
            {
                Subject newSubject = new Subject { Name = userInput };
                ctx.Subjects.Add(newSubject);
                ctx.SaveChanges(); // שמירה במסד הנתונים

                Console.WriteLine("The subject additional successfully!");
            }
        }
        public static void DeleteSubjectById(int idToDelete)
        {
            using (TrackingContext ctx = new TrackingContext())
            {
                // חיפוש המקצוע לפי ה-ID שלו
                Subject subject = ctx.Subjects.Find(idToDelete);

                if (subject != null) // אם המקצוע נמצא
                {
                    ctx.Subjects.Remove(subject);
                    ctx.SaveChanges();
                    Console.WriteLine("המקצוע נמחק בהצלחה לפי מזהה (ID).");
                }
                else
                {
                    Console.WriteLine("לא נמצא מקצוע עם מזהה כזה.");
                }
            }
        }
        public static void DeleteSubjectByObject(Subject subjectToDelete)
        {
            using (TrackingContext ctx = new TrackingContext())
            {
                ctx.Subjects.Remove(subjectToDelete);
                ctx.SaveChanges();
                Console.WriteLine("המקצוע נמחק בהצלחה לפי אובייקט.");
            }
        }

    }
}