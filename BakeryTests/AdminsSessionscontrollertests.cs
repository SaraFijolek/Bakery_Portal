using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApplication2.Controllers;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Services;
using WebApplication2.Properties.Services.Interfaces;
using Xunit;
using static WebApplication2.Properties.Services.AdminsSessionsService;

namespace WebApplication2.Tests.Controllers
{
    public class AdminsSessionsControllerTests
    {
        private readonly Mock<IAdminsSessionsService> _serviceMock;
        private readonly AdminsSessionsController _controller;

        public AdminsSessionsControllerTests()
        {
            _serviceMock = new Mock<IAdminsSessionsService>();
            _controller = new AdminsSessionsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAdminSessions_Returns200_WhenSuccessful()
        {
            // Arrange
            var sessions = new List<AdminSessionReadDto>
            {
                new AdminSessionReadDto
                {
                    SessionId = 1,
                    AdminId = "admin1",
                    SessionToken = "token123",
                    IsActive = true
                }
            };

            _serviceMock
                .Setup(x => x.GetAllAdminSessionsAsync())
                .ReturnsAsync(
                    AdminSessionService<List<AdminSessionReadDto>>
                        .GoodResult("OK", 200, sessions));

            // Act
            var result = await _controller.GetAdminSessions();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, objectResult.StatusCode);

            var returnedData =
                Assert.IsAssignableFrom<List<AdminSessionReadDto>>(objectResult.Value);

            Assert.Single(returnedData);
        }

        [Fact]
        public async Task GetAdminSessionsList_Returns200_WithLoginAndLogoutTimestamps()
        {
            // Arrange
            var sessions = new List<AdminSessionListDto>
            {
                new AdminSessionListDto
                {
                    SessionId = 1,
                    AdminId = "admin1",
                    AdminEmail = "admin@test.com",
                    CreatedAt = new DateTime(2026, 1, 1, 10, 0, 0),
                    LoggedOutAt = new DateTime(2026, 1, 1, 11, 0, 0),
                    IsActive = false
                }
            };

            _serviceMock
                .Setup(x => x.GetAllAdminSessionsListAsync())
                .ReturnsAsync(
                    AdminSessionService<List<AdminSessionListDto>>
                        .GoodResult("OK", 200, sessions));

            // Act
            var result = await _controller.GetAdminSessionsList();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            var returnedData =
                Assert.IsAssignableFrom<List<AdminSessionListDto>>(objectResult.Value);

            Assert.Equal(new DateTime(2026, 1, 1, 11, 0, 0), returnedData.Single().LoggedOutAt);
            Assert.False(returnedData.Single().IsActive);
        }

        [Fact]
        public async Task GetAdminSession_Returns404_WhenNotFound()
        {
            // Arrange
            _serviceMock
                .Setup(x => x.GetAdminSessionByIdAsync(1))
                .ReturnsAsync(
                    AdminSessionService<AdminSessionReadDto>
                        .BadResult("Not found", 404));

            // Act
            var result = await _controller.GetAdminSession(1);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(404, objectResult.StatusCode);
        }
    }
}
