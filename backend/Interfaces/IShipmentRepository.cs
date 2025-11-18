using ShipmentManagementApi.Models;

namespace ShipmentManagementApi.Interfaces;

/// <summary>
/// Interface for shipment repository operations
/// </summary>
public interface IShipmentRepository
{
    /// <summary>
    /// Gets shipments with filtering and pagination
    /// </summary>
    Task<ShipmentListResponse> GetShipmentsAsync(ShipmentQueryParameters parameters);

    /// <summary>
    /// Gets a shipment by ID
    /// </summary>
    Task<Shipment?> GetShipmentByIdAsync(string id);

    /// <summary>
    /// Creates a new shipment
    /// </summary>
    Task<Shipment> CreateShipmentAsync(Shipment shipment);

    /// <summary>
    /// Updates an existing shipment
    /// </summary>
    Task<Shipment?> UpdateShipmentAsync(string id, Shipment shipment);

    /// <summary>
    /// Deletes a shipment
    /// </summary>
    Task<bool> DeleteShipmentAsync(string id);
}
