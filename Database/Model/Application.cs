
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Database.Model
{
    public class Application : BaseModel
    {
        [Key]
        public string ApplicationId { get; set; } = Guid.NewGuid().ToString();
        public string? CoverLetter { get; set; }

        public decimal? ExpectedSalary { get; set; }

        public string Status { get; set; } = string.Empty;  

        [Required]
        public string JobId { get; set; } = string.Empty;

        [ForeignKey(nameof(JobId))]
        public Job? Job { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
