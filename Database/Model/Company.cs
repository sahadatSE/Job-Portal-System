
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Database.Model
{
    public class Company : BaseModel
    {
        [Key]
        public string CompanyId { get; set; } = Guid.NewGuid().ToString();


        [Required]
        public string CompanyName { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public string? Description { get; set; }
        [Required]
        public string Address { get; set; } = string.Empty;    
        [Required]
        public string Website { get; set; } = string.Empty;
        [Required]
        public string Industry { get; set; } = string.Empty; 
        public string? CompanySize { get; set; }
        [Required]
        public string ContactEmail { get; set; } = string.Empty;
        [Required]
        public string ContactPhone { get; set; } = string.Empty;
        public bool Verified { get; set; }
        public string  VerificationStatus { get; set; } = string.Empty; 

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
