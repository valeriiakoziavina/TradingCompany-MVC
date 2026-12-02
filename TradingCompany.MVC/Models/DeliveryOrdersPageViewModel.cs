using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradingCompany.MVC.Models;

public class DeliveryOrdersPageViewModel
{
    public OrderFilterViewModel Filter { get; set; } = new();
    public List<DeliveryOrderViewModel> Orders { get; set; } = [];
    public List<SelectListItem> Statuses { get; set; } = [];
    public List<SelectListItem> SortOptions { get; set; } = [];
    public int TotalCount { get; set; }
}
