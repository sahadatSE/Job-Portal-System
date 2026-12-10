
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Database.ViewModel;

public class ProfileViewModel
{
    public string? ProfileId { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    public DateTime? DateOfBirth { get; set; }

    public IFormFile? PhotoFile { get; set; }

    public IFormFile? CvFile { get; set; }

    public string? PhotoPath { get; set; }

    public string? CvPath { get; set; }

    public string? PresentAddress { get; set; }

    public string? PermanentAddress { get; set; }

    public string? Education { get; set; }

    public string? Skills { get; set; }

    public string? Experience { get; set; }

    public decimal? ExpectedSalary { get; set; }

    public string? PreferredLocation { get; set; }

    public string? PreferredJobCategory { get; set; }

    public string? PreferredJobType { get; set; }

    public string? PreferredWorkplace { get; set; }

    [Url]
    public string? LinkedIn { get; set; }

    [Url]
    public string? Portfolio { get; set; }
}
