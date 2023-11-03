using NPOI.SS.Formula.Functions;
using System.Globalization;

namespace TEO.Models.Attributes
{
    /// <summary>
    /// Is property the default value. If it is, it will fail
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class NotDefaultAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            Type t = value.GetType();
            object? defaultValue = Activator.CreateInstance(t);
            if (defaultValue is not null && !defaultValue.Equals(value))
            {
                return true;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} field is required";
        }
    }
}
