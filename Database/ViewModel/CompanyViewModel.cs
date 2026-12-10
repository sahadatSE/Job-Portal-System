
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Database.ViewModel;

public class CompanyViewModel
{
    public string? CompanyId { get; set; }

    [Required]
    public string CompanyName { get; set; } = string.Empty;

    public IFormFile? LogoFile { get; set; }

    public string? LogoPath { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public string? Address { get; set; }

    [Url]
    public string? Website { get; set; }

    public string? Industry { get; set; }

    public string? CompanySize { get; set; }

    [EmailAddress]
    public string? ContactEmail { get; set; }

    public string? ContactPhone { get; set; }
}
