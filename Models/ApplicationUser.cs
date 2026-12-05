using Microsoft.AspNetCore.Identity;

namespace SecondHandMvc.Models;

/// <summary>
/// 用户实体（继承 IdentityUser，扩展业务字段）
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>账号状态：active / disabled（软禁用）</summary>
    public string Status { get; set; } = "active";

    /// <summary>注册时间</summary>
    public DateTime CreatedTime { get; set; } = DateTime.Now;

    /// <summary>默认收货地址</summary>
    public string? DefaultAddress { get; set; }
}
