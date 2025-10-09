namespace Bank.Service.Application
{
    public interface ICardService
    {
        Task<IEnumerable<string>> GetAllowedActions(string userId, string cardNumber);
    }
}