using Microsoft.Extensions.Logging;
using Moq;
using ShipmentManagementApi.Controllers;
using ShipmentManagementApi.Models;
using ShipmentManagementApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ShipmentManagementApi.Tests.Controllers;

public class ShipmentsControllerTests
{
    private readonly Mock<IHillebrandGoriService> _hillebrandGoriServiceMock;
    private readonly Mock<ILogger<ShipmentsController>> _loggerMock;
    private readonly ShipmentsController _controller;

    public ShipmentsControllerTests()
    {
        _hillebrandGoriServiceMock = new Mock<IHillebrandGoriService>();
        _loggerMock = new Mock<ILogger<ShipmentsController>>();
        _controller = new ShipmentsController(_hillebrandGoriServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetShipments_ShouldReturnOkResult_WhenServiceReturnsSuccess()
    {
        // Arrange
        var mockResponse = ApiResponse<ShipmentListResponse>.SuccessResult(
            new ShipmentListResponse
            {
                Data = new List<Shipment>
                {
                    new Shipment { Id = "SHIP001", MainModality = "maritime" }
                },
                Pagination = new PaginationInfo { CurrentPage = 1, PageSize = 10 }
            });

        _hillebrandGoriServiceMock
            .Setup(x => x.GetShipmentsAsync(It.IsAny<ShipmentQueryParameters>()))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetShipments();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<ShipmentListResponse>>(okResult.Value);
        Assert.True(apiResponse.Success);
    }

    [Fact]
    public async Task GetShipments_ShouldReturnBadRequest_WhenPageIsZero()
    {
        // Act
        var result = await _controller.GetShipments(page: 0);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("Page number must be greater than 0", apiResponse.Message);
    }

    [Fact]
    public async Task GetShipments_ShouldReturnBadRequest_WhenPageSizeIsInvalid()
    {
        // Act
        var result = await _controller.GetShipments(pageSize: 100);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("Page size must be between 1 and 50", apiResponse.Message);
    }

    [Fact]
    public async Task GetShipment_ShouldReturnOkResult_WhenShipmentExists()
    {
        // Arrange
        var shipmentId = "SHIP001";
        var mockResponse = ApiResponse<Shipment>.SuccessResult(
            new Shipment { Id = shipmentId, MainModality = "maritime" });

        _hillebrandGoriServiceMock
            .Setup(x => x.GetShipmentByIdAsync(shipmentId))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetShipment(shipmentId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<Shipment>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.Equal(shipmentId, apiResponse.Data!.Id);
    }

    [Fact]
    public async Task GetShipment_ShouldReturnBadRequest_WhenIdIsEmpty()
    {
        // Act
        var result = await _controller.GetShipment("");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("Shipment ID is required", apiResponse.Message);
    }

    [Fact]
    public async Task GetShipment_ShouldReturnNotFound_WhenShipmentDoesNotExist()
    {
        // Arrange
        var shipmentId = "NONEXISTENT";
        var mockResponse = ApiResponse<Shipment>.ErrorResult("Shipment not found");

        _hillebrandGoriServiceMock
            .Setup(x => x.GetShipmentByIdAsync(shipmentId))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetShipment(shipmentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<Shipment>>(notFoundResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("not found", apiResponse.Message);
    }
}
