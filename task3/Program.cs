using System.Collections.Generic;
using System.Xml.Linq;

namespace task3; 

class Course(int CourseId,string Title,Instructor Instructor)
{
    public int CourseId= CourseId;
    public string Title= Title;
    public Instructor Instructor=Instructor;

}
 class Student(int StudentId,string Name,int Age, List<Course> Courses=null)
{
    public  int StudentId=StudentId;
    public string Name=Name;
    public int Age=Age;
    public List<Course> Courses=Courses;
}
class Instructor(int InstructorId,string Name,string Specialization)
{
    public int InstructorId= InstructorId;
    public string Name=Name;
    public string Specialization= Specialization;
}

internal class Program
{
  static  List<Student> Students = new List<Student>();
    static List<Course> Courses = new List<Course>();
    static List<Instructor> Instructors = new List<Instructor>();
    static List<Course> StudentCourses = new List<Course>();

    static bool AddStudent()
    {
        try
        {
            Console.Write("Enter StudentId");
            int studentId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name");
            string name = Console.ReadLine();

            Console.Write("Enter Age");
            int age = Convert.ToInt32(Console.ReadLine());
            Student stu = new Student(studentId, name, age);
            Students.Add(stu);
            return true;
        }
        catch
        {
            return false;
        }
    }
    static bool  AddInstractor()
    {
        try
        {
            Console.Write("Enter InstructorId");
            int InstructorId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name");
            string name = Console.ReadLine();

            Console.Write("Enter Specialization");
            string Specialization = Console.ReadLine();
            Instructor ins = new Instructor(InstructorId, name, Specialization);
            Instructors.Add(ins);

            return true;
        }
        catch
        {
            return false;
        }
    }
    static bool AddCourse()
    {
        try
        {
            Console.Write("Enter CourseId");
            int CourseId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Title");
            string Title = Console.ReadLine();
            Console.Write("Enter InstructorId");
            int InstructorId = Convert.ToInt32(Console.ReadLine());
            Instructor instructor = SearchInstructor(InstructorId);
            Course co = new Course(CourseId, Title, instructor);
            Courses.Add(co);

            return true;
        }
        catch
        {
            return false;
        }
    }

