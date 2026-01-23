using Braintree;
using BraintreePaymentAPI.Configuration;
using BraintreePaymentAPI.Models;
using Microsoft.Extensions.Options;

namespace BraintreePaymentAPI.Services
{
    /// <summary>
    /// Service for handling Braintree payment operations
    /// </summary>
    public class BraintreeService : IBraintreeService
    {
        private readonly BraintreeSettings _settings;
        private readonly IBraintreeGateway _gateway;
        private readonly ILogger<BraintreeService> _logger;

        public BraintreeService(
            IOptions<BraintreeSettings> settings,
            ILogger<BraintreeService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
            _gateway = CreateGateway();
        }

        /// <summary>
        /// Creates and configures the Braintree gateway
        /// </summary>
        private IBraintreeGateway CreateGateway()
        {
            var environment = _settings.Environment.ToLower() == "production"
                ? Braintree.Environment.PRODUCTION
                : Braintree.Environment.SANDBOX;

            return new BraintreeGateway
            {
                Environment = environment,
                MerchantId = _settings.MerchantId,
                PublicKey = _settings.PublicKey,
                PrivateKey = _settings.PrivateKey
            };
        }

        /// <summary>
        /// Gets the configured Braintree gateway instance
        /// </summary>
        public IBraintreeGateway GetGateway()
        {
            return _gateway;
        }

        /// <summary>
        /// Generates a client token for initializing the client-side SDK
        /// </summary>
        public async Task<string> GenerateClientTokenAsync()
        {
            return await Task.FromResult(_gateway.ClientToken.Generate());
        }

        /// <summary>
        /// Processes a payment transaction
        /// </summary>
        public async Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Processing payment: Amount={Amount}, OrderId={OrderId}",
                    request.Amount,
                    request.OrderId);

                // Create the transaction request
                var transactionRequest = new TransactionRequest
                {
                    Amount = request.Amount,
                    PaymentMethodNonce = request.PaymentMethodNonce,
                    OrderId = request.OrderId,
                    Options = new TransactionOptionsRequest
                    {
                        // Submit the transaction for settlement immediately
                        SubmitForSettlement = true
                    }
                };

                // Add customer information if provided
                if (request.Customer != null)
                {
                    transactionRequest.Customer = new CustomerRequest
                    {
                        FirstName = request.Customer.FirstName,
                        LastName = request.Customer.LastName,
                        Email = request.Customer.Email,
                        Phone = request.Customer.Phone
                    };
                }

                // Process the transaction
                Result<Transaction> result = await Task.FromResult(
                    _gateway.Transaction.Sale(transactionRequest));

                // Handle the result
                if (result.IsSuccess())
                {
                    var transaction = result.Target;

                    _logger.LogInformation(
                        "Payment successful: TransactionId={TransactionId}, Status={Status}",
                        transaction.Id,
                        transaction.Status);

                    return PaymentResponse.CreateSuccess(
                        transaction.Id,
                        transaction.Amount ?? 0,
                        transaction.Status.ToString());
                }
                else
                {
                    // Payment was declined or had validation errors
                    var errors = result.Errors.DeepAll()
                        .Select(e => $"{e.Code}: {e.Message}")
                        .ToList();

                    var message = result.Message ?? "Payment failed";

                    _logger.LogWarning(
                        "Payment failed: {Message}, Errors={Errors}",
                        message,
                        string.Join(", ", errors));

                    var response = PaymentResponse.CreateFailure(message, errors);

                    // Add processor response if available
                    if (result.Transaction != null)
                    {
                        response.ProcessorResponseCode = result.Transaction.ProcessorResponseCode;
                        response.ProcessorResponseText = result.Transaction.ProcessorResponseText;
                        response.Status = result.Transaction.Status.ToString();
                    }

                    return response;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment");
                return PaymentResponse.CreateFailure(
                    "An error occurred while processing the payment",
                    new List<string> { ex.Message });
            }
        }
    }
}