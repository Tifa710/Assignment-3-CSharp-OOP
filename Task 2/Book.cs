using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class Book
    {
        public String Title { get; set; }
        public String Author { get; set; }
        public string ISBN { get; set; }
        public bool Availability { get; set; }
        public Book(string title, string author, string iSBN, bool availability = false)
        {
            Title = title;
            Author = author;
            ISBN = iSBN;
            Availability = availability;
        }
      }
    }
