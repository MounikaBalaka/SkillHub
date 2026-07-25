using Microsoft.EntityFrameworkCore;
using SkillHub.API.Data;
using SkillHub.API.Models;
using SkillHub.API.Repository;

namespace SkillHub.API.Service
{
    //public class GoalService: IGoalRepository
    //{
    //    private readonly SkillHubDbContext _context;

    //    public GoalService(SkillHubDbContext context)
    //    {
    //        _context = context;
    //    }

    //    public void AddGoal(Goal goal)
    //    {
    //        //_context.Goals.Add(goal);
    //        _context.SaveChanges();
    //    }

    //    public bool DeleteGoal(int goalId)
    //    {
    //      //  _context.Goals.Remove(_context.Goals.Find(goalId)!);
    //        return _context.SaveChanges() > 0;
    //    }

    //    //public IEnumerable<Goal> GetAllGoals()
    //    //{
    //    //    return _context.Goals.AsNoTracking().ToList();
    //    //}

    //    //public Goal GetAllGoals(int id)
    //    //{
    //    //    return _context.Goals.AsNoTracking().FirstOrDefault(g => g.Id == id)!;
    //    //}

    //    public bool UpdateGoal(Goal goal)
    //    {
    //        return _context.Update(goal).State==EntityState.Modified && _context.SaveChanges() > 0;
    //    }
    //}
}
