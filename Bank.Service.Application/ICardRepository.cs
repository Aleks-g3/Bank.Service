using Bank.Service.Domain;

namespace Bank.Service.Application
{
    public interface ICardRepository
    {
        Task<CardDetails?> GetCardDetailsAsync(
            string userId,
            string cardNumber,
            CancellationToken cancellationToken = default);
    }
}
