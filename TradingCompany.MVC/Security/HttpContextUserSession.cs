using TradingCompany.BL;
using TradingCompany.Core.DTOs;

namespace TradingCompany.MVC.Security;

public class HttpContextUserSession(IHttpContextAccessor httpContextAccessor) : IUserSession
{
    private UserDto? _signedInUser;

    public UserDto? CurrentUser => _signedInUser ?? UserClaims.ToUser(httpContextAccessor.HttpContext?.User);
    public bool IsAuthenticated => CurrentUser is not null;
    public bool IsDeliveryManager => CurrentUser?.IsDeliveryManager == true;

    public void SignIn(UserDto user) => _signedInUser = user;

    public void SignOut() => _signedInUser = null;
}
