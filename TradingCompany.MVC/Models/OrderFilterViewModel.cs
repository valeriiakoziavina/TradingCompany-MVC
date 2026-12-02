using System.ComponentModel.DataAnnotations;
using TradingCompany.Core.DTOs;

namespace TradingCompany.MVC.Models;

public class OrderFilterViewModel : IValidatableObject
{
    [DataType(DataType.Date)]
    [Display(Name = "Дата з")]
    public DateTime? DateFrom { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата по")]
    public DateTime? DateTo { get; set; }

    [Display(Name = "Статус")]
    public int? StatusId { get; set; }

    [StringLength(100, ErrorMessage = "Текст пошуку не довший за {1} символів.")]
    [Display(Name = "Пошук (номер, клієнт, місто, накладна)")]
    public string? SearchText { get; set; }

    [Display(Name = "Сортування")]
    public OrderSortField SortBy { get; set; } = OrderSortField.OrderDate;

    [Display(Name = "за спаданням")]
    public bool Descending { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateFrom is { } from && DateTo is { } to && from.Date > to.Date)
        {
            yield return new ValidationResult("Дата «по» не може бути раніше за дату «з».", [nameof(DateTo)]);
        }
    }
}
