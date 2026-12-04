using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ProgettoAPI.BL.Services;
using ProgettoAPI.Controllers;
using ProgettoAPI.Models.Configurations;
using ProgettoAPI.Models.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace ProgettoAPI.Tests
{
    public class LoginServiceTests
    {
        private static JwtConfiguration CreateJwtConfig(string? keyOverride = null)
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return new JwtConfiguration
            {
                Key = keyOverride ?? Convert.ToBase64String(bytes),
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpireMinutes = 30,
                ExpireDays = 1
            };
        }

        private static List<DemoAuthUser> CreateDemoUsers() =>
            new()
            {
                new DemoAuthUser { Username = "admin", Password = "TestAdminPassword!", Roles = new() { "Admin", "User" } },
                new DemoAuthUser { Username = "user", Password = "TestUserPassword!", Roles = new() { "User" } },
                new DemoAuthUser { Username = "unconfigured", Password = "CHANGE_ME_DEV_ONLY", Roles = new() { "User" } }
            };

        [Fact]
        public void Login_WithValidCredentials_ReturnsJwtWithExpectedClaimsAndRoles()
        {
            var service = new LoginService(
                Options.Create(CreateJwtConfig()),
                Options.Create(CreateDemoUsers()));

            var response = service.Login(new CredenzialeDto
            {
                Username = "admin",
                Password = "TestAdminPassword!"
            });

            Assert.NotNull(response);
            Assert.False(string.IsNullOrWhiteSpace(response.Token));
            Assert.Equal("admin", response.Username);
            Assert.Contains("Admin", response.Roles);
            Assert.Contains("User", response.Roles);
            Assert.True(response.ExpiresAtUtc > DateTime.UtcNow);

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
            Assert.Equal("TestIssuer", jwt.Issuer);
            Assert.Contains("TestAudience", jwt.Audiences);
            Assert.Equal("admin", jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
            Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Admin");
        }

        [Theory]
        [InlineData("admin", "wrong")]
        [InlineData("unknown", "TestAdminPassword!")]
        [InlineData("", "TestAdminPassword!")]
        [InlineData("unconfigured", "CHANGE_ME_DEV_ONLY")]
        public void Login_WithInvalidOrUnconfiguredCredentials_ReturnsNull(string username, string password)
        {
            var service = new LoginService(
                Options.Create(CreateJwtConfig()),
                Options.Create(CreateDemoUsers()));

            var response = service.Login(new CredenzialeDto
            {
                Username = username,
                Password = password
            });

            Assert.Null(response);
        }

        [Fact]
        public void Login_WithInvalidJwtKey_ThrowsInvalidOperationException()
        {
            var service = new LoginService(
                Options.Create(CreateJwtConfig("not-base64!")),
                Options.Create(CreateDemoUsers()));

            Assert.Throws<InvalidOperationException>(() =>
                service.Login(new CredenzialeDto
                {
                    Username = "admin",
                    Password = "TestAdminPassword!"
                }));
        }

        [Fact]
        public void LoginController_ReturnsOkOrUnauthorized()
        {
            var service = new LoginService(
                Options.Create(CreateJwtConfig()),
                Options.Create(CreateDemoUsers()));
            var controller = new LoginController(service);

            var okResult = controller.Login(new CredenzialeDto
            {
                Username = "user",
                Password = "TestUserPassword!"
            });
            Assert.IsType<OkObjectResult>(okResult.Result);

            var unauthorizedResult = controller.Login(new CredenzialeDto
            {
                Username = "user",
                Password = "wrong"
            });
            Assert.IsType<UnauthorizedObjectResult>(unauthorizedResult.Result);
        }
    }
}
