using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>商品</summary>
public class Goods
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    /// <summary>状态：待审核 / 在售 / 已售 / 已拒绝 / 已下架</summary>
    public string Status { get; set; } = "待审核";

    public DateTime CreatedTime { get; set; } = DateTime.Now;

    public string? AuditAdminId { get; set; }
    public DateTime? AuditTime { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [ForeignKey(nameof(Seller))]
    public string SellerId { get; set; } = "";
    public ApplicationUser? Seller { get; set; }

    public ICollection<GoodsImage> Images { get; set; } = new List<GoodsImage>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
