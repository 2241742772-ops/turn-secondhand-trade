using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class CategoryController : Controller
{
    private readonly ApplicationDbContext _db;

    public CategoryController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            ModelState.AddModelError("Name", "分类名称不能为空");
            return View(model);
        }
        _db.Categories.Add(new Category { Name = model.Name.Trim(), SortOrder = model.SortOrder });
        await _db.SaveChangesAsync();
        TempData["Success"] = "分类已添加";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category model)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c == null) return NotFound();
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            ModelState.AddModelError("Name", "分类名称不能为空");
            return View(model);
        }
        c.Name = model.Name.Trim();
        c.SortOrder = model.SortOrder;
        await _db.SaveChangesAsync();
        TempData["Success"] = "分类已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Categories.Include(x => x.Goods).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        if (c.Goods.Any())
        {
            TempData["Error"] = "该分类下还有商品，无法删除";
            return RedirectToAction(nameof(Index));
        }
        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();
        TempData["Success"] = "分类已删除";
        return RedirectToAction(nameof(Index));
    }
}
