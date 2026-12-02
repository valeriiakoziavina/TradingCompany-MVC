using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingCompany.BL;
using TradingCompany.MVC.Models;

namespace TradingCompany.MVC.Controllers;

[Authorize]
public class HomeController(IUserSession userSession, IMapper mapper) : Controller
{
    public IActionResult Index()
    {
        if (userSession.CurrentUser is not { } user)
            return RedirectToAction(nameof(AccountController.Login), "Account");

        return View(mapper.Map<HomeViewModel>(user));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
