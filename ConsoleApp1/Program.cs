using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Course> Courses { get; set; }

    public Student(int studentId, string name, int age)
    {
        StudentId = studentId;
        Name = name;
        Age = age;
        Courses = new List<Course>();
    }

    public bool Enroll(Course course)
    {
        if (!Courses.Contains(course))
        {
            Courses.Add(course);
            return true;
        }
        return false;
    }

    public string PrintDetails()
    {
        string courseList = Courses.Count > 0 ? string.Join(", ", Courses.Select(c => c.Title)) : "No Courses";
        return $"ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {courseList}";
    }
}

class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }

    public Instructor(int instructorId, string name, string specialization)
    {
        InstructorId = instructorId;
        Name = name;
        Specialization = specialization;
    }

    public string PrintDetails()
    {
        return $"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
    }
}

class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public Instructor Instructor { get; set; }

    public Course(int courseId, string title, Instructor instructor)
    {
        CourseId = courseId;
        Title = title;
        Instructor = instructor;
    }

    public string PrintDetails()
    {
        string instructorName = Instructor != null ? Instructor.Name : "No Instructor";
        return $"ID: {CourseId}, Title: {Title}, Instructor: {instructorName}";
    }
}

class SchoolStudentManager
{
    public List<Student> Students { get; set; }
    public List<Course> Courses { get; set; }
    public List<Instructor> Instructors { get; set; }

    public SchoolStudentManager()
    {
        Students = new List<Student>();
        Courses = new List<Course>();
        Instructors = new List<Instructor>();
    }

    public bool AddStudent(Student student)
    {
        if (FindStudent(student.StudentId) == null)
        {
            Students.Add(student);
            return true;
        }
        return false;
    }

    public bool AddCourse(Course course)
    {
        if (FindCourse(course.CourseId) == null)
        {
            Courses.Add(course);
            return true;
        }
        return false;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (FindInstructor(instructor.InstructorId) == null)
        {
            Instructors.Add(instructor);
            return true;
        }
        return false;
    }

    public Student FindStudent(int studentId)
    {
        return Students.FirstOrDefault(s => s.StudentId == studentId);
    }

    public Course FindCourse(int courseId)
    {
        return Courses.FirstOrDefault(c => c.CourseId == courseId);
    }

    public Instructor FindInstructor(int instructorId)
    {
        return Instructors.FirstOrDefault(i => i.InstructorId == instructorId);
    }

    public bool EnrollStudentInCourse(int studentId, int courseId)
    {
        var student = FindStudent(studentId);
        var course = FindCourse(courseId);
        if (student != null && course != null)
        {
            return student.Enroll(course);
        }
        return false;
    }

    public bool DeleteStudent(int studentId)
    {
        var student = FindStudent(studentId);
        if (student != null)
        {
            Students.Remove(student);
            return true;
        }
        return false;
    }

    public bool UpdateStudent(int id, string newName, int newAge)
    {
        var student = FindStudent(id);
        if (student != null)
        {
            student.Name = newName;
            student.Age = newAge;
            return true;
        }
        return false;
    }

    public bool IsStudentEnrolledInCourse(int studentId, string courseTitle)
    {
        var student = FindStudent(studentId);
        if (student != null)
        {
            return student.Courses.Any(c => c.Title.Equals(courseTitle, StringComparison.OrdinalIgnoreCase));
        }
        return false;
    }

    public string GetInstructorNameByCourse(string courseTitle)
    {
        var course = Courses.FirstOrDefault(c => c.Title.Equals(courseTitle, StringComparison.OrdinalIgnoreCase));
        return course != null && course.Instructor != null ? course.Instructor.Name : "Not Found";
    }
}

class Program
{
    static void Main()
    {
        SchoolStudentManager manager = new SchoolStudentManager();
        while (true)
        {
            Console.WriteLine("\n--- Student Management System ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find Student by ID");
            Console.WriteLine("9. Find Course by ID");
            Console.WriteLine("10. Delete Student");
            Console.WriteLine("11. Check if student enrolled in a course");
            Console.WriteLine("12. Return instructor name by course name");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter Student ID: ");
                    int sid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string sname = Console.ReadLine();
                    Console.Write("Enter Age: ");
                    int sage = int.Parse(Console.ReadLine());
                    manager.AddStudent(new Student(sid, sname, sage));
                    break;

                case "2":
                    Console.Write("Enter Instructor ID: ");
                    int iid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string iname = Console.ReadLine();
                    Console.Write("Enter Specialization: ");
                    string spec = Console.ReadLine();
                    manager.AddInstructor(new Instructor(iid, iname, spec));
                    break;

                case "3":
                    Console.Write("Enter Course ID: ");
                    int cid = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course Title: ");
                    string ctitle = Console.ReadLine();
                    Console.Write("Enter Instructor ID: ");
                    int instId = int.Parse(Console.ReadLine());
                    var inst = manager.FindInstructor(instId);
                    if (inst != null)
                        manager.AddCourse(new Course(cid, ctitle, inst));
                    else
                        Console.WriteLine("Instructor not found!");
                    break;

                case "4":
                    Console.Write("Enter Student ID: ");
                    int sId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course ID: ");
                    int cId = int.Parse(Console.ReadLine());
                    if (manager.EnrollStudentInCourse(sId, cId))
                        Console.WriteLine("Enrolled successfully!");
                    else
                        Console.WriteLine("Failed to enroll.");
                    break;

                case "5":
                    foreach (var s in manager.Students)
                        Console.WriteLine(s.PrintDetails());
                    break;

                case "6":
                    foreach (var c in manager.Courses)
                        Console.WriteLine(c.PrintDetails());
                    break;

                case "7":
                    foreach (var i in manager.Instructors)
                        Console.WriteLine(i.PrintDetails());
                    break;

                case "8":
                    Console.Write("Enter Student ID: ");
                    int searchSid = int.Parse(Console.ReadLine());
                    var studentFound = manager.FindStudent(searchSid);
                    Console.WriteLine(studentFound != null ? studentFound.PrintDetails() : "Not Found");
                    break;

                case "9":
                    Console.Write("Enter Course ID: ");
                    int searchCid = int.Parse(Console.ReadLine());
                    var courseFound = manager.FindCourse(searchCid);
                    Console.WriteLine(courseFound != null ? courseFound.PrintDetails() : "Not Found");
                    break;

                case "10":
                    Console.Write("Enter Student ID to delete: ");
                    int delId = int.Parse(Console.ReadLine());
                    Console.WriteLine(manager.DeleteStudent(delId) ? "Deleted successfully." : "Not Found");
                    break;

                case "11":
                    Console.Write("Enter Student ID: ");
                    int stuId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course Title: ");
                    string courseTitle = Console.ReadLine();
                    Console.WriteLine(manager.IsStudentEnrolledInCourse(stuId, courseTitle)
                        ? "Student is enrolled in the course."
                        : "Student is NOT enrolled.");
                    break;

                case "12":
                    Console.Write("Enter Course Title: ");
                    string ct = Console.ReadLine();
                    Console.WriteLine("Instructor: " + manager.GetInstructorNameByCourse(ct));
                    break;

                case "0":
                    return;
            }
        }
    }
}
