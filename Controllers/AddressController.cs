using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandMvc.Data;
using SecondHandMvc.Models;

namespace SecondHandMvc.Controllers;

[Authorize]
public class AddressController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AddressController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>我的收货地址</summary>
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _db.Addresses.Where(a => a.UserId == userId).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Address model)
    {
        if (!ModelState.IsValid) return View(model);
        var userId = _userManager.GetUserId(User)!;
        if (model.IsDefault)
        {
            await ClearDefaultAsync(userId);
        }
        _db.Addresses.Add(new Address
        {
            UserId = userId,
            ReceiverName = model.ReceiverName,
            Phone = model.Phone,
            Detail = model.Detail,
            IsDefault = model.IsDefault
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "地址已添加";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var addr = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        return addr == null ? NotFound() : View(addr);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Address model)
    {
        var userId = _userManager.GetUserId(User)!;
        var addr = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr == null) return NotFound();

        if (model.IsDefault) await ClearDefaultAsync(userId);
        addr.ReceiverName = model.ReceiverName;
        addr.Phone = model.Phone;
        addr.Detail = model.Detail;
        addr.IsDefault = model.IsDefault;
        await _db.SaveChangesAsync();
        TempData["Success"] = "地址已更新";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var addr = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr != null)
        {
            _db.Addresses.Remove(addr);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefault(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var addr = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr != null)
        {
            await ClearDefaultAsync(userId);
            addr.IsDefault = true;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task ClearDefaultAsync(string userId)
    {
        var defaults = await _db.Addresses.Where(a => a.UserId == userId && a.IsDefault).ToListAsync();
        foreach (var d in defaults) d.IsDefault = false;
    }
}
