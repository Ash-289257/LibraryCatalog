using System;

namespace LibraryCatalog.Models
{
    public class Book
    {
        // Private Fields
        private string isbn;
        private string title;
        private string author;
        private int year;
        private int copies;

        // Properties
        public string ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public int Year
        {
            get { return year;}
            set
            {
                if (value < 1450 || value > DateTime.Now.Year) { year = value; }
                    else
                        year = value;
            }
        }

        public int Copies
        {
            get { return copies; }
            set
            {
                if (value < 0)
                    copies = 0;
                else
                    copies = value;
            }
        }

        // Default Constructor
        public Book()
        {
            ISBN = "000-0000000000";
            Title = "NoTitle";
            Author = "Unknown";
            Year = 1450;
            Copies = 0;
        }

        // Partial Constructor
        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = 1450;
            Copies = 0;
        }

        // Full Constructor
        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            Copies = copies;
        }

        // Get Details Method
        public string GetDetails()
        {
            return "ISBN: " + ISBN +
                   "\nTitle: " + Title +
                   "\nAuthor: " + Author +
                   "\nYear: " + Year +
                   "\nCopies: " + Copies;
        }

        // Borrow Copy
        public bool BorrowCopy()
        {
            if (Copies > 0)
            { 
                Copies--;
                return true;
            }

            return false;
        }

        // Return Copy
        public bool ReturnCopy()
        {
            Copies++;
            return true;
        }
    }
}   
