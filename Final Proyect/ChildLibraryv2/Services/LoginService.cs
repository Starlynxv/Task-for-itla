using System;
using System.Collections.Generic;
using System.Text;

using ChildLibraryv2.Data;
using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildLibraryv2.Services
{
    public class LoginService
    {
        private readonly LibraryContext _context;

        public LoginService(LibraryContext context)
        {
            _context = context;
        }

        public Task<Tutor?> AuthenticateTutorAsync(string email, string phone)
        {
            return _context.Tutors
                .FirstOrDefaultAsync(t => t.Email == email && t.Phone == phone);
        }

        public async Task<string> RegisterTutorAsync(
            string firstName, string lastName, string email, string phone)
        {
            if (await _context.Tutors.AnyAsync(t => t.Email == email))
                return "Error: Email already registered.";

            var newTutor = new Tutor
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Email = email.Trim(),
                Phone = phone.Trim(),
                RegistrationDate = DateTime.Now
            };

            _context.Tutors.Add(newTutor);
            await _context.SaveChangesAsync();
            return "Success: Tutor registered successfully!";
        }
    }
}

