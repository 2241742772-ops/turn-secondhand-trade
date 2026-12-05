using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>站内私信</summary>
public class Message
{
    public int Id { get; set; }

    [ForeignKey(nameof(Sender))]
    public string SenderId { get; set; } = "";
    public ApplicationUser? Sender { get; set; }

    [ForeignKey(nameof(Receiver))]
    public string ReceiverId { get; set; } = "";
    public ApplicationUser? Receiver { get; set; }

    public string Content { get; set; } = "";
    public bool IsRead { get; set; } = false;
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
