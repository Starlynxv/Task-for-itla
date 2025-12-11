using System;
using System.Collections.Generic;
using System.Text;

namespace ChildLibraryv2.Models
{
    public class Child : Person
    {
        public int ChildId { get; set; }
        public int TutorId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; }

        public override string GetRole() => "Child";

        public override string GetDisplayLine()
        {
            string status = IsActive ? "ACTIVE" : "INACTIVE";
            return $"[Child #{ChildId}] {FullName} | TutorId: {TutorId} | Status: {status}";
        }
    }
}

