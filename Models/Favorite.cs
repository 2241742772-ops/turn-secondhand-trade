using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>商品收藏</summary>
public class Favorite
{
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [ForeignKey(nameof(Goods))]
    public int GoodsId { get; set; }
    public Goods? Goods { get; set; }

    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
