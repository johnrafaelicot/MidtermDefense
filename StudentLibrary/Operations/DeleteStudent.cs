using System;

namespace StudentLibrary
{
    public class DeleteStudentService
    {
        public StudentNode DeleteStudent(StudentNode head, int id)
        {
            if (head == null)
            {
                Console.WriteLine("List is empty.");
                return head;
            }

            if (head.Data.ID == id)
            {
                Console.WriteLine("Student deleted.");
                return head.Next;
            }

            StudentNode current = head;
            StudentNode prev = null;

            while (current != null && current.Data.ID != id)
            {
                prev = current;
                current = current.Next;
            }

            if (current == null)
                Console.WriteLine("Student not found.");
            else
            {
                prev.Next = current.Next;
                Console.WriteLine("Student deleted.");
            }

            return head;
        }
    }
}