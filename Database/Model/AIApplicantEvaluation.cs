
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    [Table("AIApplicantEvaluations")]
    public class AIApplicantEvaluation : BaseModel
    {
        [Key]
        public string AIApplicantEvaluationId { get; set; } = Guid.NewGuid().ToString();

        public decimal MatchScore { get; set; }

        public decimal SkillsScore { get; set; }

        public decimal EducationScore { get; set; }

        public decimal ExperienceScore { get; set; }

        public decimal CertificationScore { get; set; }

        public int Ranking { get; set; }

        public string? Recommendation { get; set; }

        public string? MatchedSkills { get; set; }

        public string? MissingSkills { get; set; }

        public string? EvaluationSummary { get; set; }

        public string? EvaluationStatus { get; set; }
        public DateTime? EvaluatedAt { get; set; } = DateTime.UtcNow;


        [Required]
        public string ApplicationId { get; set; } = string.Empty;

        [ForeignKey(nameof(ApplicationId))]
        public Application? Application { get; set; }
    }
}
