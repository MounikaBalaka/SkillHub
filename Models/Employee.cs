using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillHub.API.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }

        [ForeignKey(nameof(Skill))]
        [Required(ErrorMessage ="Skill Id is mandatory")]
        public int skillid { get; set; }
        public Skill skill { get; set; }
        public ICollection<Skill> skills { get; set; }
        public ICollection<Goal> Goals { get; set; }

    }
}
