using System;
using System.Collections.Generic;
using System.Text;

namespace ChildLibraryv2.Models
{
    public class Tutor : Person   // hereda de Person, pero NO tiene [NotMapped]
    {
        public int TutorId { get; set; }
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime RegistrationDate { get; set; }

        public override string GetRole() => "Tutor";

        public override string GetDisplayLine()
        {
            return $"[Tutor #{TutorId}] {FullName} | Email: {Email} | Phone: {Phone}";
        }
    }
}

