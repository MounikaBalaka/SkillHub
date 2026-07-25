using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillHub.API.Models;
using SkillHub.API.Repository;

namespace SkillHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillRepository _skillRepository;

        public SkillsController(ISkillRepository skillRepository)
        {

            _skillRepository = skillRepository;
        }

        [HttpGet]
        public IActionResult GetSkills() => Ok(_skillRepository.GetAllSkills());
        [HttpPost]
        public IActionResult AddSkill(Skill skill)
        {
            _skillRepository.AddSkill(skill);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateSkill(Skill skill)
        {
            var res = _skillRepository.UpdateSkill(skill);

            if (res) return Ok();
            return NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSkill(int id)
        {
            var res = _skillRepository.DeleteSkill (id);
            if (res) return Ok();
            return NotFound();
        }
    }
}
