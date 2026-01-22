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

                // Just verify we can get the gateway instance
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
    }
}