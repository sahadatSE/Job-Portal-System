
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Database.Model
{
    public class SavedJob : BaseModel
    {
        [Key]
        public string SavedJobId { get; set; } = Guid.NewGuid().ToString();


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
