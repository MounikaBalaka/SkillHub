
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillHub.API.DTOs;
using SkillHub.API.Models;
using SkillHub.API.Repository;
using SkillHub.API.Service;
using LoginRequest = SkillHub.API.DTOs.LoginRequest;

namespace SkillHub.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthController(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            _userRepository.AddUser(user);
            return Ok("User registered");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User login)
        {
            var user = _userRepository.GetAllUsers().FirstOrDefault(u => u.Username ==login.Username && u.Password==login.Password);          
            if (user == null) return Unauthorized();

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken(user.Id);

            return Ok(new { accessToken, refreshToken });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] TokenModel model)
        {
            var refreshToken = _tokenService.GetRefreshToken(model.RefreshToken);
            if (refreshToken == null)
                return Unauthorized();

            var user =  _userRepository.GetAllUsers().FirstOrDefault(u => u.Id == refreshToken.UserId);
            if (user == null) return Unauthorized();

            var newAccessToken = _tokenService.GenerateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id);

            // Revoke the old refresh token
            _tokenService.RevokeRefreshToken(refreshToken.RefreshUserToken);

            return Ok(new { accessToken = newAccessToken, refreshToken = newRefreshToken });
        }

        //[HttpPost("login")]
        //[MapToApiVersion("1.0")]
        //public IActionResult Login([FromBody] LoginRequest request)
        //{
        //    // This assumes IUserRepository.GetAllUsers() returns Users with Email and Password properties.
        //    // Replace this with a repository method like GetByEmailAsync for efficiency and security.
        //    var user = _userRepository.GetAllUsers().FirstOrDefault(u => string.Equals(u.Email, request.Email, StringComparison.OrdinalIgnoreCase));
        //    if (user == null) return Unauthorized("Invalid credentials");

        //    // TODO: Replace plaintext check with hashed password verification (e.g., BCrypt, PBKDF2, ASP.NET Identity)
        //    var passwordMatches = (user.Password ?? "") == request.Password;
        //    if (!passwordMatches) return Unauthorized("Invalid credentials");

        //    var token = _tokenService.GenerateAccessToken(user);
        //    return Ok(new { token });
        //}
    }
}