using System.ComponentModel.DataAnnotations;
using TradingCompany.BL;

namespace TradingCompany.MVC.Models;

public class CreateWaybillViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "Номер накладної — обов'язкове поле.")]
    [StringLength(DeliveryService.WaybillNumberMaxLength, ErrorMessage = "Не довше за {1} символів.")]
    [Display(Name = "Номер накладної")]
    public string WaybillNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Виберіть спосіб оплати.")]
    [Display(Name = "Спосіб оплати")]
    public string? PaymentType { get; set; }

    [Required(ErrorMessage = "Виберіть спосіб доставки.")]
    [Display(Name = "Спосіб доставки")]
    public string? DeliveryMethod { get; set; }

    [Required(ErrorMessage = "Місто — обов'язкове поле.")]
    [StringLength(DeliveryService.CityMaxLength, ErrorMessage = "Не довше за {1} символів.")]
    [Display(Name = "Місто")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Адреса — обов'язкове поле.")]
    [StringLength(DeliveryService.AddressMaxLength, ErrorMessage = "Не довше за {1} символів.")]
    [Display(Name = "Адреса доставки")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [StringLength(DeliveryService.NotesMaxLength, ErrorMessage = "Не довше за {1} символів.")]
    [Display(Name = "Примітка (необов'язково)")]
    public string? Notes { get; set; }

    public static IReadOnlyList<string> PaymentTypes => DeliveryService.PaymentTypes;
    public static IReadOnlyList<string> DeliveryMethods => DeliveryService.DeliveryMethods;
}
