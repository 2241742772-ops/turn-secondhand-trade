using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class OrderAdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public OrderAdminController(ApplicationDbContext db) => _db = db;

    /// <summary>全量订单</summary>
    public async Task<IActionResult> Index(string? status)
    {
        var query = _db.Orders
            .Include(o => o.Goods)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "全部")
            query = query.Where(o => o.OrderStatus == status);

        ViewBag.Status = status ?? "全部";
        var orders = await query.OrderByDescending(o => o.OrderTime).ToListAsync();
        return View(orders);
    }

    /// <summary>订单详情</summary>
    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Goods)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }

    /// <summary>标记完成</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkComplete(int id)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        order.OrderStatus = "已完成";
        order.CompleteTime = DateTime.Now;
        await _db.SaveChangesAsync();
        TempData["Success"] = "订单已标记完成";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>删除订单</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders.Include(o => o.Goods).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        if (order.Goods != null && order.Goods.Status == "已售")
            order.Goods.Status = "在售";

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        TempData["Success"] = "订单已删除";
        return RedirectToAction(nameof(Index));
    }
}
