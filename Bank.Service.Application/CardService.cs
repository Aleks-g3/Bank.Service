using Bank.Service.Domain;

namespace Bank.Service.Application
{
    public class CardService : ICardService
    {
        private readonly ICardRepository _cardRepository;

        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<IEnumerable<string>> GetAllowedActionsAsync(
            string userId,
            string cardNumber,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardNumber))
                return Enumerable.Empty<string>();

            var cardDetails = await _cardRepository.GetCardDetailsAsync(userId, cardNumber, cancellationToken);
            if (cardDetails == null)
                return Enumerable.Empty<string>();

            return GetAllowedActions(cardDetails).ToList();
        }

        private static IEnumerable<string> GetAllowedActions(CardDetails cardDetails)
        {
            foreach (AllowedAction action in Enum.GetValues<AllowedAction>())
            {
                if (CardActionRules.IsActionAllowed(
                        action,
                        cardDetails.CardType,
                        cardDetails.CardStatus,
                        cardDetails.IsPinSet))
                {
                    yield return action.ToString();
                }
            }
        }
    }
}
