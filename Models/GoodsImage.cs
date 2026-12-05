using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>商品图片（一商品多图）</summary>
public class GoodsImage
{
    public int Id { get; set; }

    [ForeignKey(nameof(Goods))]
    public int GoodsId { get; set; }
    public Goods? Goods { get; set; }

    public string Url { get; set; } = "";
    public int SortOrder { get; set; } = 1;
    public DateTime UploadTime { get; set; } = DateTime.Now;
}
