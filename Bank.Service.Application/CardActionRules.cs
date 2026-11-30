using Bank.Service.Domain;

namespace Bank.Service.Application
{
    public static class CardActionRules
    {
        private static readonly IReadOnlySet<CardStatus> AllStatuses =
            new HashSet<CardStatus>
            {
                CardStatus.Ordered,
                CardStatus.Inactive,
                CardStatus.Active,
                CardStatus.Restricted,
                CardStatus.Blocked,
                CardStatus.Expired,
                CardStatus.Closed,
            };

        private static readonly IReadOnlySet<CardStatus> OrderedInactiveActiveBlocked =
            new HashSet<CardStatus>
            {
                CardStatus.Ordered,
                CardStatus.Inactive,
                CardStatus.Active,
                CardStatus.Blocked,
            };

        private static readonly IReadOnlySet<CardStatus> OrderedInactiveActive =
            new HashSet<CardStatus>
            {
                CardStatus.Ordered,
                CardStatus.Inactive,
                CardStatus.Active,
            };

        private static readonly IReadOnlySet<CardStatus> InactiveActive =
            new HashSet<CardStatus>
            {
                CardStatus.Inactive,
                CardStatus.Active,
            };

        public static bool IsActionAllowed(
            AllowedAction action,
            CardType cardType,
            CardStatus cardStatus,
            bool isPinSet)
        {
            bool IsAnyCardType() =>
                cardType == CardType.Prepaid ||
                cardType == CardType.Debit ||
                cardType == CardType.Credit;

            switch (action)
            {
                case AllowedAction.Action1:
                    return IsAnyCardType() && cardStatus == CardStatus.Active;

                case AllowedAction.Action2:
                    return IsAnyCardType() && cardStatus == CardStatus.Inactive;

                case AllowedAction.Action3:
                case AllowedAction.Action4:
                case AllowedAction.Action9:
                    return true;

                case AllowedAction.Action5:
                    return cardType == CardType.Credit && AllStatuses.Contains(cardStatus);

                case AllowedAction.Action6:
                case AllowedAction.Action7:
                    return IsAnyCardType() && OrderedInactiveActiveBlocked.Contains(cardStatus) && isPinSet;

                case AllowedAction.Action8:
                    return IsAnyCardType() && OrderedInactiveActiveBlocked.Contains(cardStatus);

                case AllowedAction.Action10:
                    return IsAnyCardType() && OrderedInactiveActive.Contains(cardStatus);

                case AllowedAction.Action11:
                    return IsAnyCardType() && InactiveActive.Contains(cardStatus);

                case AllowedAction.Action12:
                case AllowedAction.Action13:
                    return IsAnyCardType() && OrderedInactiveActive.Contains(cardStatus);

                default:
                    return false;
            }
        }
    }
}
