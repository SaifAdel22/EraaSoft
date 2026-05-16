using System.Security.Cryptography.X509Certificates;

namespace EraSoft
{
    class School
    {
        private readonly List<Student> Students = new List<Student>();
        private readonly List<Course> Courses = new List<Course>();
        private readonly List<Instructor> Instructors = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            if (Students.Any(x => x.Name == student.Name))
            {
                Console.WriteLine("Student with the same name already exists.");
                return false;
            }
            else
            {
                Students.Add(student);
                return true;
            }

        }
        public bool AddCourse(Course course)
        {
            if (Courses.Any(x => x.Name == course.Name))
            {
                Console.WriteLine("Course with the same name already exists.");
                return false;
            }
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            if (Instructors.Any(x => x.Name == instructor.Name))
            {
                Console.WriteLine("Instructor with the same name already exists.");
                return false;
            }
            Instructors.Add(instructor);
            return true;
        }
        public bool EnrollStudent(Student s, Course c)
        {
            if (CheckStudentEnrollment(s.Name, c.Name))
            {
                Console.WriteLine("Student is already enrolled in this course.");
                return false;
            }
            s.Enroll(c);
            Console.WriteLine($"Student {s.Name} enrolled in course {c.Name} successfully.");
            return true;
        }
        public string ShowStudents()
        {
            string show = null;
            foreach (var item in Students)
            {
                show += item.Name;
            }
            return show;
        }
        public string ShowCourses()
        {
            string show = null;
            foreach (var item in Courses)
            {
                show += item.Name;
            }
            return show;
        }
        public string ShowInstructors()
        {
            string show = null;
            foreach (var item in Instructors)
            {
                show += item.Name;
            }
            return show;
        }
        public bool FindStudentById(int studentId)
        {
            Student student = Students.FirstOrDefault(x => x.StudentId == studentId);
            if (student == null)
            {
                return false;
            }
            else
            {
                Console.WriteLine($"Student found: {student.Name}");
                return true;
            }

        }

        public Student FindStudentByName(string studentName)
        {
            if (!Students.Any(x => x.Name == studentName))
            {
                Console.WriteLine("Student does not exist in the school.");
                return null;
            }
            return Students.FirstOrDefault(x => x.Name == studentName);
        }

        public Course FindCourseById(int courseId)
        {
            if (!Courses.Any(x => x.CourseId == courseId))
            {
                //Console.WriteLine("Course does not exist in the school.");
                return null;
            }
            return Courses.FirstOrDefault(x => x.CourseId == courseId);
        }
        public Course FindCourseByName(string courseName)
        {
            if (!Courses.Any(x => x.Name == courseName))
            {
                //Console.WriteLine("Course does not exist in the school.");
                return null;
            }
            return Courses.FirstOrDefault(x => x.Name == courseName);
        }

        public Instructor FindInstructorByName(string instructorName)
        {
            if (!Instructors.Any(x => x.Name == instructorName))
            {
                Console.WriteLine("Instructor does not exist in the school.");
                return null;
            }
            return Instructors.FirstOrDefault(x => x.Name == instructorName);
        }

        public bool CheckStudentEnrollment(string StudentName, string Cname)
        {
            if (!Students.Any(x => x.Name == StudentName))
            {
                Console.WriteLine("Student does not exist in the school.");
                return false;
            }
            if (!Courses.Any(x => x.Name == Cname))
            {
                Console.WriteLine("Course does not exist in the school.");
                return false;
            }
            if (Students.FirstOrDefault(x => x.Name == StudentName).Courses.Any(x => x.Name == Cname))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public string InstructName(string CourseName)
        {
            Course course = Courses.FirstOrDefault(x => x.Name == CourseName);
            if (course == null)
            {
                return "Course does not exist in the school.";
            }
            else
            {
                return $" instructor is {course.InstructorName}";
            }
        }
        public Instructor FindInstructorById(int instructorId)
        {
            if (!Instructors.Any(x => x.InstructorId == instructorId))
            {
                Console.WriteLine("Instructor does not exist in the school.");
                return null;
            }
            return Instructors.FirstOrDefault(x => x.InstructorId == instructorId);
        }
        public bool DeleteStudent(int studentId)
        {
            Student student = Students.FirstOrDefault(x => x.StudentId == studentId);
            if (student == null)
            {
                Console.WriteLine("Student does not exist in the school.");
                return false;
            }
            student.Courses.Clear();
            Students.Remove(student);
            Console.WriteLine($"Student {student.Name} deleted successfully.");
            return true;
        }
         public bool DeleteCourse(int courseId)
        {
            Course course = Courses.FirstOrDefault(x => x.CourseId == courseId);
            if (course == null)
            {
                Console.WriteLine("Course does not exist in the school.");
                return false;
            }   
            Courses.Remove(course);
            Console.WriteLine($"Course {course.Name} deleted successfully.");
            return true;
         }
         public bool DeleteInstructor(int instructorId)
         {
             Instructor instructor = Instructors.FirstOrDefault(x => x.InstructorId == instructorId);
             if (instructor == null)
             {
                 Console.WriteLine("Instructor does not exist in the school.");
                 return false;
             }
             Instructors.Remove(instructor);
             Console.WriteLine($"Instructor {instructor.Name} deleted successfully.");
             return true;
        }
        public bool UpdateStudent(int studentId, string newName , int age)
        {
            Student student = Students.FirstOrDefault(x => x.StudentId == studentId);
            if (student == null)
            {
                Console.WriteLine("Student does not exist in the school.");
                return false;
            }
            student.Name = newName;
            Console.WriteLine($"Student {student.Name} updated successfully.");
             student.age = age;
            Console.WriteLine($"Student {student.age} age updated successfully.");
            return true;
           
        }
         public bool UpdateCourse(int courseId, string newName)
        {
            Course course = Courses.FirstOrDefault(x => x.CourseId == courseId);
            if (course == null)
            {
                Console.WriteLine("Course does not exist in the school.");
                return false;
            }
            course.Name = newName;
            Console.WriteLine($"Course {course.Name} updated successfully.");
            return true;
         }
       
    }
}
