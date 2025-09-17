using System;

namespace StudentLibrary
{
    public class DisplayStudentService
    {
        public void DisplayStudents(StudentNode head)
        {
            if (head == null)
            {
                Console.WriteLine("No students to display.");
                return;
            }

            StudentNode current = head;
            Console.WriteLine("---- Student List ----");
            while (current != null)
            {
                Console.WriteLine($"ID={current.Data.ID}, Name={current.Data.Name}, " +
                                  $"Course={current.Data.Course}, Year={current.Data.Year}, GPA={current.Data.GPA}");
                current = current.Next;
            }
        }
    }
}