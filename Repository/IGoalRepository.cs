using SkillHub.API.Models;

namespace SkillHub.API.Repository
{
    public interface IGoalRepository
    {
        IEnumerable<Goal> GetAllGoals();
        Goal GetAllGoals(int id);

        void AddGoal(Goal goal);

        bool UpdateGoal(Goal goal);

        bool DeleteGoal(int goalId);
    }
}
