using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

public class HelpController : Controller
{
    private readonly ApplicationDbContext _db;

    public HelpController(ApplicationDbContext db) => _db = db;

    /// <summary>帮助中心</summary>
    public async Task<IActionResult> Index()
    {
        ViewBag.Announcement = await _db.Announcements.OrderByDescending(a => a.CreatedTime).FirstOrDefaultAsync();
        ViewBag.CategoryCount = await _db.Categories.CountAsync();
        return View();
    }

    /// <summary>常见问题</summary>
    public async Task<IActionResult> Faq()
    {
        ViewBag.Notice = await _db.Announcements.OrderByDescending(a => a.CreatedTime).FirstOrDefaultAsync();
        return View();
    }

    /// <summary>使用指南</summary>
    public async Task<IActionResult> Guide()
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync();
        return View();
    }
}
