using System.ComponentModel.DataAnnotations;

namespace Database.Model;

public abstract class BaseModel
{
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedDate { get; set; }
    [StringLength(128)]
    public string? CreatedBy { get; set; }
    [StringLength(128)]
    public string? UpdatedBy { get; set; }
}
