
using System;
using System.ComponentModel.DataAnnotations;

namespace Database.ViewModel;

public class JobViewModel
{
    public string? JobId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Category { get; set; }

    public string? Industry { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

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

    [Range(1, int.MaxValue)]
    public int Vacancy { get; set; }
}
