using ShipmentManagementApi.Models;

namespace ShipmentManagementApi.Interfaces;

/// <summary>
/// Interface for Hillebrand Gori API service
/// </summary>
public interface IHillebrandGoriService
{
    /// <summary>
    /// Gets a paginated list of shipments with optional filtering
    /// </summary>
    /// <param name="parameters">Query parameters for filtering and pagination</param>
    /// <returns>API response containing shipment list and pagination info</returns>
    Task<ApiResponse<ShipmentListResponse>> GetShipmentsAsync(ShipmentQueryParameters parameters);

    /// <summary>
    /// Gets detailed information for a specific shipment by ID
    /// </summary>
    /// <param name="id">Shipment identifier</param>
    /// <returns>API response containing shipment details</returns>
    Task<ApiResponse<Shipment>> GetShipmentByIdAsync(string id);
}
