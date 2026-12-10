
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    public class Job : BaseModel
    {
        [Key]
        public string JobId { get; set; } = Guid.NewGuid().ToString();
       
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Category { get; set; }

        public string? Industry { get; set; }

        public string? Description { get; set; }

        public string? Requirements { get; set; }

        public string? RequiredSkills { get; set; }

        public string? Responsibilities { get; set; }

        public string? Salary { get; set; }

        public decimal? SalaryMin { get; set; }

        public decimal? SalaryMax { get; set; }

        public string? Location { get; set; }

        public string? Workplace { get; set; }
        public string? Experience { get; set; }

        public int? ExperienceMin { get; set; }

        public int? ExperienceMax { get; set; }

        public string? Education { get; set; }
        public string? JobType { get; set; }

        public DateTime? Deadline { get; set; }

        public int Vacancy { get; set; }
        public string Status { get; set; } = string.Empty;


        [Required]
        public string CompanyId { get; set; } = string.Empty;

        [ForeignKey(nameof(CompanyId))]
        public Company? Company { get; set; }
    }
}
