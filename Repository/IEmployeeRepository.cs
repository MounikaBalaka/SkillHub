using SkillHub.API.Models;

namespace SkillHub.API.Repository
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAll();
        Task Add(Employee emp);
        Task Update(Employee emp);
        Task Delete(int id);
    }
}
