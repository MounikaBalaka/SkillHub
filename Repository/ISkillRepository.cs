
using SkillHub.API.Models;

namespace SkillHub.API.Repository
{
    public interface ISkillRepository
    {
        IEnumerable<Skill> GetAllSkills();

        void AddSkill(Skill skill);

        bool UpdateSkill(Skill skill);
        bool DeleteSkill(int  id);
    }
}
