using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize]
public class TransactionController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public TransactionController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>交易记录（已完成订单）</summary>
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var records = await _db.Orders
            .Where(o => o.OrderStatus == "已完成" && (o.BuyerId == userId || o.SellerId == userId))
            .Include(o => o.Goods)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .OrderByDescending(o => o.CompleteTime)
            .ToListAsync();
        return View(records);
    }

    /// <summary>交易详情</summary>
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var order = await _db.Orders
            .Include(o => o.Goods)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .FirstOrDefaultAsync(o => o.Id == id && (o.BuyerId == userId || o.SellerId == userId));
        if (order == null) return NotFound();
        return View(order);
    }

    /// <summary>交易统计</summary>
    public async Task<IActionResult> Summary()
    {
        var userId = _userManager.GetUserId(User)!;
        ViewBag.BoughtCount = await _db.Orders.CountAsync(o => o.BuyerId == userId && o.OrderStatus == "已完成");
        ViewBag.SoldCount = await _db.Orders.CountAsync(o => o.SellerId == userId && o.OrderStatus == "已完成");
        ViewBag.Spent = await _db.Orders.Where(o => o.BuyerId == userId && o.OrderStatus == "已完成").SumAsync(o => (decimal?)o.DealPrice) ?? 0;
        ViewBag.Earned = await _db.Orders.Where(o => o.SellerId == userId && o.OrderStatus == "已完成").SumAsync(o => (decimal?)o.DealPrice) ?? 0;
        return View();
    }
}
