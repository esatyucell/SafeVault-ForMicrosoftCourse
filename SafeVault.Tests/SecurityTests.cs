using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Controllers;
using SafeVault.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace SafeVault.Tests
{
    public class SecurityTests
    {
        // 1. Input Validation Test (Prevents malicious formats/SQLi/XSS entry point)
        [Fact]
        public void UserCredentials_InvalidUsername_ShouldFailValidation()
        {
            // Arrange
            var user = new UserCredentials
            {
                Username = "admin' OR 1=1--", // Malicious payload
                Password = "ValidPassword123"
            };

            // Act
            var context = new ValidationContext(user);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(user, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.ErrorMessage.Contains("alphanumeric"));
        }

        // 2. Auth & RBAC Logic Test
        [Fact]
        public void AuthController_Login_WithValidAdmin_ReturnsToken()
        {
            // Arrange
            var controller = new AuthController();
            var credentials = new UserCredentials { Username = "admin", Password = "AdminPassword123" };

            // Act
            var result = controller.Login(credentials);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void AuthController_Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var controller = new AuthController();
            var credentials = new UserCredentials { Username = "hacker", Password = "wrongpassword" };

            // Act
            var result = controller.Login(credentials);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}