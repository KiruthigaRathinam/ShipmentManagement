namespace ShipmentManagementApi.Interfaces;

/// <summary>
/// Interface for logging service
/// </summary>
public interface ILoggingService
{
    /// <summary>
    /// Logs information message
    /// </summary>
    void LogInformation(string message, params object[] args);

    /// <summary>
    /// Logs warning message
    /// </summary>
    void LogWarning(string message, params object[] args);

    /// <summary>
    /// Logs error message
    /// </summary>
    void LogError(Exception? exception, string message, params object[] args);

    /// <summary>
    /// Logs debug message
    /// </summary>
    void LogDebug(string message, params object[] args);
}
