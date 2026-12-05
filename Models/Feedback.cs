using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>意见反馈</summary>
public class Feedback
{
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string Content { get; set; } = "";
    public string? Contact { get; set; }

    /// <summary>状态：待处理 / 已处理</summary>
    public string Status { get; set; } = "待处理";
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
