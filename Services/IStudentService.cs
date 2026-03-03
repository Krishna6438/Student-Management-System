using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IStudentService
    {
        Task<List<Student>> SearchAsync(string? q = null);
        Task<Student?> GetAsync(int id);
        Task<(bool ok, string msg)> CreateAsync(Student student);
        Task<(bool ok, string msg)> UpdateAsync(Student student);
        Task DeleteAsync(int id);
        
    }
}