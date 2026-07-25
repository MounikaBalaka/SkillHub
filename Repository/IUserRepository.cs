using SkillHub.API.DTOs;
using SkillHub.API.Models;

namespace SkillHub.API.Repository
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAllUsers();
        void AddUser(User user);
        User GetUser(int id);
        bool UpdateUser(User user);
        bool DeleteUser(int id);
       Task<List<UserSkills>> GetAllskilledUser(int id);

        // Interfaces can have default implementations using the default keyword: 
        void print() { Console.WriteLine("Default implementation"); }
    }
}
