using System.Net;
using System.Net.Http.Json;
using Bank.Service.Api;
using Bank.Service.Application;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bank.Service.ApiTests
{
    public class CardsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CardsControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Remove the 1s-delay repository registered by Program and use a
                    // zero-delay instance so the API test suite runs fast.
                    services.RemoveAll<ICardRepository>();
                    services.AddSingleton<ICardRepository>(new InMemoryCardRepository(TimeSpan.Zero));
                });
            }).CreateClient();
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsOk_ForValidCard()
        {
            var response = await _client.GetAsync("/api/cards/User1/Card13/allowed-actions");
            response.EnsureSuccessStatusCode();
            var actions = await response.Content.ReadFromJsonAsync<string[]>();
            Assert.NotNull(actions);
            Assert.Contains("Action3", actions);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsNotFound_ForUnknownCard()
        {
            var response = await _client.GetAsync("/api/cards/User1/UnknownCard/allowed-actions");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsBadRequest_ForMissingUserId()
        {
            // Whitespace userId
            var response = await _client.GetAsync("/api/cards/%20/Card13/allowed-actions");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsBadRequest_ForEmptyCardNumber()
        {
            var response = await _client.GetAsync("/api/cards/User1/%20/allowed-actions");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsOk_ForValidCardWithMultipleAllowedActions()
        {
            // Use a card that should have multiple allowed actions (e.g., CREDIT, BLOCKED, pin not set)
            var response = await _client.GetAsync("/api/cards/User1/Card119/allowed-actions");
            response.EnsureSuccessStatusCode();
            var actions = await response.Content.ReadFromJsonAsync<string[]>();
            Assert.NotNull(actions);
            Assert.Contains("Action3", actions);
            Assert.Contains("Action4", actions);
            Assert.Contains("Action5", actions);
            Assert.Contains("Action8", actions);
            Assert.Contains("Action9", actions);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsNotFound_ForPrepaidInactiveCard()
        {
            // Use "Card8" for User1, which is PREPAID, INACTIVE and should have no allowed actions
            var response = await _client.GetAsync("/api/cards/User1/Card22/allowed-actions");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
