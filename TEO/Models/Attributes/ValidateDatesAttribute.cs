using Microsoft.AspNetCore.Components;
using ValidationContext = System.ComponentModel.DataAnnotations.ValidationContext;

namespace TEO.Models.Attributes;

public class ValidateDatesAttribute : ValidationAttribute
{
    [Parameter]
    public string Name { get; set; } = null!;

    public ValidateDatesAttribute(string name)
    {
        Name = name;
    }

    // Using MemberName instead of DisplayName because that has been modified in the model

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        try
        {
            TEOForm teoForm = (TEOForm)validationContext.ObjectInstance;

            // Skip validation if either is NULL
            if (value is null)
            {
                return ValidationResult.Success;
            }

            DateTime newValue = (DateTime)value;
            switch (Name)
            {
                case nameof(teoForm.StartDate):
                    // From Date must be after To Date
                    if (teoForm.ExpirationDate < newValue.Date)
                    {
                        return new ValidationResult($"Cannot select a date after Expiration Date.", new[] { validationContext.MemberName ?? string.Empty });
                    }
                    break;
                case nameof(teoForm.ExpirationDate):
                default:
                    // To Date must be before From Date
                    if (newValue < teoForm.StartDate)
                    {
                        return new ValidationResult($"Cannot select a date before Start Date.", new[] { validationContext.MemberName ?? string.Empty });
                    }
                    break;
            }
            return ValidationResult.Success;
        }
        catch
        {
            return new ValidationResult($"Unable to validate {validationContext.DisplayName}.", new[] { validationContext.MemberName ?? string.Empty });
        }
    }
}