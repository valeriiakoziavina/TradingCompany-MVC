namespace TradingCompany.MVC.Models;

public class HomeViewModel
{
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsDeliveryManager { get; set; }

    public string RoleName => IsDeliveryManager ? "Менеджер доставки" : "Клієнт";

    public string? AccessMessage => IsDeliveryManager
        ? null
        : $"Ваша роль «{RoleName}» не має доступу до функцій менеджера доставки. Зверніться до адміністратора.";
}
