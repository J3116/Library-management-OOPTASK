using System;

namespace OOP_Task
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create books
            Book b1 = new Book("C# Basics", "John Doe");
            Book b2 = new Book("OOP in Depth", "Jane Smith");

            Console.WriteLine("== Books ==");
            Console.WriteLine(b1.get_title() + " by " + b1.get_author());
            Console.WriteLine(b2.get_title() + " by " + b2.get_author());

            // Create members
            StudentMember s1 = new StudentMember("Ahmed", 101);
            TeacherMember t1 = new TeacherMember("Sara", 201);

            Console.WriteLine("\n== Members ==");
            s1.displayInfo();
            t1.displayInfo();

            // Borrowing
            Console.WriteLine("\n== Borrowing ==");
            s1.BorrowBook(b1);   // Student borrows Book 1
            t1.BorrowBook(b1);   // Should say already borrowed
            t1.BorrowBook(b2);   // Teacher borrows Book 2

            // Returning late & fees
            Console.WriteLine("\n== Returning Late & Calculating Fees ==");
            int studentDaysLate = 4;
            s1.ReturnBook(b1);
            Console.WriteLine("Late fee for Student (" + studentDaysLate + " days): " +
                              s1.CalculateLateFee(studentDaysLate));

            int teacherDaysLate = 5;
            t1.ReturnBook(b2);
            Console.WriteLine("Late fee for Teacher (" + teacherDaysLate + " days): " +
                              t1.CalculateLateFee(teacherDaysLate));
        }
    }
}
