namespace ShipmentManagementApi.Models;

public class OAuthSettings
{
    public string TokenUrl { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}

public class OAuthTokenRequest
{
    public string grant_type { get; set; } = "password";
    public string username { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string client_id { get; set; } = string.Empty;
    public string client_secret { get; set; } = string.Empty;
    public string scope { get; set; } = "offline_access";
}

public class OAuthTokenResponse
{
    public string access_token { get; set; } = string.Empty;
    public string token_type { get; set; } = string.Empty;
    public int expires_in { get; set; }
    public string refresh_token { get; set; } = string.Empty;
    public string scope { get; set; } = string.Empty;
}
