using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PresenceApp
{
    public class Subject
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        
        public string Name { get; set; }
        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
