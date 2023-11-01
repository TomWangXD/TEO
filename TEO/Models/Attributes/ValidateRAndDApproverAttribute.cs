using ValidationContext = System.ComponentModel.DataAnnotations.ValidationContext;

namespace TEO.Models.Attributes
{
    public class ValidateRAndDApproverAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            
            TEOForm? model = context.ObjectInstance as TEOForm;

            if (model is not null)
            {
                if (model.RAndDSignatureNeeded && (model.RAndDApprover is null || model.RAndDApprover == 0))
                {
                    return new ValidationResult("Please select an R&D Approver", new[] { context.DisplayName });
                }
            }
            return ValidationResult.Success;
        }
    }
}
