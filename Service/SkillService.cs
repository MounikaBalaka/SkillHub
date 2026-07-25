using Microsoft.EntityFrameworkCore;
using SkillHub.API.Data;
using SkillHub.API.Models;
using SkillHub.API.Repository;

namespace SkillHub.API.Service
{
    public class SkillService : ISkillRepository
    {
        private readonly SkillHubDbContext _context;

        public SkillService(SkillHubDbContext context)
        {
            _context = context;
        }

        public void AddSkill(Skill skill)
        {
            _context.Skills.Add(skill);
            _context.SaveChanges();
        }

        public IEnumerable<Skill> GetAllSkills()
        {
            return _context.Skills.AsNoTracking().ToList();
        }
        public Skill GetSkill(int id)
        {
            return _context.Skills.AsNoTracking().FirstOrDefault(s => s.Id == id)!;
        }
        public bool UpdateSkill(Skill skill)
        {
            return _context.Update(skill).State == EntityState.Modified && _context.SaveChanges() > 0;
        }
        public bool DeleteSkill(int id)
        {
            _context.Remove(_context.Skills.FirstOrDefault(s => s.Id == id));
            return _context.SaveChanges() > 0;


        }

    }
}
