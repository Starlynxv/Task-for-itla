using System;
using System.Collections.Generic;
using System.Text;

namespace ChildLibraryv2.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int ChildId { get; set; }
        public int BookId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}