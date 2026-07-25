using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillHub.API.Repository;

namespace SkillHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalRepository _goalService;
        public GoalsController(IGoalRepository goalService)
        {
            _goalService = goalService;
        }
        [HttpGet]
        public IActionResult GetGoals() => Ok(_goalService.GetAllGoals());

        [HttpGet("{id}")]
        public IActionResult GetGoal(int id) => Ok(_goalService.GetAllGoals(id));

        [HttpPost]
        public IActionResult AddGoal([FromBody] Models.Goal goal)
        {
            _goalService.AddGoal(goal);
            return Ok();
            
        }

        [HttpPut]
        public IActionResult UpdateGoal([FromBody] Models.Goal goal)
        {
            if (_goalService.UpdateGoal(goal))
                return Ok();
            return BadRequest();
            
        }

        [HttpDelete("{id}")]
        public IActionResult deteleGoal(int id)
        {
            if (_goalService.DeleteGoal(id))
                return Ok();
            return BadRequest();
        }
    }
}
