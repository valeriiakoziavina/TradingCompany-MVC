using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TradingCompany.BL;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Controllers;
using TradingCompany.MVC.Models;
using TradingCompany.MVC.Security;

namespace TradingCompany.MVC.Tests;

[TestFixture]
public class AccountControllerTests
{
    private Mock<IAuthService> _authService = null!;
    private Mock<IUserSession> _session = null!;
    private AccountController _controller = null!;
    private Mock<IAuthenticationService> _authentication = null!;
    private ClaimsPrincipal? _signedInPrincipal;

    [SetUp]
    public void SetUp()
    {
        _authService = new Mock<IAuthService>();
        _session = new Mock<IUserSession>();
        _controller = new AccountController(_authService.Object, _session.Object);
        _authentication = TestHelpers.AttachContext(_controller);

        _signedInPrincipal = null;
        _authentication
            .Setup(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()))
            .Callback<HttpContext, string, ClaimsPrincipal, AuthenticationProperties>((_, _, principal, _) => _signedInPrincipal = principal)
            .Returns(Task.CompletedTask);
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
    }

    private void LoginSucceedsAs(UserDto user)
    {
        _authService.Setup(s => s.LoginAsync("user", "123456")).ReturnsAsync(true);
        _session.Setup(s => s.CurrentUser).Returns(user);
    }

    private ClaimsPrincipal SignedInPrincipal()
    {
        _authentication.Verify(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()), Times.Once);
        Assert.That(_signedInPrincipal, Is.Not.Null);
        return _signedInPrincipal!;
    }

    [Test]
    public void Login_Get_ReturnsViewWithReturnUrl()
    {
        var result = _controller.Login("/Delivery") as ViewResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(((LoginViewModel)result!.Model!).ReturnUrl, Is.EqualTo("/Delivery"));
    }

    [Test]
    public async Task Login_Post_InvalidModel_ReturnsViewAndDoesNotCallService()
    {
        _controller.ModelState.AddModelError(nameof(LoginViewModel.Login), "Введіть логін.");

        var result = await _controller.Login(new LoginViewModel());

        Assert.That(result, Is.TypeOf<ViewResult>());
        _authService.Verify(s => s.LoginAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task Login_Post_WrongCredentials_ShowsErrorAndClearsPassword()
    {
        _authService.Setup(s => s.LoginAsync("user", "wrong1")).ReturnsAsync(false);
        var model = new LoginViewModel { Login = "user", Password = "wrong1" };

        var result = await _controller.Login(model) as ViewResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(_controller.ModelState.IsValid, Is.False);
        Assert.That(_controller.ModelState[string.Empty]!.Errors[0].ErrorMessage, Is.EqualTo("Невірний логін або пароль."));
        Assert.That(model.Password, Is.Empty);
        _authentication.Verify(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()), Times.Never);
    }

    [Test]
    public async Task Login_Post_Manager_SignsInWithManagerRoleAndRedirectsHome()
    {
        LoginSucceedsAs(TestHelpers.Manager());

        var result = await _controller.Login(new LoginViewModel { Login = "user", Password = "123456" }) as RedirectToActionResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.ActionName, Is.EqualTo("Index"));
        Assert.That(result.ControllerName, Is.EqualTo("Home"));
        var principal = SignedInPrincipal();
        Assert.That(principal.IsInRole(UserClaims.DeliveryManagerRole), Is.True);
        Assert.That(principal.Identity!.Name, Is.EqualTo("manager1"));
    }

    [Test]
    public async Task Login_Post_CustomerWithoutPrivileges_CanStillLogIn()
    {
        LoginSucceedsAs(TestHelpers.Customer());

        var result = await _controller.Login(new LoginViewModel { Login = "user", Password = "123456" });

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
        var principal = SignedInPrincipal();
        Assert.That(principal.IsInRole(UserClaims.CustomerRole), Is.True);
        Assert.That(principal.IsInRole(UserClaims.DeliveryManagerRole), Is.False);
    }

    [Test]
    public async Task Login_Post_LocalReturnUrl_RedirectsToIt()
    {
        LoginSucceedsAs(TestHelpers.Manager());

        var result = await _controller.Login(new LoginViewModel { Login = "user", Password = "123456", ReturnUrl = "/Delivery" }) as LocalRedirectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Url, Is.EqualTo("/Delivery"));
    }

    [Test]
    public async Task Login_Post_ExternalReturnUrl_IsIgnored()
    {
        LoginSucceedsAs(TestHelpers.Manager());

        var result = await _controller.Login(new LoginViewModel { Login = "user", Password = "123456", ReturnUrl = "http://evil.com" });

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
    }

    [Test]
    public async Task Logout_SignsOutAndRedirectsToLogin()
    {
        var result = await _controller.Logout() as RedirectToActionResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.ActionName, Is.EqualTo(nameof(AccountController.Login)));
        _authService.Verify(s => s.Logout(), Times.Once);
        _authentication.Verify(a => a.SignOutAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<AuthenticationProperties>()), Times.Once);
    }

    [Test]
    public void AccessDenied_ReturnsView()
    {
        Assert.That(_controller.AccessDenied(), Is.TypeOf<ViewResult>());
    }
}
