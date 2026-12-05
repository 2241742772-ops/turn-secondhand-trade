using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class AuditLogController : Controller
{
    private readonly ApplicationDbContext _db;

    public AuditLogController(ApplicationDbContext db) => _db = db;

    /// <summary>日志列表</summary>
    public async Task<IActionResult> Index()
    {
        var logs = await _db.AuditLogs.OrderByDescending(l => l.CreatedTime).Take(200).ToListAsync();
        return View(logs);
    }

    /// <summary>日志详情</summary>
    public async Task<IActionResult> Details(int id)
    {
        var log = await _db.AuditLogs.FindAsync(id);
        return log == null ? NotFound() : View(log);
    }

    /// <summary>清空日志</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        _db.AuditLogs.RemoveRange(_db.AuditLogs);
        await _db.SaveChangesAsync();
        TempData["Success"] = "日志已清空";
        return RedirectToAction(nameof(Index));
    }
}
