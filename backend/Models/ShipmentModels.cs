using System.Text.Json.Serialization;

namespace ShipmentManagementApi.Models;

// Models for Hillebrand Gori API Response
public class HillebrandGoriResponse
{
    [JsonPropertyName("_pagingInfo")]
    public HillebrandPagingInfo PagingInfo { get; set; } = new HillebrandPagingInfo();
    
    [JsonPropertyName("items")]
    public List<HillebrandShipment> Items { get; set; } = new List<HillebrandShipment>();
}

public class HillebrandPagingInfo
{
    [JsonPropertyName("totalItems")]
    public int TotalItems { get; set; }
    
    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }
    
    [JsonPropertyName("hasPreviousPage")]
    public bool HasPreviousPage { get; set; }
    
    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage { get; set; }
    
    [JsonPropertyName("itemsOnPage")]
    public int ItemsOnPage { get; set; }
    
    [JsonPropertyName("pageNumber")]
    public int PageNumber { get; set; }
    
    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }
}

public class HillebrandShipment
{
    [JsonPropertyName("_links")]
    public Dictionary<string, object> Links { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("id")]
    public long Id { get; set; }
    
    [JsonPropertyName("modifiedTimeStamp")]
    public long ModifiedTimeStamp { get; set; }
    
    [JsonPropertyName("shipFromPartyName")]
    public string ShipFromPartyName { get; set; } = string.Empty;
    
    [JsonPropertyName("shipFromLocation")]
    public Dictionary<string, object> ShipFromLocation { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("shipFromLocationStatus")]
    public string? ShipFromLocationStatus { get; set; }
    
    [JsonPropertyName("estimatedDepartureDate")]
    public string EstimatedDepartureDate { get; set; } = string.Empty;
    
    [JsonPropertyName("actualDepartureDate")]
    public string? ActualDepartureDate { get; set; }
    
    [JsonPropertyName("departureDate")]
    public string DepartureDate { get; set; } = string.Empty;
    
    [JsonPropertyName("shipToPartyName")]
    public string ShipToPartyName { get; set; } = string.Empty;
    
    [JsonPropertyName("shipToLocation")]
    public Dictionary<string, object> ShipToLocation { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("shipToLocationStatus")]
    public string? ShipToLocationStatus { get; set; }
    
    [JsonPropertyName("estimatedArrivalDate")]
    public string EstimatedArrivalDate { get; set; } = string.Empty;
    
    [JsonPropertyName("actualArrivalDate")]
    public string? ActualArrivalDate { get; set; }
    
    [JsonPropertyName("arrivalDate")]
    public string ArrivalDate { get; set; } = string.Empty;
    
    [JsonPropertyName("soldBy")]
    public string SoldBy { get; set; } = string.Empty;
    
    [JsonPropertyName("soldTo")]
    public string SoldTo { get; set; } = string.Empty;
    
    [JsonPropertyName("lastEvent")]
    public Dictionary<string, object> LastEvent { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("references")]
    public List<HillebrandReference> References { get; set; } = new List<HillebrandReference>();
    
    [JsonPropertyName("equipment")]
    public Dictionary<string, object> Equipment { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("progress")]
    public int Progress { get; set; }
    
    [JsonPropertyName("onTimeStatus")]
    public string OnTimeStatus { get; set; } = string.Empty;
    
    [JsonPropertyName("emission")]
    public Dictionary<string, object> Emission { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("favourite")]
    public Dictionary<string, object> Favourite { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("readyDate")]
    public string ReadyDate { get; set; } = string.Empty;
    
    [JsonPropertyName("mainModality")]
    public string MainModality { get; set; } = string.Empty;
    
    // Additional properties from detailed shipment response
    [JsonPropertyName("otherReferences")]
    public List<object> OtherReferences { get; set; } = new List<object>();
    
    [JsonPropertyName("totalPackages")]
    public int? TotalPackages { get; set; }
    
    [JsonPropertyName("palletisation")]
    public string? Palletisation { get; set; }
    
    [JsonPropertyName("grossWeight")]
    public double? GrossWeight { get; set; }
    
    [JsonPropertyName("grossWeightUnit")]
    public string? GrossWeightUnit { get; set; }
    
    [JsonPropertyName("hsCodes")]
    public List<int> HsCodes { get; set; } = new List<int>();
    
    [JsonPropertyName("incoterm")]
    public Dictionary<string, object> Incoterm { get; set; } = new Dictionary<string, object>();
    
    [JsonPropertyName("commodity")]
    public string? Commodity { get; set; }
    
    [JsonPropertyName("insured")]
    public bool? Insured { get; set; }
    
    [JsonPropertyName("booking")]
    public Dictionary<string, object> Booking { get; set; } = new Dictionary<string, object>();
}

public class HillebrandReference
{
    [JsonPropertyName("reference")]
    public string Reference { get; set; } = string.Empty;
    
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;
}

// Legacy models for backward compatibility
public class ShipmentListResponse
{
    public List<Shipment> Data { get; set; } = new List<Shipment>();
    public PaginationInfo Pagination { get; set; } = new PaginationInfo();
}

public class Shipment
{
    public string Id { get; set; } = string.Empty;
    public string MainModality { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public List<HillebrandReference> References { get; set; } = new List<HillebrandReference>();
    public string Status { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public ShipmentDetails? Details { get; set; }
    
    // Additional properties for detailed view
    public long ModifiedTimeStamp { get; set; }
    public string ShipFromPartyName { get; set; } = string.Empty;
    public string ShipToPartyName { get; set; } = string.Empty;
    public string SoldBy { get; set; } = string.Empty;
    public string SoldTo { get; set; } = string.Empty;
    public int Progress { get; set; }
    public string OnTimeStatus { get; set; } = string.Empty;
    public string? EstimatedDepartureDate { get; set; }
    public string? ActualDepartureDate { get; set; }
    public string? DepartureDate { get; set; }
    public string? EstimatedArrivalDate { get; set; }
    public string? ActualArrivalDate { get; set; }
    public string? ArrivalDate { get; set; }
    public string? ReadyDate { get; set; }
    public Dictionary<string, object>? LastEvent { get; set; }
}

public class ShipmentDetails
{
    public string Description { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string VesselName { get; set; } = string.Empty;
    public string VoyageNumber { get; set; } = string.Empty;
    public DateTime? EstimatedDeparture { get; set; }
    public DateTime? EstimatedArrival { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public List<ShipmentEvent> Events { get; set; } = new List<ShipmentEvent>();
}

public class ShipmentEvent
{
    public string EventType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Location { get; set; } = string.Empty;
}

public class PaginationInfo
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

public class ShipmentQueryParameters
{
    // Legacy parameters for backward compatibility
    public string? MainModality { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    
    // HillebrandGori API specific parameters
    public string[]? References { get; set; }
    public string[]? Status { get; set; }
    public bool? IncludeInactiveShipments { get; set; }
    public long? ModifiedSinceTimeStamp { get; set; }
}
