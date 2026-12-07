using System.ComponentModel.DataAnnotations;

namespace Database.Model;

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
   public bool IsActive { get; set; } 
}
