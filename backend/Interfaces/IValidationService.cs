using FluentValidation.Results;

namespace ShipmentManagementApi.Interfaces;

/// <summary>
/// Interface for validation services
/// </summary>
/// <typeparam name="T">Type to validate</typeparam>
public interface IValidationService<T>
{
    /// <summary>
    /// Validates an object
    /// </summary>
    /// <param name="instance">Object to validate</param>
    /// <returns>Validation result</returns>
    ValidationResult Validate(T instance);

    /// <summary>
    /// Validates an object asynchronously
    /// </summary>
    /// <param name="instance">Object to validate</param>
    /// <returns>Validation result</returns>
    Task<ValidationResult> ValidateAsync(T instance);
}
