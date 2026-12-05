using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;
using SecondHandMvc.Services;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class UserManageController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public UserManageController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        AuditService audit)
    {
        _db = db;
        _userManager = userManager;
        _audit = audit;
    }

    /// <summary>用户列表（搜索）</summary>
    public async Task<IActionResult> Index(string? keyword)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(u => u.UserName!.Contains(keyword) || u.Email!.Contains(keyword));

        ViewBag.Keyword = keyword ?? "";
        return View(await query.OrderBy(u => u.CreatedTime).ToListAsync());
    }

    /// <summary>用户详情</summary>
    public async Task<IActionResult> Details(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        var roles = await _userManager.GetRolesAsync(user);
        ViewBag.Roles = roles;
        return View(user);
    }

    /// <summary>禁用用户</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Disable(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            user.Status = "disabled";
            await _userManager.UpdateAsync(user);
            var admin = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(_userManager.GetUserId(User) ?? "", admin?.UserName ?? "", "禁用用户", user.UserName);
            TempData["Success"] = $"已禁用用户 {user.UserName}";
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>启用用户</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enable(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            user.Status = "active";
            await _userManager.UpdateAsync(user);
            var admin = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(_userManager.GetUserId(User) ?? "", admin?.UserName ?? "", "启用用户", user.UserName);
            TempData["Success"] = $"已启用用户 {user.UserName}";
        }
        return RedirectToAction(nameof(Index));
    }
}
