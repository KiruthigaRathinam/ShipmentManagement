using ShipmentManagementApi.Models;

namespace ShipmentManagementApi.Interfaces;

/// <summary>
/// Interface for OAuth authentication service
/// </summary>
public interface IOAuthService
{
    /// <summary>
    /// Gets an access token using OAuth 2.0 Resource Owner Password flow
    /// </summary>
    /// <returns>Access token string</returns>
    Task<string> GetAccessTokenAsync();
}
