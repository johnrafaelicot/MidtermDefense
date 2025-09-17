using System;

namespace StudentLibrary
{
    public class SearchStudentService
    {
        public void SearchStudent(StudentNode head, int id)
        {
            StudentNode current = head;

            while (current != null)
            {
                if (current.Data.ID == id)
                {
                    Console.WriteLine($"Student Found: ID={current.Data.ID}, Name={current.Data.Name}, " +
                                      $"Course={current.Data.Course}, Year={current.Data.Year}, GPA={current.Data.GPA}");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Student not found.");
        }
    }
}