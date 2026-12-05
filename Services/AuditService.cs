using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Services;

/// <summary>操作审计日志</summary>
public class AuditService
{
    private readonly ApplicationDbContext _db;

    public AuditService(ApplicationDbContext db) => _db = db;

    public async Task LogAsync(string userId, string userName, string action, string? detail = null)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            UserName = userName,
            Action = action,
            Detail = detail,
            CreatedTime = DateTime.Now
        });
        await _db.SaveChangesAsync();
    }
}
