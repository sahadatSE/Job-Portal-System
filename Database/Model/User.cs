using System.ComponentModel.DataAnnotations;


namespace Database.Model;

public class User : BaseModel
{
    [Key]
    public string UserId { get; set; } = Guid.NewGuid().ToString();
    [Required,MaxLength(40)]
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string UserEmail { get; set; } = string.Empty;
    [Required]
    public string UserPassword { get; set; } = string.Empty;    
    public bool IsActive { get; set; }
    public int RoleId { get; set; }

}
