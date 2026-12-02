using System.ComponentModel.DataAnnotations;
using TradingCompany.MVC.Models;

namespace TradingCompany.MVC.Tests;

[TestFixture]
public class ViewModelValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Test]
    public void OrderFilter_DateToBeforeDateFrom_IsError()
    {
        var model = new OrderFilterViewModel { DateFrom = new DateTime(2026, 10, 10), DateTo = new DateTime(2026, 10, 1) };

        var results = Validate(model);

        Assert.That(results, Has.Count.EqualTo(1));
        Assert.That(results[0].MemberNames, Does.Contain(nameof(OrderFilterViewModel.DateTo)));
    }

    [Test]
    public void OrderFilter_SameDay_IsValid()
    {
        var model = new OrderFilterViewModel { DateFrom = new DateTime(2026, 10, 1), DateTo = new DateTime(2026, 10, 1) };

        Assert.That(Validate(model), Is.Empty);
    }

    [Test]
    public void CreateWaybill_EmptyForm_HasErrorsForAllRequiredFields()
    {
        var model = new CreateWaybillViewModel { WaybillNumber = "" };

        var fields = Validate(model).SelectMany(r => r.MemberNames).ToList();

        Assert.That(fields, Is.EquivalentTo(new[]
        {
            nameof(CreateWaybillViewModel.WaybillNumber),
            nameof(CreateWaybillViewModel.PaymentType),
            nameof(CreateWaybillViewModel.DeliveryMethod),
            nameof(CreateWaybillViewModel.City),
            nameof(CreateWaybillViewModel.DeliveryAddress)
        }));
    }

    [Test]
    public void CreateWaybill_TooLongCity_IsError()
    {
        var model = new CreateWaybillViewModel
        {
            WaybillNumber = "WB-1", PaymentType = "Готівка", DeliveryMethod = "Кур'єр",
            City = new string('К', 101), DeliveryAddress = "Адреса"
        };

        var results = Validate(model);

        Assert.That(results, Has.Count.EqualTo(1));
        Assert.That(results[0].MemberNames, Does.Contain(nameof(CreateWaybillViewModel.City)));
    }

    [Test]
    public void Login_EmptyFields_AreErrors()
    {
        var fields = Validate(new LoginViewModel()).SelectMany(r => r.MemberNames).ToList();

        Assert.That(fields, Is.EquivalentTo(new[] { nameof(LoginViewModel.Login), nameof(LoginViewModel.Password) }));
    }
}
