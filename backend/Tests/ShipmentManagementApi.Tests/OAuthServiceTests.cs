using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using ShipmentManagementApi.Models;
using ShipmentManagementApi.Services;
using ShipmentManagementApi.Interfaces;
using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace ShipmentManagementApi.Tests.Services;

public class OAuthServiceTests
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly HttpClient _httpClient;
    private readonly Mock<ILogger<OAuthService>> _loggerMock;
    private readonly IOptions<OAuthSettings> _oAuthSettings;
    private readonly OAuthService _oAuthService;

    public OAuthServiceTests()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _loggerMock = new Mock<ILogger<OAuthService>>();
        
        _oAuthSettings = Options.Create(new OAuthSettings
        {
            TokenUrl = "https://test.example.com/token",
            Username = "testuser",
            Password = "testpass",
            ClientId = "testclient",
            ClientSecret = "testsecret"
        });

        _oAuthService = new OAuthService(_httpClient, _oAuthSettings, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAccessTokenAsync_ShouldReturnToken_WhenRequestIsSuccessful()
    {
        // Arrange
        var tokenResponse = new OAuthTokenResponse
        {
            access_token = "test_access_token",
            token_type = "Bearer",
            expires_in = 3600
        };

        var responseContent = JsonSerializer.Serialize(tokenResponse, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });

        // Act
        var result = await _oAuthService.GetAccessTokenAsync();

        // Assert
        Assert.Equal("test_access_token", result);
    }

    [Fact]
    public async Task GetAccessTokenAsync_ShouldThrowException_WhenRequestFails()
    {
        // Arrange
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.BadRequest
            });

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _oAuthService.GetAccessTokenAsync());
    }

    [Fact]
    public async Task GetAccessTokenAsync_ShouldReturnCachedToken_WhenTokenIsStillValid()
    {
        // Arrange
        var tokenResponse = new OAuthTokenResponse
        {
            access_token = "cached_token",
            token_type = "Bearer",
            expires_in = 3600
        };

        var responseContent = JsonSerializer.Serialize(tokenResponse,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });

        // Act
        var firstResult = await _oAuthService.GetAccessTokenAsync();
        var secondResult = await _oAuthService.GetAccessTokenAsync();

        // Assert
        Assert.Equal("cached_token", firstResult);
        Assert.Equal("cached_token", secondResult);

        // Verify HTTP client was called only once
        _httpMessageHandlerMock
            .Protected()
            .Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
    }
}
