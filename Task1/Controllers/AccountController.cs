using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Task1_Auth.Models;

namespace Task1_Auth.Controllers;

public class AccountController : Controller
{
    // In-memory store: username -> password.
    // Seeded with a couple of known users so they can be authenticated.
    private static readonly Dictionary<string, string> Users = new()
    {
        ["admin"] = "admin123",
        ["luka"] = "password",
    };

    // GET: loads the form with username/password inputs and a submit button.
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    // POST: looks the user up by username and compares the passwords.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Username) ||
            !Users.TryGetValue(model.Username, out var storedPassword) ||
            storedPassword != model.Password)
        {
            model.Password = null;
            model.ErrorMessage = "Invalid username or password.";
            return View(model);
        }

        // Passwords match -> authenticate the user via a cookie.
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, model.Username!)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Home");
    }

    // Signs the user out and sends them back to the Register form.
    public async Task<IActionResult> Unregister()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Register));
    }
}
