namespace TWeb.Services;

public class PasswordValidator
{
    public ValidationResult Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password cannot be empty."
            };
        }

        if (password.Length < 8)
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password must be at least 8 characters long."
            };
        }

        if (!password.Any(char.IsUpper))
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password must contain at least one uppercase letter."
            };
        }

        if (!password.Any(char.IsLower))
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password must contain at least one lowercase letter."
            };
        }

        if (!password.Any(char.IsDigit))
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password must contain at least one digit."
            };
        }

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = "Password must contain at least one special character."
            };
        }

        return new ValidationResult
        {
            IsValid = true,
            Message = "Password is valid."
        };
    }
}

public class ValidationResult
{
    public string? Message { get; set; }
    public bool IsValid { get; set; }
}