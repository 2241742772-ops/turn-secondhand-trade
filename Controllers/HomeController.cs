using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;

namespace SecondHandMvc.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Banners = await _db.Banners.Where(b => b.IsActive).OrderBy(b => b.SortOrder).ToListAsync();
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync();
        ViewBag.LatestGoods = await _db.Goods
            .Where(g => g.Status == "在售")
            .OrderByDescending(g => g.CreatedTime)
            .Take(8)
            .Include(g => g.Images)
            .Include(g => g.Category)
            .ToListAsync();
        ViewBag.Announcement = await _db.Announcements.OrderByDescending(a => a.CreatedTime).FirstOrDefaultAsync();
        ViewBag.GoodsCount = await _db.Goods.CountAsync(g => g.Status == "在售");
        ViewBag.UserCount = await _db.Users.CountAsync();
        return View();
    }

    public IActionResult About() => View();

    public IActionResult Contact() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
