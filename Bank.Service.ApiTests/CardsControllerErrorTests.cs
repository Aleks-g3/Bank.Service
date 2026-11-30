using System.Net;
using Bank.Service.Api;
using Bank.Service.Application;
using Bank.Service.Domain;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bank.Service.ApiTests
{
    public class CardsControllerErrorTests
    {
        private sealed class ThrowingCardRepository : ICardRepository
        {
            public Task<CardDetails?> GetCardDetailsAsync(
                string userId,
                string cardNumber,
                CancellationToken cancellationToken = default)
            {
                throw new InvalidOperationException("SECRET_INTERNAL_DETAIL");
            }
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsGenericProblemDetails_WithoutLeakingExceptionMessage()
        {
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICardRepository>();
                    services.AddSingleton<ICardRepository>(new ThrowingCardRepository());
                });
            });

            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/cards/User1/Card13/allowed-actions");

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("An unexpected error occurred.", body);
            Assert.DoesNotContain("SECRET_INTERNAL_DETAIL", body);
        }
    }
}
