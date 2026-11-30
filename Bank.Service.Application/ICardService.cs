namespace Bank.Service.Application
{
    public interface ICardService
    {
        Task<IEnumerable<string>> GetAllowedActionsAsync(
            string userId,
            string cardNumber,
            CancellationToken cancellationToken = default);
    }
}
