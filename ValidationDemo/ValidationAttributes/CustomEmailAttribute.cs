using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ValidationDemo.ValidationAttributes
{
    // Custom Email Validation with Regex
    public class CustomEmailAttribute : ValidationAttribute, IClientModelValidator
    {
        // RFC 5322 compliant email regex (simplified)
        private const string EmailPattern = @"^[a-zA-Z0-9.!#$%&'*+\/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$";

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            string email = value.ToString().Trim();

            // Check length
            if (email.Length > 254)
            {
                return new ValidationResult("Email address is too long (maximum 254 characters)");
            }

            // Check for spaces
            if (email.Contains(" "))
            {
                return new ValidationResult("Email address cannot contain spaces");
            }

            // Check if contains @
            if (!email.Contains("@"))
            {
                return new ValidationResult("Email address must contain @ symbol");
            }

            // Check for multiple @
            if (email.Count(c => c == '@') > 1)
            {
                return new ValidationResult("Email address cannot contain multiple @ symbols");
            }

            // Regex validation
            if (Regex.IsMatch(email, EmailPattern, RegexOptions.IgnoreCase))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(
                ErrorMessage ?? "Please enter a valid email address"
            );
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-customemail",
                ErrorMessage ?? "Please enter a valid email address");
        }

        private void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}