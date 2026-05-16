using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EraSoft
{
     class Course
    {
        public int CourseId { get; set; } 
        public string Name { get; set; }
        public string InstructorName { get; set; }
        public Course() { }
        public Course(int courseId , string name, string InstructorName)
        {
            this.CourseId = courseId;
            this.Name = name;
            this.InstructorName = InstructorName;
        }
        public string PrintDetails()
        {
            string print = $"ID: {CourseId}, Name: {Name}, InstructorName: {InstructorName}\n";

           
            return print;
        }
        public override string ToString()
        {
            return $"{CourseId} {Name}";
        }
    }
}
