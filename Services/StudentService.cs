using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepo _repo;

        public StudentService(IStudentRepo repo)
        {
            _repo = repo;
        }

        // Search / Get All
        public Task<List<Student>>SearchAsync(string? q = null)
            => _repo.GetAllAsync(q);

        // Get By Id
        public async Task<Student?> GetAsync(int id)
        {
            return await _repo.GetAsync(id);
        }

        // Create
        public async Task<(bool ok, string msg)> CreateAsync(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
                return (false, "Student name is required");

            await _repo.AddAsync(student);

            return (true, "Student created successfully");
        }

        // Update
        public async Task<(bool ok, string msg)> UpdateAsync(Student student)
        {
            var existing = await _repo.GetAsync(student.StudentId);

            if (existing == null)
                return (false, "Student not found");

            await _repo.UpdateAsync(student);

            return (true, "Student updated successfully");
        }

        // Delete
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}