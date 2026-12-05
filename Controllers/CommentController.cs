using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;
using SecondHandMvc.ViewModels;

namespace SecondHandMvc.Controllers;

[Authorize]
public class CommentController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommentController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>我发表的评论</summary>
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var comments = await _db.Comments
            .Where(c => c.UserId == userId)
            .Include(c => c.Goods)
            .OrderByDescending(c => c.CreatedTime)
            .ToListAsync();
        return View(comments);
    }

    /// <summary>发表评论（Ajax）</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CommentCreateModel model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Json(new { success = false, message = "未登录" });
        if (string.IsNullOrWhiteSpace(model.Content))
            return Json(new { success = false, message = "评论内容不能为空" });

        _db.Comments.Add(new Comment
        {
            GoodsId = model.GoodsId,
            UserId = userId,
            Content = model.Content.Trim(),
            Rating = Math.Clamp(model.Rating, 1, 5)
        });
        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }

    /// <summary>删除评论</summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var isAdmin = User.IsInRole("超级管理员") || User.IsInRole("商品管理员");
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == id && (c.UserId == userId || isAdmin));
        if (comment != null)
        {
            _db.Comments.Remove(comment);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
