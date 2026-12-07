using System.ComponentModel.DataAnnotations;

namespace Database.Model;

public class Company : BaseModel
{
    public Guid CompanyId { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    [MaxLength(4000)]
    public string? Description { get; set; }
    [Url, MaxLength(2048)]
    public string? WebsiteUrl { get; set; }
    [MaxLength(512)]
    public string? LogoStorageKey { get; set; }

}
