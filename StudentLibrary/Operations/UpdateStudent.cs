using System;

namespace StudentLibrary
{
    public class UpdateStudentService
    {
        public void UpdateStudent(StudentNode head, int id)
        {
            StudentNode current = head;

            while (current != null)
            {
                if (current.Data.ID == id)
                {
                    Console.Write("Enter new name: ");
                    current.Data.Name = Console.ReadLine();

                    Console.Write("Enter new course: ");
                    current.Data.Course = Console.ReadLine();

                    Console.Write("Enter new year: ");
                    current.Data.Year = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter new GPA: ");
                    current.Data.GPA = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Student updated successfully.");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Student not found.");
        }
    }
}