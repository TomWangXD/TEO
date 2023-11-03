using Microsoft.AspNetCore.Components;
using ValidationContext = System.ComponentModel.DataAnnotations.ValidationContext;
namespace TEO.Models.Attributes
{
    public class DateNotAfterDate : ValidationAttribute
    {
        /// <summary>
        /// Name of the property this should refrence and get it's value from
        /// </summary>
        [Parameter]
        public string Name { get; set; } = null!;
        [Parameter]
        public int Days { get; set; } = 90;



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
                DateTime? refVal = (DateTime?)teoForm.GetType()?.GetProperty(Name)?.GetValue(teoForm, null);

                if (refVal is not null)
                {
                    DateTime refValue = refVal ?? DateTime.UtcNow;
                    if (newValue <= refValue.AddDays(Days))
                    {
                        return ValidationResult.Success;
                    }
                    return new ValidationResult($"Cannot select a date more then {Days.ToString()} in the future. Must be on or before {refValue.AddDays(Days).ToString("dd MMM yyyy")}", new[] { validationContext.MemberName ?? string.Empty });
                }

                return ValidationResult.Success;
            }
            catch
            {
                return new ValidationResult($"Unable to validate {validationContext.DisplayName}.", new[] { validationContext.MemberName ?? string.Empty });
            }
        }
    }

}
