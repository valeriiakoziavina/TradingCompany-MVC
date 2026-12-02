using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TradingCompany.BL;
using TradingCompany.Core.DTOs;
using TradingCompany.Core.Entities;
using TradingCompany.MVC.Controllers;
using TradingCompany.MVC.Models;
using TradingCompany.MVC.Security;

namespace TradingCompany.MVC.Tests;

[TestFixture]
public class DeliveryControllerTests
{
    private Mock<IDeliveryService> _service = null!;
    private DeliveryController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<IDeliveryService>();
        _service.Setup(s => s.GetStatusesAsync()).ReturnsAsync(
        [
            new ShipmentStatusDto { Id = 0, Name = "Очікує накладної" },
            new ShipmentStatusDto { Id = 1, Name = "Очікує відправлення" },
            new ShipmentStatusDto { Id = 2, Name = "Відправлено" }
        ]);
        _service.Setup(s => s.GetOrdersAsync()).ReturnsAsync(() =>
        [
            new DeliveryOrderDto { OrderId = 1, OrderNumber = "ORD-1", CustomerName = "Віктор", TotalAmount = 100, StatusId = 0, StatusName = "Очікує накладної" },
            new DeliveryOrderDto { OrderId = 2, OrderNumber = "ORD-2", CustomerName = "Анна", TotalAmount = 300, WaybillId = 20, WaybillNumber = "WB-2",
                                   ShipmentId = 30, StatusId = ShipmentStatus.PendingId, StatusName = "Очікує відправлення" }
        ]);
        _service.Setup(s => s.ApplyFilter(It.IsAny<IEnumerable<DeliveryOrderDto>>(), It.IsAny<DeliveryOrderFilterDto>()))
            .Returns((IEnumerable<DeliveryOrderDto> orders, DeliveryOrderFilterDto _) => orders.ToList());

