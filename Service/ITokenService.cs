using SkillHub.API.Models;

namespace SkillHub.API.Service
{
    public interface ITokenService
    {
        string GenerateAccessToken(Models.User user);
        string GenerateRefreshToken(int userId);
        RefreshToken GetRefreshToken(string refreshToken);
        void RevokeRefreshToken(string refreshToken);
    }
}