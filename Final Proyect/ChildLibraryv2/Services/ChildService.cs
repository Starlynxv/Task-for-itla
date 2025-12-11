using ChildLibraryv2.Data;
using ChildLibraryv2.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildLibraryv2.Services
{
    public class ChildService
    {
        private readonly LibraryContext _context;

        public ChildService(LibraryContext context)
        {
            _context = context;
        }

        // Obtiene solo niños activos (por defecto)
        public Task<List<Child>> GetChildrenAsync(bool onlyActive = true)
        {
            var query = _context.Children.AsQueryable();
            if (onlyActive)
                query = query.Where(c => c.IsActive);

            return query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToListAsync();
        }

        // Obtiene todos los niños (activos e inactivos)
        public Task<List<Child>> GetAllChildrenAsync()
        {
            return _context.Children
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToListAsync();
        }

        // Registrar niño nuevo
        public async Task<string> AddChildAsync(
            string firstName,
            string lastName,
            int tutorId,
            DateTime? dateOfBirth)
        {
            var tutorExists = await _context.Tutors.AnyAsync(t => t.TutorId == tutorId);
            if (!tutorExists)
                return "Error: Tutor ID does not exist.";

            var child = new Child
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                TutorId = tutorId,
                DateOfBirth = dateOfBirth,
                IsActive = true
            };

            _context.Children.Add(child);
            await _context.SaveChangesAsync();
            return "Success: Child registered successfully.";
        }

        // Desactivar niño
        public async Task<bool> DeactivateChildAsync(int childId)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.ChildId == childId);
            if (child == null)
                return false;

            child.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        // 🔄 Activar / Desactivar (toggle)
        public async Task<Child?> ToggleChildStatusAsync(int childId)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.ChildId == childId);
            if (child == null)
                return null;

            child.IsActive = !child.IsActive;
            await _context.SaveChangesAsync();
            return child;
        }
    }
}
