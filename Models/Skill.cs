namespace SkillHub.API.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Proficiency { get; set; } // 1 to 10 scale
    }
}
