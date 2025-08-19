using System;

namespace OOP_Task
{
    // Create a class Book
    public class Book
    {
        private string title;
        private string author;
        private bool isBorrowed;

        // Constructor to set title and author
        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
            this.isBorrowed = false; // default
        }

        public string get_title() { return title; }
        public void set_title(string title) { this.title = title; }

        public string get_author() { return author; }
        public void set_author(string author) { this.author = author; }

        public bool get_isBorrowed() { return isBorrowed; }

        public void borrow() { isBorrowed = true; }
        public void return_book() { isBorrowed = false; }
    }
}
