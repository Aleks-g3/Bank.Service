using Bank.Service.Domain;

namespace Bank.Service.Application
{
    /// <summary>
    /// In-memory sample data provider. The simulated external-call delay is
    /// configurable so tests can register a zero delay and run fast.
    /// </summary>
    public class InMemoryCardRepository : ICardRepository
    {
        public static readonly TimeSpan DefaultDelay = TimeSpan.FromSeconds(1);

        private readonly Dictionary<string, Dictionary<string, CardDetails>> _userCards;
        private readonly TimeSpan _delay;

        public InMemoryCardRepository() : this(DefaultDelay)
        {
        }

        public InMemoryCardRepository(TimeSpan delay)
        {
            _userCards = CreateSampleUserCards();
            _delay = delay;
        }

        public async Task<CardDetails?> GetCardDetailsAsync(
            string userId,
            string cardNumber,
            CancellationToken cancellationToken = default)
        {
            // Simulate external service call
            if (_delay > TimeSpan.Zero)
            {
                await Task.Delay(_delay, cancellationToken);
            }

            if (!_userCards.TryGetValue(userId, out var cards)
                || !cards.TryGetValue(cardNumber, out var cardDetails))
            {
                return null;
            }
            return cardDetails;
        }

        private static Dictionary<string, Dictionary<string, CardDetails>> CreateSampleUserCards()
        {
            var userCards = new Dictionary<string, Dictionary<string, CardDetails>>();
            for (var i = 1; i <= 3; i++)
            {
                var cards = new Dictionary<string, CardDetails>();
                var cardIndex = 1;
                foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
                {
                    foreach (CardStatus cardStatus in Enum.GetValues(typeof(CardStatus)))
                    {
                        var cardNumber = $"Card{i}{cardIndex}";
                        cards.Add(cardNumber,
                            new CardDetails(
                                CardNumber: cardNumber,
                                CardType: cardType,
                                CardStatus: cardStatus,
                                IsPinSet: cardIndex % 2 == 0));
                        cardIndex++;
                    }
                }
                var userId = $"User{i}";
                userCards.Add(userId, cards);
            }
            return userCards;
        }
    }
}
