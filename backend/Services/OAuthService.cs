using Microsoft.Extensions.Options;
using ShipmentManagementApi.Models;
using ShipmentManagementApi.Interfaces;
using System.Text;
using System.Text.Json;

namespace ShipmentManagementApi.Services;

public class OAuthService : IOAuthService
{
    private readonly HttpClient _httpClient;
    private readonly OAuthSettings _oAuthSettings;
    private readonly ILogger<OAuthService> _logger;
    private string? _cachedToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    public OAuthService(
        HttpClient httpClient,
        IOptions<OAuthSettings> oAuthSettings,
        ILogger<OAuthService> logger)
    {
        _httpClient = httpClient;
        _oAuthSettings = oAuthSettings.Value;
        _logger = logger;
    }

    public async Task<string> GetAccessTokenAsync()
    {
        // Return cached token if still valid
        if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiry)
        {
            return _cachedToken;
        }

        try
        {
            // Create Basic Auth header with ClientId:ClientSecret
            var authValue = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{_oAuthSettings.ClientId}:{_oAuthSettings.ClientSecret}"));

            var request = new HttpRequestMessage(HttpMethod.Post, _oAuthSettings.TokenUrl);
            
            // Set headers as per HillebrandGori 
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authValue);
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            var formContent = new List<KeyValuePair<string, string>>
            {
                new("grant_type", "password"),
                new("username", _oAuthSettings.Username),
                new("password", _oAuthSettings.Password),
                new("scope", "offline_access") // HillebrandGori API uses offline_access scope
            };
            

            request.Content = new FormUrlEncodedContent(formContent);
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");            

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                
                var tokenResponse = JsonSerializer.Deserialize<OAuthTokenResponse>(responseContent,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.access_token))
                {
                    _cachedToken = tokenResponse.access_token;
                    _tokenExpiry = DateTime.UtcNow.AddSeconds(tokenResponse.expires_in - 60); // 1 minute buffer
                    
                    return _cachedToken;
                }
                else
                {
                    _logger.LogError("Invalid OAuth response: missing access_token");
                    throw new InvalidOperationException("Invalid OAuth response: missing access_token");
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to obtain OAuth token. Status: {StatusCode}, Content: {ErrorContent}", 
                    response.StatusCode, errorContent);
                throw new InvalidOperationException($"Failed to obtain OAuth token: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obtaining OAuth token");
            throw;
        }
    }
}
