using System.Net;
using System.Net.Mail;

namespace SecondHandMvc.Services;

/// <summary>
/// 邮件服务（使用 appsettings 中的 SMTP 配置发送；未配置时仅记录日志）。
/// </summary>
public class EmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string to, string subject, string body)
    {
        var host = _config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogWarning("未配置 SMTP，无法发送邮件。收件人={To} 主题={Subject} 正文={Body}", to, subject, body);
            return false;
        }

        try
        {
            using var client = new SmtpClient(host, int.Parse(_config["Smtp:Port"] ?? "587"))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_config["Smtp:User"], _config["Smtp:Pass"])
            };
            var msg = new MailMessage(_config["Smtp:User"]!, to, subject, body) { IsBodyHtml = false };
            await client.SendMailAsync(msg);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "邮件发送失败");
            return false;
        }
    }
}
