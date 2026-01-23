using BraintreePaymentAPI.Models;
using BraintreePaymentAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BraintreePaymentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BraintreeController : ControllerBase
    {
        private readonly IBraintreeService _braintreeService;
        private readonly ILogger<BraintreeController> _logger;

        public BraintreeController(
            IBraintreeService braintreeService,
            ILogger<BraintreeController> logger)
        {
            _braintreeService = braintreeService;
            _logger = logger;
        }

        /// <summary>
        /// Test endpoint to verify Braintree configuration
        /// </summary>
        [HttpGet("test")]
        public IActionResult TestConfiguration()
        {
            try
            {
                var gateway = _braintreeService.GetGateway();

                if (gateway != null)
                {
                    return Ok(new
                    {
                        message = "Braintree configuration is valid",
                        environment = gateway.Environment.GetType().Name
                    });
                }

                return BadRequest(new { message = "Gateway initialization failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing Braintree configuration");
                return StatusCode(500, new
                {
                    message = "Configuration error",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Gets a client token for client-side initialization
        /// </summary>
        [HttpGet("client-token")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetClientToken()
        {
            try
            {
                var token = await _braintreeService.GenerateClientTokenAsync();
                return Ok(new { clientToken = token });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating client token");
                return StatusCode(500, new
                {
                    message = "Failed to generate client token",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Processes a payment transaction
        /// </summary>
        /// <param name="request">Payment details including nonce and amount</param>
        /// <returns>Payment result</returns>
        [HttpPost("checkout")]
        [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
        {
            // Validate the model
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(PaymentResponse.CreateFailure(
                    "Invalid payment request",
                    errors));
            }

            try
            {
                var result = await _braintreeService.ProcessPaymentAsync(request);

                // Return 200 OK for both successful and declined payments
                // The client should check the Success property to determine the outcome
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing payment");
                return StatusCode(500, PaymentResponse.CreateFailure(
                    "An unexpected error occurred",
                    new List<string> { ex.Message }));
            }
        }
    }
}