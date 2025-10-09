using Bank.Service.Domain;

namespace Bank.Service.Application
{
    public class CardService : ICardService
    {
        public readonly Dictionary<string, Dictionary<string, CardDetails>> _userCards = CreateSampleUserCards();

        public async Task<IEnumerable<string>> GetAllowedActions(string userId, string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardNumber))
                return Enumerable.Empty<string>();

            var cardDetails = await GetCardDetails(userId, cardNumber);
            if (cardDetails == null)
                return Enumerable.Empty<string>();

            return GetAllowedActions(cardDetails).ToList();
        }

        private async Task<CardDetails?> GetCardDetails(string userId, string cardNumber)
        {
            // Simulate external service call
            await Task.Delay(1000);
            if (!_userCards.TryGetValue(userId, out var cards)
                || !cards.TryGetValue(cardNumber, out var cardDetails))
            {
                return null;
            }
            return cardDetails;
        }

        private bool IsActionAllowed(AllowedAction action, CardDetails cardDetails)
        {
            return CardActionRules.IsActionAllowed(
                action,
                cardDetails.CardType,
                cardDetails.CardStatus,
                cardDetails.IsPinSet);
        }

        private IEnumerable<string> GetAllowedActions(CardDetails cardDetails)
        {
            foreach (AllowedAction action in Enum.GetValues(typeof(AllowedAction)))
            {
                if (IsActionAllowed(action, cardDetails))
                {
                    var actionName = ParseAllowedActionIntToString((int)action);
                    if (actionName != null)
                        yield return actionName;
                }
            }
        }

        /// <summary>
        /// Converts an integer to the string name of the AllowedAction enum.
        /// Returns null if the value is not valid.
        /// </summary>
        private string? ParseAllowedActionIntToString(int actionInt)
        {
            if (Enum.IsDefined(typeof(AllowedAction), actionInt))
            {
                return ((AllowedAction)actionInt).ToString();
            }
            return null;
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