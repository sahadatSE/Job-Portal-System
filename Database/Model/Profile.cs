using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model;

public class Profile : BaseModel
{
    public string ProfileId { get; set; } = Guid.NewGuid().ToString();
    [Required]
    public string FullName { get; set; } = string.Empty;
    [Required]
    public string Phone { get; set; } = string.Empty;
    [Required]
    public string Gender { get; set; } = string.Empty;   
    public string? PhotoPath { get; set; }
    public string? CvPath { get; set; }
    [Required]
    public DateTime DateOfBirth { get; set; }  
    public string? PresentAddress { get; set; }
    public string? PermanentAddress { get; set; }
    public string? Education { get; set; }
    public string? Skills { get; set; }
    public string? Experience { get; set; }
    public decimal? ExpectedSalary { get; set; }
    [Url]
    public string? LinkedIn { get; set; }
    [Url]   
    public string? Portfolio { get; set; }

    public string? PreferredLocation { get; set; }

    public string? PreferredJobCategory { get; set; }

    public string? PreferredJobType { get; set; }

    public string? PreferredWorkplace { get; set; }


    [Required]
    public string UserId { get; set; } = string.Empty;
    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

}
