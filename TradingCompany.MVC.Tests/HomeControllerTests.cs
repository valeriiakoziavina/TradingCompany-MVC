using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TradingCompany.BL;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Controllers;
using TradingCompany.MVC.Models;

namespace TradingCompany.MVC.Tests;

[TestFixture]
public class HomeControllerTests
{
    private Mock<IUserSession> _session = null!;
    private HomeController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _session = new Mock<IUserSession>();
        _controller = new HomeController(_session.Object, TestHelpers.CreateMapper());
        TestHelpers.AttachContext(_controller);
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
    }

    [Test]
    public void HomeController_RequiresAuthentication()
    {
        Assert.That(typeof(HomeController).GetCustomAttributes(typeof(AuthorizeAttribute), true), Is.Not.Empty);
    }

    [Test]
    public void Index_Manager_ShowsRoleWithoutAccessMessage()
    {
        _session.Setup(s => s.CurrentUser).Returns(TestHelpers.Manager());

        var model = (HomeViewModel)((ViewResult)_controller.Index()).Model!;

        Assert.Multiple(() =>
        {
            Assert.That(model.FullName, Is.EqualTo("Олена Коваленко"));
            Assert.That(model.IsDeliveryManager, Is.True);
            Assert.That(model.RoleName, Is.EqualTo("Менеджер доставки"));
            Assert.That(model.AccessMessage, Is.Null);
        });
    }

    [Test]
    public void Index_Customer_ShowsAccessMessage()
    {
        _session.Setup(s => s.CurrentUser).Returns(TestHelpers.Customer());

        var model = (HomeViewModel)((ViewResult)_controller.Index()).Model!;

        Assert.That(model.IsDeliveryManager, Is.False);
        Assert.That(model.AccessMessage, Does.Contain("не має доступу"));
    }

    [Test]
    public void Index_NoUser_RedirectsToLogin()
    {
        _session.Setup(s => s.CurrentUser).Returns((UserDto?)null);

        var result = _controller.Index() as RedirectToActionResult;

        Assert.That(result!.ControllerName, Is.EqualTo("Account"));
        Assert.That(result.ActionName, Is.EqualTo("Login"));
    }
}
