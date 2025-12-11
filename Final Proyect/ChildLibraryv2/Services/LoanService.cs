using ChildLibraryv2.Data;
using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildLibraryv2.Services
{
    public class LoanService
    {
        private readonly LibraryContext _context;

        public LoanService(LibraryContext context)
        {
            _context = context;
        }

        // Libros disponibles para prestar
        public Task<List<Book>> GetAvailableBooksAsync()
        {
            return _context.Books
                .Where(b => b.AvailableQuantity > 0)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        // Crear préstamo (ahora valida que el niño esté ACTIVO)
        public async Task<bool> CreateLoanAsync(int childId, int bookId, DateTime dueDate)
        {
            // Validar niño
            var child = await _context.Children.FirstOrDefaultAsync(c => c.ChildId == childId);
            if (child == null || !child.IsActive)
            {
                return false; // niño no existe o está inactivo
            }

            // Validar libro
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null || book.AvailableQuantity <= 0)
                return false;

            var loan = new Loan
            {
                ChildId = childId,
                BookId = bookId,
                LoanDate = DateTime.Now,
                DueDate = dueDate,
                Status = "Pending"
            };

            book.AvailableQuantity--;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return true;
        }

        // Listar TODOS los préstamos
        public Task<List<Loan>> GetAllLoansAsync()
        {
            return _context.Loans
                .OrderBy(l => l.LoanDate)
                .ToListAsync();
        }

        // Listar solo los pendientes
        public Task<List<Loan>> GetPendingLoansAsync()
        {
            return _context.Loans
                .Where(l => l.Status == "Pending")
                .OrderBy(l => l.LoanDate)
                .ToListAsync();
        }

        // Registrar devolución + History
        public async Task<bool> ReturnLoanAsync(int loanId, decimal fine)
        {
            var loan = await _context.Loans
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null || loan.Status == "Returned")
                return false;

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.BookId == loan.BookId);

            if (book == null)
                return false;

            loan.Status = "Returned";
            book.AvailableQuantity++;

            var history = new History
            {
                LoanId = loanId,
                ReturnDate = DateTime.Now,
                FineApplied = fine
            };

            _context.History.Add(history);
            await _context.SaveChangesAsync();
            return true;
        }

        // Ver historial de devoluciones
        public Task<List<History>> GetHistoryAsync()
        {
            return _context.History
                .OrderByDescending(h => h.ReturnDate)
                .ToListAsync();
        }
    }
}
