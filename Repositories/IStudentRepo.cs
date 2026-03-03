using WebApplication1.Models;
namespace WebApplication1.Repositories
{
    public interface IStudentRepo
    {
        Task<List<Student>> GetAllAsync(string q = null);
        
        Task<Student?> GetAsync(int id);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        Task<List<Student>> SearchAsync(string? query);


    }
}