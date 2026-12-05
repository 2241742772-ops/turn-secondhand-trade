using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>商品举报</summary>
public class Report
{
    public int Id { get; set; }

    [ForeignKey(nameof(Goods))]
    public int GoodsId { get; set; }
    public Goods? Goods { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string Reason { get; set; } = "";

    /// <summary>状态：待处理 / 已处理 / 已驳回</summary>
    public string Status { get; set; } = "待处理";
    public string? HandleResult { get; set; }
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
