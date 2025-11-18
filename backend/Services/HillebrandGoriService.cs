using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using ShipmentManagementApi.Interfaces;
using ShipmentManagementApi.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ShipmentManagementApi.Services;

public class HillebrandGoriService : IHillebrandGoriService
{
    private readonly HttpClient _httpClient;
    private readonly IOAuthService _oAuthService;
    private readonly ILogger<HillebrandGoriService> _logger;
    private readonly HillebrandGoriApiSettings _apiSettings;

    public HillebrandGoriService(
        HttpClient httpClient,
        IOAuthService oAuthService,
        ILogger<HillebrandGoriService> logger,
        IOptions<HillebrandGoriApiSettings> apiSettings)
    {
        _httpClient = httpClient;
        _oAuthService = oAuthService;
        _logger = logger;
        _apiSettings = apiSettings.Value;
    }

    public async Task<ApiResponse<ShipmentListResponse>> GetShipmentsAsync(ShipmentQueryParameters parameters)
    {
        try
        {
            var token = await _oAuthService.GetAccessTokenAsync();

            // Use base URL from configuration + static endpoint
            var baseUrl = $"{_apiSettings.BaseUrl.TrimEnd('/')}/v6/shipments";
            var query = new Dictionary<string, string>();

            // Build query parameters
            if (parameters.References != null)
                foreach (var r in parameters.References)
                    query.Add("references", r);

            if (parameters.Status != null)
                foreach (var s in parameters.Status)
                    query.Add("status", s);

            if (parameters.IncludeInactiveShipments.HasValue)
                query.Add("includeInactiveShipments", parameters.IncludeInactiveShipments.Value.ToString().ToLower());

            if (parameters.ModifiedSinceTimeStamp.HasValue)
                query.Add("modifiedSinceTimeStamp", parameters.ModifiedSinceTimeStamp.Value.ToString());

            // Use the actual pagination parameters from frontend request
            var apiPageSize = parameters.PageSize;
            var apiPage = parameters.Page;

            query.Add("pageNumber", apiPage.ToString());
            query.Add("pageSize", apiPageSize.ToString());

            var url = QueryHelpers.AddQueryString(baseUrl, query);

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("API error {Status}: {Body}", response.StatusCode, errorBody);

                return ApiResponse<ShipmentListResponse>.ErrorResult(
                    $"External API error: {response.StatusCode}");
            }

            var hillebrandResponse = await response.Content.ReadFromJsonAsync<HillebrandGoriResponse>();

            if (hillebrandResponse == null)
                return ApiResponse<ShipmentListResponse>.ErrorResult("Invalid response format");

            // Convert API model
            var allShipments = hillebrandResponse.Items
                .Select(ConvertToLegacyShipment)
                .ToList();

            var apiPageInfo = hillebrandResponse.PagingInfo;
            
            _logger.LogInformation("API returned {ItemCount} items, API totalItems: {TotalItems}, requested pageSize: {RequestedSize}", 
                allShipments.Count, apiPageInfo.TotalItems, parameters.PageSize);

            // Apply filtering if needed (but still use API pagination)
            var finalShipments = allShipments;
            if (!string.IsNullOrEmpty(parameters.MainModality))
            {
                finalShipments = allShipments
                    .Where(s => s.MainModality.Equals(parameters.MainModality, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                    
            }

            var totalItems = apiPageInfo.TotalItems;
            var totalPages = apiPageInfo.TotalPages;
            var currentPage = apiPageInfo.PageNumber;

            return ApiResponse<ShipmentListResponse>.SuccessResult(new ShipmentListResponse
            {
                Data = finalShipments,
                Pagination = new PaginationInfo
                {
                    CurrentPage = currentPage,
                    PageSize = parameters.PageSize,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    HasNextPage = currentPage < totalPages,
                    HasPreviousPage = currentPage > 1
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Hillebrand Gori API");
            return ApiResponse<ShipmentListResponse>.ErrorResult("Service unavailable");
        }
    }


    public async Task<ApiResponse<Shipment>> GetShipmentByIdAsync(string id)
    {
        try
        {
            var token = await _oAuthService.GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Use base URL from configuration + static endpoint
            var url = $"{_apiSettings.BaseUrl.TrimEnd('/')}/v6/shipments/{id}";
            
            _logger.LogInformation("Calling Hillebrand Gori API for shipment: {Id}", id);

            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                
                try
                {
                    // Deserialize the Hillebrand Gori API response to their model first
                    var hillebrandShipment = JsonSerializer.Deserialize<HillebrandShipment>(content, 
                        new JsonSerializerOptions 
                        { 
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            PropertyNameCaseInsensitive = true 
                        });

                    if (hillebrandShipment != null)
                    {
                        // Convert to legacy shipment model
                        var shipment = ConvertToLegacyShipment(hillebrandShipment);
                        return ApiResponse<Shipment>.SuccessResult(shipment);
                    }
                    else
                    {
                        _logger.LogWarning("Received null shipment from Hillebrand Gori API for ID: {Id}", id);
                        return ApiResponse<Shipment>.ErrorResult("Invalid response from external API");
                    }
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Failed to deserialize shipment response for ID: {Id}, Content: {Content}", id, content);
                    return ApiResponse<Shipment>.ErrorResult("Failed to parse external API response");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return ApiResponse<Shipment>.ErrorResult("Shipment not found");
            }
            else
            {
                _logger.LogError("Hillebrand Gori API returned error: {StatusCode}", response.StatusCode);
                return ApiResponse<Shipment>.ErrorResult(
                    $"External API error: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Hillebrand Gori API for shipment {Id}", id);
            return ApiResponse<Shipment>.ErrorResult($"External API service unavailable: {ex.Message}");
        }
    }

    private Shipment ConvertToLegacyShipment(HillebrandShipment hillebrandShipment)
    {
        return new Shipment
        {
            Id = hillebrandShipment.Id.ToString(),
            MainModality = hillebrandShipment.MainModality,
            Origin = hillebrandShipment.ShipFromPartyName,
            Destination = hillebrandShipment.ShipToPartyName,
            References = hillebrandShipment.References,
            Status = hillebrandShipment.Status,
            CreatedDate = ConvertUnixTimestamp(hillebrandShipment.ModifiedTimeStamp),
            UpdatedDate = ConvertUnixTimestamp(hillebrandShipment.ModifiedTimeStamp),
            
            // Additional properties for detailed view
            ModifiedTimeStamp = hillebrandShipment.ModifiedTimeStamp,
            ShipFromPartyName = hillebrandShipment.ShipFromPartyName,
            ShipToPartyName = hillebrandShipment.ShipToPartyName,
            SoldBy = hillebrandShipment.SoldBy,
            SoldTo = hillebrandShipment.SoldTo,
            Progress = hillebrandShipment.Progress,
            OnTimeStatus = hillebrandShipment.OnTimeStatus,
            EstimatedDepartureDate = hillebrandShipment.EstimatedDepartureDate,
            ActualDepartureDate = hillebrandShipment.ActualDepartureDate,
            DepartureDate = hillebrandShipment.DepartureDate,
            EstimatedArrivalDate = hillebrandShipment.EstimatedArrivalDate,
            ActualArrivalDate = hillebrandShipment.ActualArrivalDate,
            ArrivalDate = hillebrandShipment.ArrivalDate,
            ReadyDate = hillebrandShipment.ReadyDate,
            LastEvent = hillebrandShipment.LastEvent
        };
    }

    private DateTime? ConvertUnixTimestamp(long unixTimestamp)
    {
        try
        {
            return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).DateTime;
        }
        catch
        {
            return null;
        }
    }
}
