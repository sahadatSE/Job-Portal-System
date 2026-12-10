
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    [Table("AIJobMatches")]
    public class AIJobMatch : BaseModel
    {
        [Key]
        public string AIJobMatchId { get; set; } = Guid.NewGuid().ToString();
        public decimal MatchScore { get; set; }

        public decimal SkillsScore { get; set; }

        public decimal EducationScore { get; set; }

        public decimal ExperienceScore { get; set; }

        public decimal SalaryScore { get; set; }

        public decimal LocationScore { get; set; }

        public string? MatchingSkills { get; set; }

        public string? MissingSkills { get; set; }

        public string? Explanation { get; set; }

        public DateTime? EvaluatedAt { get; set; }


        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [Required]
        public string JobId { get; set; } = string.Empty;

        [ForeignKey(nameof(JobId))]
        public Job? Job { get; set; }
    }
}
