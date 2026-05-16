using EraSoft;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

public class Program
{
    public static string choice;
    public static void Main(string[] args)
    {
        School school = new School();

        Instructor ins1 = new Instructor(1, "Ahmed", "Backend");
        Instructor ins2 = new Instructor(2, "Mona", "Frontend");
        school.AddInstructor(ins1);
        school.AddInstructor(ins2);
        Course c1 = new Course(1, "C#", ins1.Name);
        Course c2 = new Course(2, "JavaScript", ins2.Name);
        school.AddCourse(c1);
        school.AddCourse(c2);
        Student s1 = new Student(1, "Saif", 22);
        Student s2 = new Student(2, "Ali", 21);
        school.AddStudent(s1);
        school.AddStudent(s2);
        school.EnrollStudent(s1, c1);
        school.EnrollStudent(s1, c2);
        school.EnrollStudent(s2, c2);
        do
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Check Enrollment");
            Console.WriteLine("5. Cousre Instructor ");
            Console.WriteLine("6. Show Students");
            Console.WriteLine("7. Show Courses");
            Console.WriteLine("8. Find Student By Id");
            Console.WriteLine("9. Find Course By Id");
            Console.WriteLine("10. Find Student By Name");
            Console.WriteLine("11. Find Course By Name");
            Console.WriteLine("12. Show all Instructors");
            Console.WriteLine("13. Enroll Student in Course");
            Console.WriteLine("14. Update Student Information");
            Console.WriteLine("15. Delete Student");

            Console.WriteLine("16. Exit");
            Console.Write("Enter your choice: ");
            choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                   Console.WriteLine("Add Student");    
                    Console.Write("Enter student name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter student age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Enter student id: ");
                    int studentId = int.Parse(Console.ReadLine());
                    if(school.FindStudentById(studentId) == false)
                    {
                        Student newStudent = new Student(studentId, name, age);
                        school.AddStudent(newStudent);
                        Console.WriteLine("Student added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("A student with this id already exists.");
                    }
                    break;
                case "2":
                    Console.WriteLine("Add Instructor");
                    Console.Write("Enter instructor name: ");
                    string instructorNAme = Console.ReadLine();
                    Console.Write("Enter instructor specialization: ");
                    string specialization = Console.ReadLine();
                    Console.Write("Enter instructor id: ");
                    int instructorId = int.Parse(Console.ReadLine());
                    if(school.FindInstructorById(instructorId) == null)
                    {
                        Instructor newInstructor = new Instructor(instructorId, instructorNAme, specialization);
                        school.AddInstructor(newInstructor);
                        Console.WriteLine("Instructor added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("An instructor with this id already exists.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Add Course");
                       Console.Write("Enter course name: ");
                    string courseName = Console.ReadLine();
                    if(school.FindCourseByName(courseName) != null)
                    {
                        Console.WriteLine("A course with this name already exists.");
                        break;
                    }
                    Console.Write("Enter course Instructor: ");
                    string instructorName = Console.ReadLine();
                    if(school.FindInstructorByName(instructorName) == null)
                    {
                        Console.WriteLine("Instructor not found.");
                        break;
                    }

                    Console.Write("Enter course id: ");
                    int CourseId = int.Parse(Console.ReadLine());
                    if (school.FindCourseById(CourseId) != null)
                    {
                        Console.WriteLine("A course with this id already exists.");
                        break;
                    }
                   
                    Course c = new Course(CourseId, courseName, instructorName);
                    school.AddCourse(c);
                    Console.WriteLine("Course added successfully.");
                    break;
                case "4":
                    Console.WriteLine("Check Enrollment");
                    Console.Write("Enter student name: ");
                    string studentName = Console.ReadLine();
                    Console.WriteLine("Enter course name: ");
                    string coursEName = Console.ReadLine();
                    if (school.CheckStudentEnrollment(studentName, coursEName))
                    {
                        Console.WriteLine($"{studentName} is enrolled in {coursEName}");
                    }
                    else
                    {
                        Console.WriteLine($"{studentName} is not enrolled in {coursEName}");
                    }
                    break;
                case "5":
                    Console.WriteLine("Enter Course Name");
                    string CName = Console.ReadLine();
                    string instructorInfo = school.InstructName(CName);
                    Console.WriteLine(instructorInfo);
                    break;
                    case "6":
                        Console.WriteLine("Students");
                        Console.WriteLine(school.ShowStudents());
                        break;
                    case "7":
                        Console.WriteLine("Courses");
                        Console.WriteLine(school.ShowCourses());
                        break;
                    case "8":
                        Console.WriteLine("Find Student By Id");
                        Console.Write("Enter student id: ");
                        int StudentId = int.Parse(Console.ReadLine());
                        bool studentInfo = school.FindStudentById(StudentId);
                        //if(studentInfo != null)
                        //    Console.WriteLine(studentInfo);
                        //else
                        //{
                        //    Console.WriteLine("Invalid id.");
                        //}
                        break;
                    case "9":
                        Console.WriteLine("Find Course By Id");
                        Console.Write("Enter course id: ");
                        int courseId = int.Parse(Console.ReadLine());
                        string courseInfo = school.FindCourseById(courseId).Name;
                        if(courseInfo != null)
                            Console.WriteLine(courseInfo);
                        else
                        {
                            Console.WriteLine("Invalid id.");
                        }
                        break;
                case "10":
                    Console.WriteLine("Find Student By Name");

                    Console.Write("Enter student name: ");
                    string studentNamee = Console.ReadLine();

                    Student studentt = school.FindStudentByName(studentNamee);

                    if (studentt != null)
                    {
                        Console.WriteLine(studentt.PrintDetails());
                    }
                    else
                    {
                        Console.WriteLine("Student not found.");
                    }

                    break;
                case "11":
                    Console.WriteLine("Find Course By Name");
                    Console.Write("Enter course name: ");

                    string cName = Console.ReadLine();

                    Course course1 = school.FindCourseByName(cName);

                    if (course1 != null)
                    {
                        Console.WriteLine(course1.PrintDetails());
                    }
                    else
                    {
                        Console.WriteLine("Invalid name.");
                    }

                    break;
                case "13":  
                        Console.WriteLine("Enroll Student in Course");
                        Console.Write("Enter student name: ");
                        string studentN = Console.ReadLine();
                        Console.Write("Enter course name: ");
                        string courseN = Console.ReadLine();
                        Student student = school.FindStudentByName(studentN);
                        Course course = school.FindCourseByName(courseN);
                        if(student != null && course != null)
                        {
                            school.EnrollStudent(student, course);
                        }
                        else
                        {
                            Console.WriteLine("Invalid student name or course name.");
                        }
                        break;
                    case "12":
                        Console.WriteLine("Instructors");
                        Console.WriteLine(school.ShowInstructors());
                        break;
                    case "14":
                        Console.WriteLine("Update Student Information");
                        Console.Write("Enter student id: ");
                        int sId = int.Parse(Console.ReadLine());
                         Console.Write("Enter student Name: ");
                        string sName = Console.ReadLine();
                    Console.Write("Enter student Age: ");
                        int sAge = int.Parse(Console.ReadLine());
                    if (school.UpdateStudent(sId , sName , sAge) == true)
                    {
                        Console.WriteLine("Student information updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Student not found.");
                    }

                        break;
                case "15":
                    Console.WriteLine("Delete Student");
                    Console.Write("Enter student id: ");
                    int studentID = int.Parse(Console.ReadLine());
                    if (school.DeleteStudent(studentID) == true)
                    {
                        Console.WriteLine("Student deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Student not found.");
                    }
                    break;

                case "16":
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

        } while (choice != "16");
    }
}
