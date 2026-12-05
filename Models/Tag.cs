namespace SecondHandMvc.Models;

/// <summary>商品标签</summary>
public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public ICollection<Goods> Goods { get; set; } = new List<Goods>();
}