        _controller = new DeliveryController(_service.Object, TestHelpers.CreateMapper());
        TestHelpers.AttachContext(_controller, TestHelpers.PrincipalOf(TestHelpers.Manager()));
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
    }

    private static CreateWaybillViewModel ValidForm() => new()
    {
        OrderId = 1, OrderNumber = "ORD-1", CustomerName = "Віктор", TotalAmount = 100,
        WaybillNumber = "WB-ORD-1", PaymentType = "Готівка", DeliveryMethod = "Кур'єр",
        City = "Київ", DeliveryAddress = "вул. Хрещатик, 1"
    };

    [Test]
    public void DeliveryController_IsAvailableOnlyForDeliveryManager()
    {
        var attribute = (AuthorizeAttribute?)typeof(DeliveryController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true).FirstOrDefault();

        Assert.That(attribute, Is.Not.Null);
        Assert.That(attribute!.Roles, Is.EqualTo(UserClaims.DeliveryManagerRole));
    }

    [Test]
    public async Task Index_ReturnsMappedOrdersStatusesAndSortOptions()
    {
        var result = await _controller.Index(new OrderFilterViewModel()) as ViewResult;
        var model = (DeliveryOrdersPageViewModel)result!.Model!;

        Assert.Multiple(() =>
        {
            Assert.That(model.Orders, Has.Count.EqualTo(2));
            Assert.That(model.TotalCount, Is.EqualTo(2));
            Assert.That(model.Orders[0].OrderNumber, Is.EqualTo("ORD-1"));
            Assert.That(model.Orders[0].CanCreateWaybill, Is.True);
            Assert.That(model.Orders[1].CanConfirmDispatch, Is.True);
            Assert.That(model.Statuses, Has.Count.EqualTo(3));
            Assert.That(model.SortOptions, Has.Count.EqualTo(5));
        });
    }

    [Test]
    public async Task Index_PassesMappedFilterToBusinessLogic()
    {
        var filter = new OrderFilterViewModel
        {
            DateFrom = new DateTime(2026, 10, 1), DateTo = new DateTime(2026, 10, 15), StatusId = 1,
            SearchText = "Анна", SortBy = OrderSortField.TotalAmount, Descending = false
        };

        await _controller.Index(filter);

        _service.Verify(s => s.ApplyFilter(It.IsAny<IEnumerable<DeliveryOrderDto>>(), It.Is<DeliveryOrderFilterDto>(f =>
            f.DateFrom == filter.DateFrom && f.DateTo == filter.DateTo && f.StatusId == 1 &&
            f.SearchText == "Анна" && f.SortBy == OrderSortField.TotalAmount && !f.Descending)), Times.Once);
    }

    [Test]
    public async Task Index_InvalidFilter_DoesNotApplyFilterAndShowsNoOrders()
    {
        _controller.ModelState.AddModelError("DateTo", "Дата «по» не може бути раніше за дату «з».");

        var result = await _controller.Index(new OrderFilterViewModel()) as ViewResult;
        var model = (DeliveryOrdersPageViewModel)result!.Model!;

        Assert.That(model.Orders, Is.Empty);
        _service.Verify(s => s.ApplyFilter(It.IsAny<IEnumerable<DeliveryOrderDto>>(), It.IsAny<DeliveryOrderFilterDto>()), Times.Never);
    }

    [Test]
    public async Task Index_BusinessRuleViolation_IsShownAsModelError()
    {
        _service.Setup(s => s.GetOrdersAsync()).ThrowsAsync(new BusinessRuleException("Доступ дозволено лише менеджеру доставки."));

        var result = await _controller.Index(new OrderFilterViewModel());

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_controller.ModelState[string.Empty]!.Errors[0].ErrorMessage, Does.Contain("менеджеру доставки"));
    }

    [Test]
    public async Task CreateWaybill_Get_UnknownOrder_ReturnsNotFound()
    {
        var result = await _controller.CreateWaybill(999);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task CreateWaybill_Get_OrderWithWaybill_RedirectsWithError()
    {
        var result = await _controller.CreateWaybill(2) as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(DeliveryController.Index)));
        Assert.That(_controller.TempData[DeliveryController.ErrorKey], Does.Contain("вже створена"));
    }

    [Test]
    public async Task CreateWaybill_Get_ValidOrder_ReturnsPrefilledForm()
    {
        var result = await _controller.CreateWaybill(1) as ViewResult;
        var model = (CreateWaybillViewModel)result!.Model!;

        Assert.Multiple(() =>
        {
            Assert.That(model.OrderId, Is.EqualTo(1));
            Assert.That(model.OrderNumber, Is.EqualTo("ORD-1"));
            Assert.That(model.WaybillNumber, Is.EqualTo("WB-ORD-1"));
            Assert.That(model.CustomerName, Is.EqualTo("Віктор"));
        });
    }

    [Test]
    public async Task CreateWaybill_Post_InvalidModel_ReturnsFormAndDoesNotCallService()
    {
        _controller.ModelState.AddModelError(nameof(CreateWaybillViewModel.City), "Місто — обов'язкове поле.");

        var result = await _controller.CreateWaybill(ValidForm());

        Assert.That(result, Is.TypeOf<ViewResult>());
        _service.Verify(s => s.CreateWaybillAsync(It.IsAny<CreateWaybillDto>()), Times.Never);
    }

    [Test]
    public async Task CreateWaybill_Post_Valid_CallsServiceWithMappedDtoAndRedirects()
    {
        _service.Setup(s => s.CreateWaybillAsync(It.IsAny<CreateWaybillDto>())).ReturnsAsync(77);

        var result = await _controller.CreateWaybill(ValidForm()) as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(DeliveryController.Index)));
        Assert.That(_controller.TempData[DeliveryController.SuccessKey], Does.Contain("WB-ORD-1"));
        _service.Verify(s => s.CreateWaybillAsync(It.Is<CreateWaybillDto>(d =>
            d.OrderId == 1 && d.WaybillNumber == "WB-ORD-1" && d.PaymentType == "Готівка" &&
            d.DeliveryMethod == "Кур'єр" && d.City == "Київ" && d.DeliveryAddress == "вул. Хрещатик, 1")), Times.Once);
    }

    [Test]
    public async Task CreateWaybill_Post_BusinessRuleViolation_ShowsAllErrors()
    {
        _service.Setup(s => s.CreateWaybillAsync(It.IsAny<CreateWaybillDto>()))
            .ThrowsAsync(new BusinessRuleException(["Накладна з номером \"WB-ORD-1\" вже існує.", "Місто обов'язкове."]));

        var result = await _controller.CreateWaybill(ValidForm());

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_controller.ModelState[string.Empty]!.Errors, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ConfirmDispatch_Success_RedirectsWithMessage()
    {
        var result = await _controller.ConfirmDispatch(30, "ORD-2") as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(DeliveryController.Index)));
        Assert.That(_controller.TempData[DeliveryController.SuccessKey], Does.Contain("ORD-2"));
        _service.Verify(s => s.ConfirmDispatchAsync(30), Times.Once);
    }

    [Test]
    public async Task ConfirmDispatch_BusinessRuleViolation_SetsErrorMessage()
    {
        _service.Setup(s => s.ConfirmDispatchAsync(30)).ThrowsAsync(new BusinessRuleException("Відправлення вже підтверджено."));

        var result = await _controller.ConfirmDispatch(30, "ORD-2");

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
        Assert.That(_controller.TempData[DeliveryController.ErrorKey], Is.EqualTo("Відправлення вже підтверджено."));
    }
}
