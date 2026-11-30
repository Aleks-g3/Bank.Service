using Bank.Service.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bank.Service.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly ICardService _cardService;
        private readonly ILogger<CardsController> _logger;

        public CardsController(ICardService cardService, ILogger<CardsController> logger)
        {
            _cardService = cardService;
            _logger = logger;
        }

        /// <summary>
        /// Gets allowed actions for a specific card.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="cardNumber">Card number</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of allowed actions</returns>
        [HttpGet("{userId}/{cardNumber}/allowed-actions")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllowedActions(
            string userId,
            string cardNumber,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogInformation(
                    "BadRequest: UserId is required. Received userId: '{UserId}', cardNumber: '{CardNumber}'",
                    userId,
                    MaskCardNumber(cardNumber));
                return BadRequest("UserId is required.");
            }
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                _logger.LogInformation(
                    "BadRequest: CardNumber is required. Received userId: '{UserId}', cardNumber: '{CardNumber}'",
                    userId,
                    MaskCardNumber(cardNumber));
                return BadRequest("CardNumber is required.");
            }

            _logger.LogInformation(
                "Processing request for userId: '{UserId}', cardNumber: '{CardNumber}'",
                userId,
                MaskCardNumber(cardNumber));

            var actions = await _cardService.GetAllowedActionsAsync(userId, cardNumber, cancellationToken);
            if (!actions.Any())
                return NotFound("No allowed actions for this card or card not found.");
            return Ok(actions);
        }

        private static string MaskCardNumber(string? cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
                return cardNumber ?? string.Empty;

            if (cardNumber.Length <= 4)
                return new string('*', cardNumber.Length);

            return new string('*', cardNumber.Length - 4) + cardNumber[^4..];
        }
    }
}
