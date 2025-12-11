using System;
using System.Collections.Generic;
using System.Text;

namespace ChildLibraryv2.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string ISBN { get; set; } = "";
        public string Topic { get; set; } = "";
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
