using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SecondHandMvc.ViewModels;

/// <summary>发布/编辑商品</summary>
public class GoodsPublishViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "请输入商品标题")]
    [StringLength(100, ErrorMessage = "标题不能超过 100 字")]
    public string Title { get; set; } = "";

    [Range(0.01, 999999, ErrorMessage = "价格必须大于 0")]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    [Required(ErrorMessage = "请选择分类")]
    public int CategoryId { get; set; }

    public List<IFormFile>? Images { get; set; }

    public List<int>? TagIds { get; set; }
}

/// <summary>下单</summary>
public class PlaceOrderViewModel
{
    [Required(ErrorMessage = "请填写收货地址")]
    public string ShippingAddress { get; set; } = "";
}
