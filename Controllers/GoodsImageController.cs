using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize]
public class GoodsImageController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public GoodsImageController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    /// <summary>上传商品图片（Ajax）</summary>
    [HttpPost]
    public async Task<IActionResult> Upload(int goodsId, IFormFile file)
    {
        var userId = _userManager.GetUserId(User);
        var goods = await _db.Goods.FirstOrDefaultAsync(g => g.Id == goodsId && g.SellerId == userId);
        if (goods == null) return Json(new { success = false, message = "无权操作" });
        if (file == null || file.Length <= 0) return Json(new { success = false, message = "未选择文件" });
        if (file.Length > 3 * 1024 * 1024) return Json(new { success = false, message = "图片不能超过 3MB" });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".bmp" or ".gif"))
            return Json(new { success = false, message = "不支持的图片格式" });

        var dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"goods_{goodsId}_{Guid.NewGuid():N}{ext}";
        await using (var fs = new FileStream(Path.Combine(dir, name), FileMode.Create))
            await file.CopyToAsync(fs);

        var maxSort = await _db.GoodsImages.Where(i => i.GoodsId == goodsId).MaxAsync(i => (int?)i.SortOrder) ?? 0;
        _db.GoodsImages.Add(new GoodsImage { GoodsId = goodsId, Url = "/uploads/" + name, SortOrder = maxSort + 1 });
        await _db.SaveChangesAsync();

        return Json(new { success = true, url = "/uploads/" + name });
    }

    /// <summary>删除商品图片（Ajax）</summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        var img = await _db.GoodsImages
            .Include(i => i.Goods)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (img == null || img.Goods?.SellerId != userId)
            return Json(new { success = false, message = "无权操作" });

        _db.GoodsImages.Remove(img);
        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }

    /// <summary>设为封面（Ajax）</summary>
    [HttpPost]
    public async Task<IActionResult> SetCover(int id)
    {
        var userId = _userManager.GetUserId(User);
        var img = await _db.GoodsImages
            .Include(i => i.Goods)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (img == null || img.Goods?.SellerId != userId)
            return Json(new { success = false, message = "无权操作" });

        var images = await _db.GoodsImages.Where(i => i.GoodsId == img.GoodsId).ToListAsync();
        var cover = images.OrderBy(i => i.SortOrder).FirstOrDefault(i => i.Id == id) ?? img;
        cover.SortOrder = images.Min(i => i.SortOrder) - 1;
        await _db.SaveChangesAsync();

        return Json(new { success = true });
    }
}
