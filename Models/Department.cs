using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace SkillHub.API.Models
{

    [Table("Department")]
    public class Department
    {
        [Key]

        [DatabaseGenerated(databaseGeneratedOption: DatabaseGeneratedOption.Identity)]
        public int DeptID { get; set; }

        [Column( TypeName ="nvarchar(100)")]
        [Required(ErrorMessage ="Department Name can't be null")]
        [StringLength(50, ErrorMessage ="Can't more than 50 charecters")]
        public string DeptName { get; set; }

        [Column (TypeName ="nvarchar(100)")]    
        [Required]
        public string DeptHead { get; set; }
    }
}
