using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using TradingCompany.Core.DTOs;

namespace TradingCompany.MVC.Security;

public static class UserClaims
{
    public const string DeliveryManagerRole = "DeliveryManager";
    public const string CustomerRole = "Customer";
    public const string FullNameClaim = "full_name";

    public static ClaimsPrincipal ToPrincipal(UserDto user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Login),
            new(FullNameClaim, user.FullName),
            new(ClaimTypes.MobilePhone, user.PhoneNumber),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.IsDeliveryManager ? DeliveryManagerRole : CustomerRole)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    public static UserDto? ToUser(ClaimsPrincipal? principal)
    {
        if (principal?.Identity?.IsAuthenticated != true)
            return null;

        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return null;

        return new UserDto
        {
            Id = id,
            Login = principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            FullName = principal.FindFirstValue(FullNameClaim) ?? string.Empty,
            PhoneNumber = principal.FindFirstValue(ClaimTypes.MobilePhone) ?? string.Empty,
            Email = principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            IsDeliveryManager = principal.IsInRole(DeliveryManagerRole)
        };
    }
}
