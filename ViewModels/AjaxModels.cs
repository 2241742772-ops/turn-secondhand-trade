namespace SecondHandMvc.ViewModels;

/// <summary>收藏切换（Ajax）</summary>
public class ToggleFavoriteModel
{
    public int GoodsId { get; set; }
}

/// <summary>发表评论（Ajax）</summary>
public class CommentCreateModel
{
    public int GoodsId { get; set; }
    public string Content { get; set; } = "";
    public int Rating { get; set; } = 5;
}
