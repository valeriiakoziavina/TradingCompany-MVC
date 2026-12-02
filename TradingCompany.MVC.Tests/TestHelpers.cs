using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Mapping;
using TradingCompany.MVC.Security;

namespace TradingCompany.MVC.Tests;

public static class TestHelpers
{
    public static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();

    public static UserDto Manager() => new()
    {
        Id = 1, Login = "manager1", FullName = "Олена Коваленко", PhoneNumber = "+380501037311",
        Email = "manager1@tradingcompany.ua", IsDeliveryManager = true
    };

    public static UserDto Customer() => new()
    {
        Id = 6, Login = "customer1", FullName = "Іван Петренко", PhoneNumber = "+380501223866",
        Email = "customer1@tradingcompany.ua", IsDeliveryManager = false
    };

    public static Mock<IAuthenticationService> AttachContext(Controller controller, ClaimsPrincipal? user = null)
    {
        var authentication = new Mock<IAuthenticationService>();
        authentication
            .Setup(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);
        authentication
            .Setup(a => a.SignOutAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        var services = new ServiceCollection();
        services.AddSingleton(authentication.Object);

        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            User = user ?? new ClaimsPrincipal(new ClaimsIdentity())
        };

        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

        var url = new Mock<IUrlHelper>();
        url.Setup(u => u.IsLocalUrl(It.IsAny<string?>())).Returns<string?>(s => s is not null && s.StartsWith('/'));
        controller.Url = url.Object;

        return authentication;
    }

    public static ClaimsPrincipal PrincipalOf(UserDto user) => UserClaims.ToPrincipal(user);
}
