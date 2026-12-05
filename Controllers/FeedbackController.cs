using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize]
public class FeedbackController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FeedbackController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>反馈列表（管理员看全部，普通用户看自己）</summary>
    public async Task<IActionResult> Index()
    {
        var isAdmin = User.IsInRole("超级管理员") || User.IsInRole("商品管理员");
        IQueryable<Feedback> query = _db.Feedbacks.Include(f => f.User);
        if (!isAdmin)
        {
            var userId = _userManager.GetUserId(User);
            query = query.Where(f => f.UserId == userId);
        }
        ViewBag.IsAdmin = isAdmin;
        var list = await query.OrderByDescending(f => f.CreatedTime).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string content, string? contact)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            ModelState.AddModelError("", "反馈内容不能为空");
            return View();
        }

        var userId = _userManager.GetUserId(User)!;
        _db.Feedbacks.Add(new Feedback
        {
            UserId = userId,
            Content = content.Trim(),
            Contact = contact,
            Status = "待处理"
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "反馈已提交，感谢你的建议！";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>处理反馈（管理员）</summary>
    [HttpPost]
    [Authorize(Roles = "超级管理员,商品管理员")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Handle(int id)
    {
        var fb = await _db.Feedbacks.FirstOrDefaultAsync(f => f.Id == id);
        if (fb != null)
        {
            fb.Status = "已处理";
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