    static bool AddStudentCourse()
    {
        try
        {
            Console.Write("Enter CourseId");
            int CourseId = Convert.ToInt32(Console.ReadLine());
            Course course = SearchCourseById(CourseId);
            if (course==null)
            {
                Console.Write("Enter Valid Course");
                return false;
            }
            int StudentId = Convert.ToInt32(Console.ReadLine());
            Student student = SearchStudentById(StudentId);
            if (student == null)
            {
                Console.Write("Enter Valid student");
                return false;
            }

            //Check if the student enrolled in specific course For Bouns
            foreach (var item in student.Courses)
            {
                if (item.CourseId== CourseId)
                {
                    Console.Write("student enrolled in this course");
                    return false;
                }
            }

            student.Courses.Add(course);  
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    static Instructor SearchInstructor(int Id )
    {
        Instructor instructor=null;
        if (Instructors.Count > 0)
        {
            foreach (Instructor item in Instructors)
            {
                 if (item.InstructorId == Id)
                {
                    instructor = item;
                    break;
                }
            }


        }
       
        return instructor;
    }
    static Student SearchStudentById(int Id)
    {
        Student student = null;
        if (Students.Count > 0)
        {
            foreach (Student item in Students)
            {
                if (item.StudentId == Id)
                {
                    student = item;
                    break;
                }
            }


        }

        return student;
    }
    static Course SearchCourseById(int Id)
    {
        Course course = null;
        if (Courses.Count > 0)
        {
            foreach (Course item in Courses)
            {
                if (item.CourseId == Id)
                {
                    course = item;
                    break;
                }
            }


        }

        return course;
    }

    static List<Student> SearchStudent(int Id=0,string Name=null)
    {
        List<Student> studentsList = new List<Student>();
        if (Students.Count > 0)
        {
            foreach (Student item in Students)
            {
                if (item.Name.Contains(Name))
                {
                    studentsList.Add(item);
                }
                else if (item.StudentId==Id)
                {
                    studentsList.Add(item);

                }
            }

            
        }
        else
        {
            Console.WriteLine("Empty List");

        }
        return studentsList;
    }

    static void PrintStudent(List<Student> studentslist)
    {
        foreach (Student item in studentslist)
        {
            Console.WriteLine($"Student Id: {item.StudentId}, Name : {item.Name} , Age: {item.Age}");
        }
    }
    static void PrintCourse(List<Course> courseslist)
    {
        foreach (Course item in courseslist)
        {

            ///Return the instructor name by course name For Bonus
            string Instructorname = item.Instructor.Name;
            
            Console.WriteLine($"Course Id: {item.CourseId}, Title : {item.Title} ,Instructor :{Instructorname}");
        }
    }
    static List<Course> SearchCourse(int Id = 0, string Name = null)
    {
        List<Course> CoursesList = new List<Course>();
        if (Courses.Count > 0)
        {
            foreach (Course item in Courses)
            {
                if (item.Title.Contains(Name))
                {
                    CoursesList.Add(item);
   }
                else if (item.CourseId == Id)
                {
                    CoursesList.Add(item);

                }
            }


        }
        else
        {
            Console.WriteLine("Empty List");

        }
        return CoursesList;
    }
    static void PrintInstructor(List<Instructor> Instructorslist)
    {
        foreach (Instructor item in Instructorslist)
        {
            Console.WriteLine($"Instructor Id: {item.InstructorId}, Name : {item.Name}");
        }
    }
    static void Main(string[] args)
    {


         string selection=string.Empty;
        do
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find the student by id or name");
            Console.WriteLine("9. Fine the course by id or name");
            Console.WriteLine("10. Exit");
         
            Console.Write("Enter Your Selection :");
            selection= Console.ReadLine();
            switch (selection)
            {
                case "1":
                    {
                        bool result = AddStudent();
                        if (result)
                        {
                            Console.Write("Add student successfully");

                        }
                        else
                        {
                            Console.Write("Invalid Data");

                        }

                        break;
                    }
                case "2":
                    {

                        bool result = AddInstractor();
                        if (result)
                        {
                            Console.Write("Add instructor successfully");
                        }
                        else
                        {
                            Console.Write("Invalid Data");

                        }
                        

                        break;
                    }
                case "3":
                    {
                        bool result = AddCourse();
                        
                        if (result)
                        {
                            Console.Write("Add Course successfully");

                        }
                        else
                        {
                            Console.Write("Invalid Data");

                        }
                        break;
                    }
                case "4":
                    {
                        bool result = AddStudentCourse();

                        if (result)
                        {
                            Console.Write("Add student Course successfully");

                        }
                        else
                        {
                            Console.Write("Invalid Data");

                        }

                        ////////////////

                       
                        break;
                    }
                case "5":
                    {
                       PrintStudent(Students);
                        break;
                    }
                case "6":
                    {
                        PrintCourse(Courses);
                        break;
                    }
                case "7":
                    {
                        PrintInstructor(Instructors);
                        break;
                    }

                case "8":
                    {
                        Console.Write("Enter student SearchData  Name Or Id");

                        string Data= Console.ReadLine();
                        bool typeint = int.TryParse(Data, out int result);
                        List<Student> searchdata = new List<Student>();
                        if (typeint) //id
                        {
                         searchdata=SearchStudent(result, null);
                        }
                        else //name
                        {
                           searchdata = SearchStudent(0, Data);

                        }
                        PrintStudent(searchdata);
                        break;
                    }
                case "9":
                    {
                        Console.Write("Enter Course SearchData  Name Or Id");

                        string Data = Console.ReadLine();
                        bool typeint = int.TryParse(Data, out int result);
                        List<Course> searchdata = new List<Course>();
                        if (typeint) //id
                        {
                            searchdata = SearchCourse(result, null);
                        }
                        else //name
                        {
                            searchdata = SearchCourse(0, Data);

                        }
                        PrintCourse(searchdata);
                        break;
                    }

                default:
                 Console.WriteLine("Enter Valid Char");
                  
                    break;
            }
        } while (selection !="10");

    }
}
