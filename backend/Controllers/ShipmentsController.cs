using Microsoft.AspNetCore.Mvc;
using ShipmentManagementApi.Interfaces;
using ShipmentManagementApi.Models;
using FluentValidation;

namespace ShipmentManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IHillebrandGoriService _hillebrandGoriService;
    private readonly ILogger<ShipmentsController> _logger;

    public ShipmentsController(
        IHillebrandGoriService hillebrandGoriService,
        ILogger<ShipmentsController> logger)
    {
        _hillebrandGoriService = hillebrandGoriService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ShipmentListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ShipmentListResponse>>> GetShipments(
        [FromQuery] string? mainModality = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string[]? references = null,
        [FromQuery] string[]? status = null,
        [FromQuery] bool? includeInactiveShipments = null,
        [FromQuery] long? modifiedSinceTimeStamp = null)
    {
        try
        {
            // Input validation
            if (page < 1)
            {
                return BadRequest(ApiResponse<object>.ErrorResult(
                    "Page number must be greater than 0"));
            }

            if (pageSize < 1 || pageSize > 50)
            {
                return BadRequest(ApiResponse<object>.ErrorResult(
                    "Page size must be between 1 and 50"));
            }

            var parameters = new ShipmentQueryParameters
            {
                MainModality = mainModality?.Trim(),
                Page = page,
                PageSize = pageSize,
                References = references,
                Status = status,
                IncludeInactiveShipments = includeInactiveShipments,
                ModifiedSinceTimeStamp = modifiedSinceTimeStamp
            };
            
            var result = await _hillebrandGoriService.GetShipmentsAsync(parameters);

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting shipments");
            return StatusCode(500, ApiResponse<object>.ErrorResult(
                "An error occurred while processing your request"));
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<Shipment>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<Shipment>>> GetShipment(string id)
    {
        try
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest(ApiResponse<object>.ErrorResult(
                    "Shipment ID is required"));
            }

            _logger.LogInformation("Getting shipment details for ID: {ShipmentId}", id);

            var result = await _hillebrandGoriService.GetShipmentByIdAsync(id);

            if (result.Success)
            {
                return Ok(result);
            }
            else if (result.Message.Contains("not found"))
            {
                return NotFound(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting shipment {ShipmentId}", id);
            return StatusCode(500, ApiResponse<object>.ErrorResult(
                "An error occurred while processing your request"));
        }
    }
}
