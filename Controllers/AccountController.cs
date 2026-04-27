using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UKK_RIFDAH_B.Data;
using UKK_RIFDAH_B.Helpers;
using UKK_RIFDAH_B.Services;
using UKK_RIFDAH_B.ViewModels;

namespace UKK_RIFDAH_B.Controllers;

public class AccountController(AppDbContext db, ActivityLogger activityLogger) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        if (!string.IsNullOrWhiteSpace(HttpContext.Session.GetString(SessionKeys.Role)))
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var hashedPassword = PasswordHelper.Hash(model.Password);
        var user = await db.Users.FirstOrDefaultAsync(x =>
            x.Username == model.Username &&
            x.PasswordHash == hashedPassword &&
            x.IsActive);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Username atau password salah.");
            return View(model);
        }

        HttpContext.Session.SetInt32(SessionKeys.UserId, user.Id);
        HttpContext.Session.SetString(SessionKeys.Username, user.Username);
        HttpContext.Session.SetString(SessionKeys.FullName, user.FullName);
        HttpContext.Session.SetString(SessionKeys.Role, user.Role);

        await activityLogger.LogAsync("Login", "Autentikasi", $"User {user.Username} berhasil login.");
        TempData["Success"] = $"Selamat datang, {user.FullName}.";
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Logout()
    {
        var username = HttpContext.Session.GetString(SessionKeys.Username);
        if (!string.IsNullOrWhiteSpace(username))
        {
            await activityLogger.LogAsync("Logout", "Autentikasi", $"User {username} keluar dari sistem.");
        }

        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
