using System;

namespace OOP_Task
{
    public class TeacherMember : Member, IBorrowable
    {
        public TeacherMember(string name, int memberId) : base(name, memberId)
        { }

        public void BorrowBook(Book book)
        {
            if (book == null)
            {
                Console.WriteLine("No book specified.");
                return;
            }

            if (!book.get_isBorrowed())
            {
                book.borrow();
                Console.WriteLine("Teacher " + get_name() + " borrowed " + book.get_title());
            }
            else
            {
                Console.WriteLine(book.get_title() + " is already borrowed.");
            }
        }

        public void ReturnBook(Book book)
        {
            if (book == null)
            {
                Console.WriteLine("No book specified.");
                return;
            }

            if (book.get_isBorrowed())
            {
                book.return_book();
                Console.WriteLine("Teacher " + get_name() + " returned " + book.get_title());
            }
            else
            {
                Console.WriteLine(book.get_title() + " was not borrowed.");
            }
        }

        public override double CalculateLateFee(int daysLate)
        {
            if (daysLate < 0) daysLate = 0;
            return daysLate * 0.2; // Teacher rate per spec
        }
    }
}
