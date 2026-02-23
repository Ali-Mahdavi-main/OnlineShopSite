using System.ComponentModel.DataAnnotations;

namespace GiftShop.Services.Utility
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string _dependentProperty;
        private readonly object _desiredValue;

        public RequiredIfAttribute(string dependentProperty, object desiredValue)
        {
            _dependentProperty = dependentProperty;
            _desiredValue = desiredValue;
            
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var dependentPropertyInfo = validationContext.ObjectType.GetProperty(_dependentProperty);
            if (dependentPropertyInfo == null)
            {
                return new ValidationResult($"ایتم{_dependentProperty} پیدا نشد ");
            }
            var dependentValue = dependentPropertyInfo.GetValue(validationContext.ObjectInstance);
            bool conditionIsTrue = dependentValue != null && dependentValue.Equals(_desiredValue);
            if (!conditionIsTrue)
            {
                return ValidationResult.Success;
            }
            if (value == null || value is string str && string.IsNullOrWhiteSpace(str))
            {
                return new ValidationResult(FormatErrorMessage("ارور"));
            }
            return ValidationResult.Success;

        }
        

    }
}
