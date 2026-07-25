using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillHub.API.Repository;

namespace SkillHub.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]

    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("GetUsers")]
        public IActionResult GetUsers() => Ok(_userRepository.GetAllUsers());

        [HttpGet("{id}")]
        public IActionResult GetuserbyId(int id)
        {
           return Ok(_userRepository.GetUser(id));
        }
        [HttpPost]
        public IActionResult AddUser([FromBody] Models.User user)
        {
            _userRepository.AddUser(user);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateUser([FromBody] Models.User user)
        {
            var res = _userRepository.UpdateUser(user);
            if (res) return Ok();
            return NotFound();
        }
        [HttpPatch]
        public IActionResult EditUser([FromBody] Models.User user)
        {
            var res = _userRepository.UpdateUser(user);
            if (res) return Ok();
            return NotFound();

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUSer(int id)
        {
            var res = _userRepository.DeleteUser(id);
            if (res) return Ok();
            return NotFound();
        }

        [HttpGet("skills/{id}")]
        public async Task<IActionResult> GetSkilledUsers(int id)
        {
            return Ok(await _userRepository.GetAllskilledUser(id));
        }
    }
}
