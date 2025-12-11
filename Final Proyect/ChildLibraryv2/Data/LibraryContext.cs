using System;
using System.Collections.Generic;
using System.Text;
using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildLibraryv2.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Tutor> Tutors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Child> Children { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<History> History { get; set; }

        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // 👇 ESTO OBLIGA A EF Core A REGISTRAR LAS ENTIDADES
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tutor>();
            modelBuilder.Entity<Book>();
            modelBuilder.Entity<Child>();
            modelBuilder.Entity<Loan>();
            modelBuilder.Entity<History>();

            base.OnModelCreating(modelBuilder);
        }
    }
}




