namespace SecondHandMvc.Models;

/// <summary>商品分类</summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SortOrder { get; set; } = 0;

    public ICollection<Goods> Goods { get; set; } = new List<Goods>();
}
