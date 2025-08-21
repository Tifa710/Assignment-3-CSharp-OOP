using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class Library
    {
       public List<Book> books = new List<Book>(); 
        public void AddBook(Book book)
        {
            books.Add(book);
            book.Availability = true;
            Console.WriteLine($"Book {book.Title} added to the library.");
        }
        public void RemoveBook(Book book)
        {
            books.Remove(book);
            book.Availability=false;
            Console.WriteLine($"Book {book.Title} Removed From the library.");
        }
        public void BorrowBook(string Title)
        {
            foreach (Book book in books)
            {
                if (book.Title == Title) 
                {
                    book.Availability = false;
                    Console.WriteLine($"Book {book.Title} are Borrowed From the library.");
                }else Console.WriteLine(" This book is not in the library");
            }
        }
        public void ReturnBook(string Title)
        {
            foreach (Book book in books)
            {
                if (book.Title == Title && book.Availability == false)
                {
                    book.Availability = true;
                    Console.WriteLine($"Book {book.Title} are Returned To the library.");
                }
                else Console.WriteLine(" This book is not in the library");
            }
        }
    }
}
