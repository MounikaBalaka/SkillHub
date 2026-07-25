namespace SkillHub.API.DTOs
{
    public class UserSkills
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Skill_ID { get; set; }
        public string Name { get; set; } = string.Empty;

    }
}
