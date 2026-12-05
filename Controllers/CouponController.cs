using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class CouponController : Controller
{
    private readonly ApplicationDbContext _db;

    public CouponController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Coupons.OrderBy(c => c.IsActive).ThenBy(c => c.ExpireTime).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Coupon model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError("Title", "标题不能为空");
            return View(model);
        }
        _db.Coupons.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "优惠券已添加";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _db.Coupons.FindAsync(id);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Coupon model)
    {
        var c = await _db.Coupons.FindAsync(id);
        if (c == null) return NotFound();
        c.Title = model.Title.Trim();
        c.Amount = model.Amount;
        c.MinAmount = model.MinAmount;
        c.ExpireTime = model.ExpireTime;
        c.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "优惠券已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Coupons.FindAsync(id);
        if (c != null)
        {
            _db.Coupons.Remove(c);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "优惠券已删除";
        return RedirectToAction(nameof(Index));
    }
}
