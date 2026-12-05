namespace SecondHandMvc.Models;

/// <summary>优惠券</summary>
public class Coupon
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal MinAmount { get; set; } = 0;
    public DateTime ExpireTime { get; set; } = DateTime.Now.AddMonths(1);
    public bool IsActive { get; set; } = true;
}
