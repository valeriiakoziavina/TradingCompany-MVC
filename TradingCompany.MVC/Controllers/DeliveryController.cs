using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TradingCompany.BL;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Models;
using TradingCompany.MVC.Security;

namespace TradingCompany.MVC.Controllers;

[Authorize(Roles = UserClaims.DeliveryManagerRole)]
public class DeliveryController(IDeliveryService deliveryService, IMapper mapper) : Controller
{
    public const string SuccessKey = "Success";
    public const string ErrorKey = "Error";

    [HttpGet]
    public async Task<IActionResult> Index(OrderFilterViewModel filter)
    {
        var page = new DeliveryOrdersPageViewModel
        {
            Filter = filter,
            SortOptions = BuildSortOptions()
        };

        try
        {
            page.Statuses = (await deliveryService.GetStatusesAsync())
                .Select(s => new SelectListItem(s.Name, s.Id.ToString()))
                .ToList();

            var orders = await deliveryService.GetOrdersAsync();
            page.TotalCount = orders.Count;

            if (ModelState.IsValid)
            {
                var filtered = deliveryService.ApplyFilter(orders, mapper.Map<DeliveryOrderFilterDto>(filter));
                page.Orders = mapper.Map<List<DeliveryOrderViewModel>>(filtered);
            }
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(page);
    }

    [HttpGet]
    public async Task<IActionResult> CreateWaybill(int orderId)
    {
        var order = (await deliveryService.GetOrdersAsync()).FirstOrDefault(o => o.OrderId == orderId);
        if (order is null)
            return NotFound();

        if (order.WaybillId is not null)
        {
            TempData[ErrorKey] = $"Для замовлення {order.OrderNumber} накладна вже створена.";
            return RedirectToAction(nameof(Index));
        }

        return View(mapper.Map<CreateWaybillViewModel>(order));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateWaybill(CreateWaybillViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await deliveryService.CreateWaybillAsync(mapper.Map<CreateWaybillDto>(model));
        }
        catch (BusinessRuleException ex)
        {
            foreach (var error in ex.Errors)
                ModelState.AddModelError(string.Empty, error);

            return View(model);
        }

        TempData[SuccessKey] = $"Накладну {model.WaybillNumber.Trim()} для замовлення {model.OrderNumber} створено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDispatch(int shipmentId, string orderNumber)
    {
        try
        {
            await deliveryService.ConfirmDispatchAsync(shipmentId);
            TempData[SuccessKey] = $"Відправлення замовлення {orderNumber} підтверджено.";
        }
        catch (BusinessRuleException ex)
        {
            TempData[ErrorKey] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private static List<SelectListItem> BuildSortOptions() =>
    [
        new("Дата замовлення", nameof(OrderSortField.OrderDate)),
        new("Номер замовлення", nameof(OrderSortField.OrderNumber)),
        new("Клієнт", nameof(OrderSortField.CustomerName)),
        new("Сума", nameof(OrderSortField.TotalAmount)),
        new("Статус", nameof(OrderSortField.Status))
    ];
}
