using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class TagController : Controller
{
    private readonly ApplicationDbContext _db;

    public TagController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Tags.OrderBy(t => t.Name).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("", "标签名不能为空");
            return View();
        }
        _db.Tags.Add(new Tag { Name = name.Trim() });
        await _db.SaveChangesAsync();
        TempData["Success"] = "标签已添加";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var t = await _db.Tags.FindAsync(id);
        return t == null ? NotFound() : View(t);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name)
    {
        var t = await _db.Tags.FindAsync(id);
        if (t == null) return NotFound();
        t.Name = name.Trim();
        await _db.SaveChangesAsync();
        TempData["Success"] = "标签已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Tags.FindAsync(id);
        if (t != null)
        {
            _db.Tags.Remove(t);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "标签已删除";
        return RedirectToAction(nameof(Index));
    }
}
