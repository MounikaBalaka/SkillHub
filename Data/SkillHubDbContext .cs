using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using SkillHub.API.DTOs;
using SkillHub.API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace SkillHub.API.Data
{
    public class SkillHubDbContext : DbContext
    {
        public SkillHubDbContext(DbContextOptions<SkillHubDbContext> options) : base(options) {
        
        }

        public DbSet<Skill> Skills { get; set; }
        public DbSet<User> Users { get; set; }
       // public DbSet<Goal> Goals { get; set; }
        public DbSet<UserSkills> UserSkills { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=SkillHubDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
            base.OnConfiguring(optionsBuilder);
        }
    }
}
