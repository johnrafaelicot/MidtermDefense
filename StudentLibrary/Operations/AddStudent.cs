using System;

namespace StudentLibrary
{
    public class AddStudentService
    {
        public StudentNode AddStudent(StudentNode head, Student student)
        {
            StudentNode newNode = new StudentNode(student);

            if (head == null)
            {
                Console.WriteLine("Student added successfully at beginning.");
                return newNode;
            }

            Console.Write("Insert at (1) Beginning, (2) End, (3) Position: ");
            int option = Convert.ToInt32(Console.ReadLine());

            if (option == 1)
            {
                newNode.Next = head;
                head = newNode;
            }
            else if (option == 2)
            {
                StudentNode current = head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
            else if (option == 3)
            {
                Console.Write("Enter position: ");
                int pos = Convert.ToInt32(Console.ReadLine());
                if (pos <= 1)
                {
                    newNode.Next = head;
                    head = newNode;
                }
                else
                {
                    StudentNode current = head;
                    for (int i = 1; i < pos - 1 && current.Next != null; i++)
                    {
                        current = current.Next;
                    }
                    newNode.Next = current.Next;
                    current.Next = newNode;
                }
            }

            Console.WriteLine("Student added successfully.");
            return head;
        }
    }
}