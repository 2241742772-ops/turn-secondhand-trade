using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>订单</summary>
public class Order
{
    public int Id { get; set; }

    [ForeignKey(nameof(Goods))]
    public int GoodsId { get; set; }
    public Goods? Goods { get; set; }

    [ForeignKey(nameof(Buyer))]
    public string BuyerId { get; set; } = "";
    public ApplicationUser? Buyer { get; set; }

    [ForeignKey(nameof(Seller))]
    public string SellerId { get; set; } = "";
    public ApplicationUser? Seller { get; set; }

    /// <summary>状态：待付款 / 待收货 / 已完成 / 已取消</summary>
    public string OrderStatus { get; set; } = "待付款";

    public DateTime OrderTime { get; set; } = DateTime.Now;
    public DateTime? CompleteTime { get; set; }

    public string ShippingAddress { get; set; } = "";
    public decimal DealPrice { get; set; }
}
