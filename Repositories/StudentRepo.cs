using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class StudentRepo : IStudentRepo
    {
        private readonly StudentPortalDbContext _db;

        public StudentRepo(StudentPortalDbContext db)
        {
            _db = db;
        }

        public async Task<List<Student>> GetAllAsync(string q = null)
        {
            var query = _db.Students.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLower();
                query = query.Where(s => (s.FullName.ToLower().Contains(q)) || s.Email.ToLower().Contains(q));
            }
            return await query.AsNoTracking().OrderByDescending(s => s.CreatedAt).ToListAsync();
        }

        public async Task<Student?> GetAsync(int id)
        {
            return await _db.Students.FindAsync(id);
        }
        
        public async Task<List<Student>> SearchAsync(string? query)
        {
            var students = _db.Students.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                students = students.Where(s =>
                    s.FullName.Contains(query) ||
                    s.Email.Contains(query) ||
                    s.Phone.Contains(query));
            }

            return await students
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Student student)
        {
            await _db.Students.AddAsync(student);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student != null)
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Student student)
        {
            var existingStudent = await _db.Students.FindAsync(student.StudentId);
            if (existingStudent != null)
            {
                existingStudent.FullName = student.FullName;
                existingStudent.Email = student.Email;
                existingStudent.Phone = student.Phone;
                _db.Students.Update(existingStudent);
                await _db.SaveChangesAsync();
            }
        }
        
        public async Task<(List<Student>, int)> GetPagedAsync(int page, int pageSize)
        {
            var query = _db.Students.AsQueryable();

            var totalCount = await query.CountAsync();

            var students = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (students, totalCount);
        }

    }
}