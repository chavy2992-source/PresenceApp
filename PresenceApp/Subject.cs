using System;
using System.Collections.Generic;
using System.Text;

namespace PresenceApp
{
    internal class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
