using AutoMapper;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Models;

namespace TradingCompany.MVC.Tests;

[TestFixture]
public class MappingProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        _mapper = TestHelpers.CreateMapper();
    }

    [Test]
    public void Configuration_IsValid()
    {
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [Test]
    public void DeliveryOrderDto_MapsToViewModel()
    {
        var dto = new DeliveryOrderDto { OrderId = 3, OrderNumber = "ORD-3", CustomerName = "Анна", StatusId = 1, StatusName = "Очікує відправлення", ShipmentId = 9 };

        var result = _mapper.Map<DeliveryOrderViewModel>(dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.OrderId, Is.EqualTo(3));
            Assert.That(result.OrderNumber, Is.EqualTo("ORD-3"));
            Assert.That(result.CustomerName, Is.EqualTo("Анна"));
            Assert.That(result.CanConfirmDispatch, Is.True);
            Assert.That(result.CanCreateWaybill, Is.True);
        });
    }

    [Test]
    public void DeliveryOrderDto_MapsToCreateWaybillForm_WithSuggestedNumber()
    {
        var dto = new DeliveryOrderDto { OrderId = 5, OrderNumber = "ORD-5", CustomerName = "Борис", TotalAmount = 150m, City = "Київ" };

        var result = _mapper.Map<CreateWaybillViewModel>(dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.OrderId, Is.EqualTo(5));
            Assert.That(result.WaybillNumber, Is.EqualTo("WB-ORD-5"));
            Assert.That(result.TotalAmount, Is.EqualTo(150m));
            Assert.That(result.City, Is.Empty);
            Assert.That(result.PaymentType, Is.Null);
        });
    }

    [Test]
    public void CreateWaybillViewModel_MapsToDto()
    {
        var model = new CreateWaybillViewModel
        {
            OrderId = 5, WaybillNumber = "WB-5", PaymentType = "Готівка", DeliveryMethod = "Кур'єр",
            City = "Львів", DeliveryAddress = "вул. Руська, 1", Notes = "Крихке"
        };

        var result = _mapper.Map<CreateWaybillDto>(model);

        Assert.Multiple(() =>
        {
            Assert.That(result.OrderId, Is.EqualTo(5));
            Assert.That(result.WaybillNumber, Is.EqualTo("WB-5"));
            Assert.That(result.PaymentType, Is.EqualTo("Готівка"));
            Assert.That(result.DeliveryMethod, Is.EqualTo("Кур'єр"));
            Assert.That(result.City, Is.EqualTo("Львів"));
            Assert.That(result.Notes, Is.EqualTo("Крихке"));
        });
    }

    [Test]
    public void OrderFilterViewModel_MapsToFilterDto()
    {
        var model = new OrderFilterViewModel
        {
            DateFrom = new DateTime(2026, 10, 1), DateTo = new DateTime(2026, 10, 31), StatusId = 2,
            SearchText = "Київ", SortBy = OrderSortField.TotalAmount, Descending = false
        };

        var result = _mapper.Map<DeliveryOrderFilterDto>(model);

        Assert.Multiple(() =>
        {
            Assert.That(result.DateFrom, Is.EqualTo(model.DateFrom));
            Assert.That(result.DateTo, Is.EqualTo(model.DateTo));
            Assert.That(result.StatusId, Is.EqualTo(2));
            Assert.That(result.SearchText, Is.EqualTo("Київ"));
            Assert.That(result.SortBy, Is.EqualTo(OrderSortField.TotalAmount));
            Assert.That(result.Descending, Is.False);
        });
    }
}
