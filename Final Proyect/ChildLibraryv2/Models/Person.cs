using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations.Schema;

namespace ChildLibraryv2.Models
{
    // SOLO ESTA tiene [NotMapped]
    [NotMapped]
    public abstract class Person
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";

        public string FullName => $"{FirstName} {LastName}".Trim();

        public abstract string GetRole();

        public virtual string GetDisplayLine()
        {
            return $"{GetRole()}: {FullName}";
        }
    }
}

