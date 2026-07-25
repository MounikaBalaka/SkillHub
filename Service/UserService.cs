using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SkillHub.API.Data;
using SkillHub.API.DTOs;
using SkillHub.API.Models;
using SkillHub.API.Repository;

namespace SkillHub.API.Service
{
    public class UserService : IUserRepository
    {
        //private readonly IMemoryCache _cache;
        private readonly SkillHubDbContext _context;
        //public UserService(SkillHubDbContext context, IMemoryCache cache)
        public UserService(SkillHubDbContext context)
        {
            _context = context;
            //_cache = cache;
        }

        public void AddUser(User user)
        {
            
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public bool DeleteUser(int id)
        {
            return _context.Users.Remove(_context.Users.Find(id)!) != null && _context.SaveChanges() > 0;
        }

        public IEnumerable<User> GetAllUsers()
        {
            //if(_cache.TryGetValue("Users", out List<User> cachedUsers))
            //{
            //    return cachedUsers;
            //}

            // Use Asnotracking for read-only to improve performance (No changes tracking)
            var result = _context.Users.Include(u=>u.RefreshTokens).AsNoTracking().ToList();
           // _cache.Set("Users", result, TimeSpan.FromMinutes(10)); // Cache for 10 minutes
            return result;
        }

        public User GetUser(int id)
        {
            return _context.Users.Include(u=>u.RefreshTokens).AsNoTracking().FirstOrDefault(usr => usr.Id == id)!;
        }

        public bool UpdateUser(User user)
        {
            return _context.Update(user).State == EntityState.Modified && _context.SaveChanges()>0;
        }
        public async Task<List<UserSkills>> GetAllskilledUser(int id)
        {
            // Fix: Use _context.Set<UserSkills>() to access the DbSet for raw SQL queries
            return await _context.Set<UserSkills>()
                .FromSqlRaw("EXEC GetSkilledUser {0}", id)
                .ToListAsync();
        }
    }
}
