using Bank.Service.Application;
using Bank.Service.Domain;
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
        /// <returns>List of allowed actions</returns>
        [HttpGet("{userId}/{cardNumber}/allowed-actions")]
        public async Task<ActionResult<IEnumerable<AllowedAction>>> GetAllowedActions(string userId, string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogInformation("BadRequest: UserId is required. Received userId: '{UserId}', cardNumber: '{CardNumber}'", userId, cardNumber);
                return BadRequest("UserId is required.");
            }
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                _logger.LogInformation("BadRequest: CardNumber is required. Received userId: '{UserId}', cardNumber: '{CardNumber}'", userId, cardNumber);
                return BadRequest("CardNumber is required.");
            }

            _logger.LogInformation("Processing request for userId: '{UserId}', cardNumber: '{CardNumber}'", userId, cardNumber);

            try
            {
                var actions = await _cardService.GetAllowedActions(userId, cardNumber);
                if (!actions.Any())
                    return NotFound("No allowed actions for this card or card not found.");
                return Ok(actions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting allowed actions for userId: {UserId}, cardNumber: {CardNumber}", userId, cardNumber);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}