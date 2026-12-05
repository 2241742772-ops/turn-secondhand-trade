using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize]
public class MessageController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public MessageController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>我的收件箱</summary>
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var messages = await _db.Messages
            .Where(m => m.ReceiverId == userId)
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedTime)
            .ToListAsync();
        return View(messages);
    }

    [HttpGet]
    public IActionResult Send() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string receiverName, string content)
    {
        if (string.IsNullOrWhiteSpace(receiverName) || string.IsNullOrWhiteSpace(content))
        {
            ModelState.AddModelError("", "收件人和内容不能为空");
            return View();
        }

        var receiver = await _userManager.FindByNameAsync(receiverName.Trim());
        if (receiver == null)
        {
            ModelState.AddModelError("", "收件人不存在");
            return View();
        }

        var senderId = _userManager.GetUserId(User)!;
        _db.Messages.Add(new Message
        {
            SenderId = senderId,
            ReceiverId = receiver.Id,
            Content = content.Trim()
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "私信已发送";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>回复私信</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int messageId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["Error"] = "内容不能为空";
            return RedirectToAction(nameof(Index));
        }

        var userId = _userManager.GetUserId(User)!;
        var original = await _db.Messages.FirstOrDefaultAsync(m => m.Id == messageId && m.ReceiverId == userId);
        if (original == null) return NotFound();

        _db.Messages.Add(new Message
        {
            SenderId = userId,
            ReceiverId = original.SenderId,
            Content = content.Trim()
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "回复已发送";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>删除私信</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var msg = await _db.Messages.FirstOrDefaultAsync(m => m.Id == id && m.ReceiverId == userId);
        if (msg != null)
        {
            _db.Messages.Remove(msg);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
