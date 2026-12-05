using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>站内通知</summary>
public class Notification
{
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string Content { get; set; } = "";
    public bool IsRead { get; set; } = false;
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
