using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class BannerController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public BannerController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.Banners.OrderBy(b => b.SortOrder).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Banner model, IFormFile? image)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError("Title", "标题不能为空");
            return View(model);
        }

        if (image != null)
        {
            var url = await SaveImageAsync(image);
            if (url != null) model.ImageUrl = url;
        }

        _db.Banners.Add(new Banner
        {
            Title = model.Title.Trim(),
            ImageUrl = model.ImageUrl,
            LinkUrl = model.LinkUrl,
            SortOrder = model.SortOrder,
            IsActive = model.IsActive
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "轮播图已添加";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var b = await _db.Banners.FindAsync(id);
        return b == null ? NotFound() : View(b);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Banner model, IFormFile? image)
    {
        var b = await _db.Banners.FindAsync(id);
        if (b == null) return NotFound();

        b.Title = model.Title.Trim();
        b.LinkUrl = model.LinkUrl;
        b.SortOrder = model.SortOrder;
        b.IsActive = model.IsActive;
        if (image != null)
        {
            var url = await SaveImageAsync(image);
            if (url != null) b.ImageUrl = url;
        }
        await _db.SaveChangesAsync();
        TempData["Success"] = "轮播图已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await _db.Banners.FindAsync(id);
        if (b != null)
        {
            _db.Banners.Remove(b);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "轮播图已删除";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        if (file.Length <= 0 || file.Length > 3 * 1024 * 1024) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp")) return null;

        var dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"banner_{Guid.NewGuid():N}{ext}";
        await using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
        await file.CopyToAsync(fs);
        return "/uploads/" + name;
    }
}
