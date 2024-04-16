using Microsoft.AspNetCore.Components;
using ValidationContext = System.ComponentModel.DataAnnotations.ValidationContext;

namespace TEO.Models.Attributes;

public class ValidateTitle : ValidationAttribute
{

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        try
        {
            TEOForm teoForm = (TEOForm)validationContext.ObjectInstance;

            if(teoForm.Title is null && string.IsNullOrEmpty(teoForm.TitleText))
            {
                return new ValidationResult($"Title is required", new[] { validationContext.MemberName ?? string.Empty });
            }
            return ValidationResult.Success;
        }
        catch
        {
            return new ValidationResult($"Unable to validate {validationContext.DisplayName}.", new[] { validationContext.MemberName ?? string.Empty });
        }
    }
}