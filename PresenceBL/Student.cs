using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Entities;
namespace PresenceApp
{
    public class Student
    {
        [Key]

        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
        //Attendance-נוכחות והשגים
    }
}
