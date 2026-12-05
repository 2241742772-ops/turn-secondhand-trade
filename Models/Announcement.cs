using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>公告</summary>
public class Announcement
{
    public int Id { get; set; }
    public string Content { get; set; } = "";

    [ForeignKey(nameof(Creator))]
    public string CreatorId { get; set; } = "";
    public ApplicationUser? Creator { get; set; }

    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
