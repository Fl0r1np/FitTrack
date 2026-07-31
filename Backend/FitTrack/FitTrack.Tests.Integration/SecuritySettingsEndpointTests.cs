using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
using FitTrack.Services.Interfaces;
using FitTrack.Web; 
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace FitTrack.Tests.Integration
{
    // A mock policy evaluator to bypass all authorization checks and inject a test user
    public class MockPolicyEvaluator : IPolicyEvaluator
    {
        public virtual async Task<AuthenticateResult> AuthenticateAsync(AuthorizationPolicy policy, HttpContext context)
        {
            var testScheme = "FakeScheme";
            var principal = new ClaimsPrincipal();
            
            // Check if we want to simulate an unauthorized user
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                return await Task.FromResult(AuthenticateResult.Fail("No token"));
            }

            principal.AddIdentity(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, "11111111-1111-1111-1111-111111111111")
            }, testScheme));
            
            return await Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal,
                new AuthenticationProperties(), testScheme)));
        }

        public virtual async Task<PolicyAuthorizationResult> AuthorizeAsync(AuthorizationPolicy policy,
            AuthenticateResult authenticationResult, HttpContext context, object resource)
        {
            if (authenticationResult.Succeeded)
            {
                return await Task.FromResult(PolicyAuthorizationResult.Success());
            }
            return await Task.FromResult(PolicyAuthorizationResult.Challenge());
        }
    }

    public class SecuritySettingsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly Mock<IAuthService> _mockAuthService;

        public SecuritySettingsEndpointTests(WebApplicationFactory<Program> factory)
        {
            _mockAuthService = new Mock<IAuthService>();

            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddSingleton(_mockAuthService.Object);
                    // Standard way to bypass auth in ASP.NET integration tests
                    services.AddSingleton<IPolicyEvaluator, MockPolicyEvaluator>();
                });
            }).CreateClient();
        }

        [Fact]
        public async Task ChangePassword_ReturnsOk_WithValidPayload()
        {
            // Arrange
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer fake-token");
            var request = new ChangePasswordRequest { CurrentPassword = "OldPass123!", NewPassword = "NewPass123!" };

            _mockAuthService.Setup(s => s.ChangePasswordAsync(It.IsAny<string>(), "OldPass123!", "NewPass123!"))
                            .Returns(Task.CompletedTask);

            // Act
            var response = await _client.PostAsJsonAsync("/api/users/me/change-password", request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ChangePassword_ReturnsBadRequest_WhenCurrentPasswordIsWrong()
        {
            // Arrange
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer fake-token");
            var request = new ChangePasswordRequest { CurrentPassword = "WrongPass!", NewPassword = "NewPass123!" };

            _mockAuthService.Setup(s => s.ChangePasswordAsync(It.IsAny<string>(), "WrongPass!", "NewPass123!"))
                            .ThrowsAsync(new AuthRepositoryException("Incorrect current password."));

            // Act
            var response = await _client.PostAsJsonAsync("/api/users/me/change-password", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task ChangePassword_ReturnsUnauthorized_WhenNoAuthHeader()
        {
            // Arrange
            var request = new ChangePasswordRequest { CurrentPassword = "OldPass123!", NewPassword = "NewPass123!" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/users/me/change-password", request);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ResendConfirmation_ReturnsOk_WhenEmailIsUnconfirmed()
        {
            // Arrange
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer fake-token");

            _mockAuthService.Setup(s => s.ResendConfirmationEmailAsync(It.IsAny<string>()))
                            .Returns(Task.CompletedTask);

            // Act
            var response = await _client.PostAsync("/api/users/me/resend-confirmation", null);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ResendConfirmation_ReturnsBadRequest_WhenEmailAlreadyConfirmed()
        {
            // Arrange
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer fake-token");

            _mockAuthService.Setup(s => s.ResendConfirmationEmailAsync(It.IsAny<string>()))
                            .ThrowsAsync(new AuthRepositoryException("Email is already confirmed."));

            // Act
            var response = await _client.PostAsync("/api/users/me/resend-confirmation", null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task ResendConfirmation_ReturnsUnauthorized_WhenNoAuthHeader()
        {
            // Arrange
            // Act
            var response = await _client.PostAsync("/api/users/me/resend-confirmation", null);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
