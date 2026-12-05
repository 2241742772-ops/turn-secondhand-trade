using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;
using SecondHandMvc.ViewModels;

namespace SecondHandMvc.Controllers;

[Authorize]
public class FavoriteController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FavoriteController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>我的收藏</summary>
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var favs = await _db.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.Goods).ThenInclude(g => g!.Images)
            .OrderByDescending(f => f.CreatedTime)
            .ToListAsync();
        return View(favs);
    }

    /// <summary>收藏/取消收藏（Ajax）</summary>
    [HttpPost]
    public async Task<IActionResult> Toggle([FromBody] ToggleFavoriteModel model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Json(new { success = false, message = "未登录" });

        var existing = await _db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.GoodsId == model.GoodsId);
        bool isFavorited;
        if (existing != null)
        {
            _db.Favorites.Remove(existing);
            isFavorited = false;
        }
        else
        {
            _db.Favorites.Add(new Favorite { UserId = userId, GoodsId = model.GoodsId });
            isFavorited = true;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, isFavorited });
    }

    /// <summary>添加收藏（表单）</summary>
    [HttpPost]
    public async Task<IActionResult> Add(int goodsId)
    {
        var userId = _userManager.GetUserId(User)!;
        if (!await _db.Favorites.AnyAsync(f => f.UserId == userId && f.GoodsId == goodsId))
        {
            _db.Favorites.Add(new Favorite { UserId = userId, GoodsId = goodsId });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>取消收藏（表单）</summary>
    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        if (fav != null)
        {
            _db.Favorites.Remove(fav);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
