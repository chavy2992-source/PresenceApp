global using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace PresenceApp
{
    internal class TrackingContext : DbContext
    {
        public DbSet<Entities.Student> Students { get; set; }
        public DbSet<Entities.Subject> Subjects { get; set; }
        public DbSet<Entities.Lesson> Lessons { get; set; }
        public DbSet<Entities.Attendance> Attendances { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=AttendanceTrackingDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            }
        }
        // --- הוספת נתוני Seed ישירות בעת יצירת המסד ---
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lesson>()// FluentAPI - הגבלת אורך לשדה Topic בשיעור
            .Property(l => l.Topic)
            .HasMaxLength(100);
            // הגדרת Seed לתלמידות
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Rachel Levi" },
                new Student { Id = 2, FullName = "Lea Levi" },
                new Student { Id = 3, FullName = "Chava Viiner" }
            );

            // הגדרת Seed למקצועות
            modelBuilder.Entity<Subject>().HasData(
                new Subject { Id = 1, Name = "Math" },
                new Subject { Id = 2, Name = "C#" },
                new Subject { Id = 3, Name = "English" }
            );

            // הגדרת Seed לשיעורים
            modelBuilder.Entity<Lesson>().HasData(
                new Lesson { Id = 1, Topic = "Quadratic Equations", Date = new DateTime(2026, 11, 1), SubjectId = 1 },
                new Lesson { Id = 2, Topic = "Database Introduction", Date = new DateTime(2026, 11, 2), SubjectId = 2 },
                new Lesson { Id = 3, Topic = "Grammar Rules", Date = new DateTime(2026, 11, 3), SubjectId = 3 }
            );

            // הגדרת Seed לנוכחות
            modelBuilder.Entity<Attendance>().HasData(
                new Attendance { Id = 1, StudentId = 1, LessonId = 1, IsPresent = true, Score = 90 },
                new Attendance { Id = 2, StudentId = 2, LessonId = 2, IsPresent = false, Score = 95 },
                new Attendance { Id = 3, StudentId = 3, LessonId = 3, IsPresent = true, Score = 85 }
            );
        }
    }
}
