using System;
using System.Collections.Generic;
using System.Text;

namespace ChildLibraryv2.Models
{
    public class History
    {
        public int HistoryId { get; set; }
        public int LoanId { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal FineApplied { get; set; }
    }
}