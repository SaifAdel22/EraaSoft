using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EraSoft
{
     class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        private int Age;
        public  int age { get { return Age; } set { if (value > 0) Age = value; } }

        public List<Course> Courses = new List<Course>();
        public Course Course { get; set; }
        public int CourseId {  get; set; }
        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
           
        }
        public Student()
        {
        }

        public bool Enroll(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public string PrintDetails()
        {
            string print = $"ID: {StudentId}, Name: {Name}, Age: {Age}\n";

            if (Courses.Count > 0)
            {
                print += "Courses:\n";

                foreach (var course in Courses)
                {
                    print += $"- {course.Name}\n";
                }
            }
            else
            {
                print += "No courses enrolled.\n";
            }

            return print;
        }

    }
}
