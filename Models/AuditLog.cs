using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>操作日志</summary>
public class AuditLog
{
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string UserName { get; set; } = "";
    public string Action { get; set; } = "";
    public string? Detail { get; set; }
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
