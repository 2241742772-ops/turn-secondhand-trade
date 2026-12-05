using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

[Authorize(Roles = "超级管理员,商品管理员")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db) => _db = db;

    /// <summary>后台仪表盘</summary>
    public async Task<IActionResult> Index()
    {
        ViewBag.GoodsCount = await _db.Goods.CountAsync();
        ViewBag.OnSaleCount = await _db.Goods.CountAsync(g => g.Status == "在售");
        ViewBag.PendingAudit = await _db.Goods.CountAsync(g => g.Status == "待审核");
        ViewBag.UserCount = await _db.Users.CountAsync();
        ViewBag.OrderCount = await _db.Orders.CountAsync();
        ViewBag.CompletedOrder = await _db.Orders.CountAsync(o => o.OrderStatus == "已完成");
        ViewBag.ReportCount = await _db.Reports.CountAsync(r => r.Status == "待处理");
        ViewBag.AnnouncementCount = await _db.Announcements.CountAsync();
        return View();
    }

    /// <summary>最新订单</summary>
    public async Task<IActionResult> Orders()
    {
        var orders = await _db.Orders
            .Include(o => o.Goods)
            .Include(o => o.Buyer)
            .OrderByDescending(o => o.OrderTime)
            .Take(20)
            .ToListAsync();
        return View(orders);
    }

    /// <summary>最新商品</summary>
    public async Task<IActionResult> Goods()
    {
        var goods = await _db.Goods
            .Include(g => g.Category)
            .Include(g => g.Seller)
            .OrderByDescending(g => g.CreatedTime)
            .Take(20)
            .ToListAsync();
        return View(goods);
    }
}
