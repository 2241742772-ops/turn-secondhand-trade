using System.ComponentModel.DataAnnotations;

namespace SecondHandMvc.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "请输入用户名")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "请输入密码")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "请输入用户名")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "用户名长度 2-30 个字符")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "请输入密码")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "密码至少 4 位")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "两次密码输入不一致")]
    public string ConfirmPassword { get; set; } = "";

    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "手机号格式不正确")]
    public string? Phone { get; set; }
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "请输入邮箱")]
    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    public string Email { get; set; } = "";
}

public class ResetPasswordViewModel
{
    public string Email { get; set; } = "";
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "请输入新密码")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 4)]
    public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "两次密码输入不一致")]
    public string ConfirmPassword { get; set; } = "";
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "请输入当前密码")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "请输入新密码")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 4)]
    public string NewPassword { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "两次密码输入不一致")]
    public string ConfirmNewPassword { get; set; } = "";
}
