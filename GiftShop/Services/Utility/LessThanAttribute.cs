using System.ComponentModel.DataAnnotations;

namespace GiftShop.Services.Utility
{
    public class LessThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public LessThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = (decimal?)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);
            var comparisonValue = (decimal?)property.GetValue(validationContext.ObjectInstance);

            if (currentValue > comparisonValue)
            {
                return new ValidationResult(ErrorMessage ?? "مقدار وارد شده نامعتبر است.");
            }

            return ValidationResult.Success;
        }
    }
}