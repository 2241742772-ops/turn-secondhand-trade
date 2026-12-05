using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员")]
public class RoleController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _db;

    public RoleController(RoleManager<IdentityRole> roleManager, ApplicationDbContext db)
    {
        _roleManager = roleManager;
        _db = db;
    }

    /// <summary>角色列表</summary>
    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var counts = new Dictionary<string, int>();
        foreach (var r in roles)
            counts[r.Name!] = await _db.UserRoles.CountAsync(ur => ur.RoleId == r.Id);
        ViewBag.Counts = counts;
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("", "角色名不能为空");
            return View();
        }
        var result = await _roleManager.CreateAsync(new IdentityRole(name.Trim()));
        if (result.Succeeded)
        {
            TempData["Success"] = "角色已创建";
            return RedirectToAction(nameof(Index));
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        return role == null ? NotFound() : View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string name)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();
        role.Name = name.Trim();
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded)
        {
            TempData["Success"] = "角色已更新";
            return RedirectToAction(nameof(Index));
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();
        var inUse = await _db.UserRoles.AnyAsync(ur => ur.RoleId == id);
        if (inUse)
        {
            TempData["Error"] = "该角色下还有用户，无法删除";
            return RedirectToAction(nameof(Index));
        }
        await _roleManager.DeleteAsync(role);
        TempData["Success"] = "角色已删除";
        return RedirectToAction(nameof(Index));
    }
}
