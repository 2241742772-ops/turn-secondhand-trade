using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

public class GoodsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public GoodsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>商品列表：分类筛选 + 关键字搜索 + 分页</summary>
    public async Task<IActionResult> Index(int? categoryId, string? keyword, int page = 1)
    {
        const int pageSize = 12;

        var query = _db.Goods.Where(g => g.Status == "在售");
        if (categoryId is > 0)
            query = query.Where(g => g.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(g => g.Title.Contains(keyword));

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var goods = await query
            .OrderByDescending(g => g.CreatedTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(g => g.Images)
            .Include(g => g.Category)
            .ToListAsync();

        ViewBag.Categories = await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync();
        ViewBag.CategoryId = categoryId ?? 0;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.Total = total;

        return View(goods);
    }

    /// <summary>商品详情（含评论、收藏状态）</summary>
    public async Task<IActionResult> Details(int id)
    {
        var goods = await _db.Goods
            .Include(g => g.Category)
            .Include(g => g.Seller)
            .Include(g => g.Images)
            .Include(g => g.Comments).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (goods == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        ViewBag.IsFavorited = userId != null &&
            await _db.Favorites.AnyAsync(f => f.UserId == userId && f.GoodsId == id);

        return View(goods);
    }
}
