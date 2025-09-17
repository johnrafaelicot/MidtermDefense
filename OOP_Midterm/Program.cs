using System;
using StudentLibrary;

namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentNode head = null!;

            AddStudentService addService = new AddStudentService();
            DeleteStudentService deleteService = new DeleteStudentService();
            SearchStudentService searchService = new SearchStudentService();
            UpdateStudentService updateService = new UpdateStudentService();
            DisplayStudentService displayService = new DisplayStudentService();

            int choice;

            do
            {
                Console.WriteLine("\n==== STUDENT MANAGEMENT SYSTEM ====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Delete Student");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Display All Students");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Enter Course: ");
                        string course = Console.ReadLine()!;

                        Console.Write("Enter Year: ");
                        int year = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter GPA: ");
                        double gpa = Convert.ToDouble(Console.ReadLine());

                        Student student = new Student(id, name, course, year, gpa);
                        head = addService.AddStudent(head, student)!;
                        break;

                    case 2:
                        Console.Write("Enter ID to delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());
                        head = deleteService.DeleteStudent(head, deleteId)!;
                        break;

                    case 3:
                        Console.Write("Enter ID to search: ");
                        int searchId = Convert.ToInt32(Console.ReadLine());
                        searchService.SearchStudent(head, searchId);
                        break;

                    case 4:
                        Console.Write("Enter ID to update: ");
                        int updateId = Convert.ToInt32(Console.ReadLine());
                        updateService.UpdateStudent(head, updateId);
                        break;

                    case 5:
                        displayService.DisplayStudents(head);
                        break;

                    case 6:
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            } while (choice != 6);
        }
    }
}