using Bank.Service.Domain;

namespace Bank.Service.Application
{
    public static class CardActionRules
    {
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

            bool IsAnyStatus(params CardStatus[] statuses) =>
                statuses.Contains(cardStatus);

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
                    return cardType == CardType.Credit &&
                        IsAnyStatus(
                            CardStatus.Ordered,
                            CardStatus.Inactive,
                            CardStatus.Active,
                            CardStatus.Restricted,
                            CardStatus.Blocked,
                            CardStatus.Expired,
                            CardStatus.Closed);

                case AllowedAction.Action6:
                case AllowedAction.Action7:
                    return IsAnyCardType() &&
                        IsAnyStatus(
                            CardStatus.Ordered,
                            CardStatus.Inactive,
                            CardStatus.Active,
                            CardStatus.Blocked) &&
                        isPinSet;

                case AllowedAction.Action8:
                    return IsAnyCardType() &&
                        IsAnyStatus(
                            CardStatus.Ordered,
                            CardStatus.Inactive,
                            CardStatus.Active,
                            CardStatus.Blocked);

                case AllowedAction.Action10:
                    return IsAnyCardType() &&
                        IsAnyStatus(
                            CardStatus.Ordered,
                            CardStatus.Inactive,
                            CardStatus.Active);

                case AllowedAction.Action11:
                    return IsAnyCardType() &&
                        IsAnyStatus(
                            CardStatus.Inactive,
                            CardStatus.Active);

                case AllowedAction.Action12:
                case AllowedAction.Action13:
                    return IsAnyCardType() &&
                        IsAnyStatus(
                            CardStatus.Ordered,
                            CardStatus.Inactive,
                            CardStatus.Active);

                default:
                    return false;
            }
        }
    }
}