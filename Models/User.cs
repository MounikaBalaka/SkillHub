namespace SkillHub.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public int Skill_ID { get; set; }        
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Role { get; set; }
        public ICollection<RefreshToken>? RefreshTokens { get; set; }
    }
}
