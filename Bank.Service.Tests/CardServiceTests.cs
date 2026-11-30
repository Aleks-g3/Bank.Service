using Bank.Service.Application;
using Bank.Service.Domain;
using System.Text;

namespace Bank.Service.Tests
{
    public class CardServiceTests
    {
        private readonly CardService _service = new(new InMemoryCardRepository(TimeSpan.Zero));

        [Fact]
        public async Task GetAllowedActions_ReturnsEmpty_ForUnknownUser()
        {
            var actions = await _service.GetAllowedActionsAsync("UnknownUser", "Card11");
            Assert.Empty(actions);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsEmpty_ForUnknownCard()
        {
            var actions = await _service.GetAllowedActionsAsync("User1", "UnknownCard");
            Assert.Empty(actions);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsExpected_ForPrepaidClosed()
        {
            var actions = (await _service.GetAllowedActionsAsync("User1", "Card13")).ToList(); // adjust index if needed
            Assert.Contains("Action3", actions);
            Assert.Contains("Action4", actions);
            Assert.Contains("Action9", actions);
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsExpected_ForCreditBlockedWithoutPin()
        {
            // CREDIT, BLOCKED, pin not set: "Card119" for "User1"
            var actions = (await _service.GetAllowedActionsAsync("User1", "Card119")).ToList();
            Assert.Contains("Action3", actions);
            Assert.Contains("Action4", actions);
            Assert.Contains("Action5", actions);
            Assert.Contains("Action8", actions);
            Assert.Contains("Action9", actions);
            Assert.Equal(5, actions.Count); // Only these five actions should be present
        }

        [Fact]
        public async Task GetAllowedActions_ReturnsExpected_ForCreditActive()
        {
            // CREDIT, ACTIVE: "Card117" for "User1"
            var actions = (await _service.GetAllowedActionsAsync("User1", "Card117")).ToList();
            // Adjust expected actions based on your CardActionRules logic for CREDIT + ACTIVE
            Assert.Contains("Action1", actions);
            Assert.Contains("Action3", actions);
            Assert.Contains("Action4", actions);
            Assert.Contains("Action5", actions);
            Assert.Contains("Action8", actions);
            Assert.Contains("Action9", actions);
            Assert.Contains("Action10", actions);
            Assert.Contains("Action11", actions);
            Assert.Contains("Action12", actions);
            Assert.Contains("Action13", actions);
        }

        [Theory]
        [InlineData(null, "Card11")]
        [InlineData("User1", null)]
        [InlineData("", "")]
        public async Task GetAllowedActions_HandlesNullOrEmptyInputs(string? userId, string? cardNumber)
        {
            var actions = await _service.GetAllowedActionsAsync(userId!, cardNumber!);
            Assert.Empty(actions);
        }
    }
}