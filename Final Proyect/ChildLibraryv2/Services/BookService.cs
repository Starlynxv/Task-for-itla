using System;
using System.Collections.Generic;
using System.Text;

using ChildLibraryv2.Data;
using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildLibraryv2.Services
{
    public class BookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        public Task<List<Book>> GetAllBooksAsync()
        {
            return _context.Books
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<string> AddBookAsync(
            string title,
            string author,
            string? isbn,
            string? topic,
            int totalQuantity)
        {
            if (totalQuantity <= 0)
                return "Error: Total quantity must be greater than zero.";

            var book = new Book
            {
                Title = title.Trim(),
                Author = author.Trim(),
                ISBN = isbn?.Trim() ?? "",
                Topic = topic?.Trim() ?? "",
                TotalQuantity = totalQuantity,
                AvailableQuantity = totalQuantity
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return "Success: Book added successfully.";
        }
    }
}

