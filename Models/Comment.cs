using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>商品评论</summary>
public class Comment
{
    public int Id { get; set; }

    [ForeignKey(nameof(Goods))]
    public int GoodsId { get; set; }
    public Goods? Goods { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string Content { get; set; } = "";
    public int Rating { get; set; } = 5;
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
