using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

public class AnnouncementController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AnnouncementController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>公告列表（公开）</summary>
    public async Task<IActionResult> Index()
    {
        var list = await _db.Announcements
            .Include(a => a.Creator)
            .OrderByDescending(a => a.CreatedTime)
            .ToListAsync();
        ViewBag.IsAdmin = User.IsInRole("超级管理员") || User.IsInRole("商品管理员");
        return View(list);
    }

    [HttpGet]
    [Authorize(Roles = "超级管理员,商品管理员")]
    public IActionResult Create() => View();

    [HttpPost]
    [Authorize(Roles = "超级管理员,商品管理员")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            ModelState.AddModelError("", "公告内容不能为空");
            return View();
        }
        var userId = _userManager.GetUserId(User)!;
        _db.Announcements.Add(new Announcement { Content = content.Trim(), CreatorId = userId });
        await _db.SaveChangesAsync();
        TempData["Success"] = "公告已发布";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "超级管理员,商品管理员")]
    public async Task<IActionResult> Edit(int id)
    {
        var a = await _db.Announcements.FindAsync(id);
        return a == null ? NotFound() : View(a);
    }

    [HttpPost]
    [Authorize(Roles = "超级管理员,商品管理员")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string content)
    {
        var a = await _db.Announcements.FindAsync(id);
        if (a == null) return NotFound();
        a.Content = content.Trim();
        await _db.SaveChangesAsync();
        TempData["Success"] = "公告已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "超级管理员,商品管理员")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Announcements.FindAsync(id);
        if (a != null)
        {
            _db.Announcements.Remove(a);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "公告已删除";
        return RedirectToAction(nameof(Index));
    }
}
