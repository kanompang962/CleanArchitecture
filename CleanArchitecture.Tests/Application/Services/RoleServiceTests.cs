using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Application.Interfaces;
using Moq;

namespace CleanArchitecture.Tests.Application.Services
{
    public class RoleServiceTests
    {
        private readonly Mock<IRoleRepository> _roleRepoMock;
        private readonly RoleService _service;

        public RoleServiceTests()
        {
            _roleRepoMock = new Mock<IRoleRepository>();
            _service = new RoleService(_roleRepoMock.Object);
        }

        [Fact]
        public async Task GetRoleById_ShouldReturnRole_WhenRoleExists()
        {
            // Arrange
            var expectedRole = new Role { Name = "Admin" };
            _roleRepoMock.Setup(r => r.GetRoleByIdAsync("Admin"))
                        .ReturnsAsync(expectedRole);

            // Act
            var result = await _service.GetRoleByIdAsync("Admin");

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("Admin");
        }

        [Fact]
        public async Task GetRoleById_ShouldReturnNull_WhenRoleDoesNotExist()
        {
            // Arrange
            _roleRepoMock.Setup(r => r.GetRoleByIdAsync("NotFound"))
                        .ReturnsAsync((Role?)null);

            // Act
            var result = await _service.GetRoleByIdAsync("NotFound");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateRole_ShouldCallRepositoryOnce()
        {
            // Arrange
            var role = new Role { Name = "User" };
            _roleRepoMock.Setup(r => r.CreateRoleAsync(role))
                        .ReturnsAsync(true);

            // Act
            var result = await _service.CreateRoleAsync(role);

            // Assert
            result.Should().BeTrue();
            _roleRepoMock.Verify(r => r.CreateRoleAsync(role), Times.Once);
        }
    }
}